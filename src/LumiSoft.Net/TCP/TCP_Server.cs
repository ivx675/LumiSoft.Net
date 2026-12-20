using LumiSoft.Net.Log;
using System.Net;
using System.Net.Sockets;

namespace LumiSoft.Net.TCP
{
    /// <summary>
    /// This class implements generic TCP session based server.
    /// </summary>
    public class TCP_Server<T> : IDisposable,IAsyncDisposable where T : TCP_ServerSession,new()
    {
        private volatile bool            m_IsDisposed           = false;
        private volatile bool            m_IsRunning            = false;
        private readonly SemaphoreSlim   m_pLifecycleLock       = new(1,1);
        private TCP_ServerEndpoint[]     m_pListenEndpoints     = [];
        private long                     m_MaxConnections       = 0;
        private long                     m_MaxConnectionsPerIP  = 0;
        private int                      m_SessionIdleTimeout   = 100;
        private Logger?                  m_pLogger              = null;
        private DateTime                 m_StartTime;
        private long                     m_ConnectionsProcessed = 0;
        private List<Socket>             m_pListeningSockets;
        private List<Task>               m_pAcceptTasks;
        private TCP_SessionCollection<T> m_pSessions;
        private Timer                    m_pTimer_IdleTimeout;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public TCP_Server()
        {
            m_pListeningSockets = new List<Socket>();
            m_pAcceptTasks = new List<Task>();
            m_pSessions = new TCP_SessionCollection<T>();

            m_pTimer_IdleTimeout = new Timer(_ => TimeoutScan(),null,1000,60000);
        }

        #region method Dispose

        /// <summary>
        /// Cleans up any resources being used.
        /// </summary>
        public void Dispose()
        {
            DisposeAsync().AsTask().GetAwaiter().GetResult();
            GC.SuppressFinalize(this);
        }

        #endregion

        #region method DisposeAsync

        /// <summary>
        /// Asynchronously stops the TCP server, waits for all accept loops to exit,
        /// and releases resources owned by this instance.
        /// Existing client sessions are not explicitly terminated.
        /// </summary>
        /// <returns>A task that represents the asynchronous dispose operation.</returns>
        public async ValueTask DisposeAsync()
        {
            bool raiseStopped = false;

            await m_pLifecycleLock.WaitAsync().ConfigureAwait(false);
            try{
                if(m_IsDisposed){
                    return;
                }

                m_IsDisposed = true;

                if(m_IsRunning){
                    await StopCoreAsync().ConfigureAwait(false);
                    raiseStopped = true;
                }

                m_pTimer_IdleTimeout.Dispose();
            }
            finally{
                m_pLifecycleLock.Release();
            }

            if(raiseStopped){
                try{
                    OnStopped();
                }
                catch{
                }
            }

            // We must call disposed event before we release events.
            try{
                OnDisposed();
            }
            catch{
                // We never should get exception here, user should handle it, just skip it.
            }

            // Release all events.
            this.Started             = null;
            this.Stopped             = null;
            this.Disposed            = null;
            this.Error               = null;
            this.SessionCreatedAsync = null;

            GC.SuppressFinalize(this);
        }

        #endregion


        #region Obsolete method Start

        /// <summary>
        /// Starts the TCP server.
        /// </summary>
        /// <remarks>
        /// This synchronous method is maintained for backward compatibility.
        /// Use <see cref="StartAsync"/> for new implementations.
        /// </remarks>
        [Obsolete("This method will be removed in a future version. Use StartAsync() instead.")]
        public void Start()
        {
            StartAsync().GetAwaiter().GetResult();
        }

        #endregion

        #region method StartAsync

        /// <summary>
        /// Asynchronously starts the TCP server if it is not already running.
        /// Initializes runtime state, records the start time, and begins accepting
        /// incoming connections on all configured IPv4/IPv6 bindings.
        /// Each binding launches its own asynchronous accept loop.
        /// If startup completes, the <see cref="OnStarted"/> callback is raised.
        /// </summary>
        /// <returns>A task that represents the asynchronous start operation.</returns>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when the server has been disposed.
        /// </exception>
        public async Task StartAsync()
        {
            List<Exception> errors = new();

            await m_pLifecycleLock.WaitAsync().ConfigureAwait(false);
            try{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }
                if(m_IsRunning){
                    return;
                }

                StartCore(errors);
            }
            finally{
                m_pLifecycleLock.Release();
            }

            foreach(Exception x in errors){
                OnError(x);
            }

            OnStarted();
        }

        #endregion

        #region method StartCore

        /// <summary>
        /// Initializes listening sockets and starts their asynchronous accept loops.
        /// The caller must hold the lifecycle semaphore.
        /// </summary>
        /// <param name="errors">Collection receiving startup errors.</param>
        private void StartCore(List<Exception> errors)
        {
            m_StartTime = DateTime.Now;
            Interlocked.Exchange(ref m_ConnectionsProcessed,0);

            m_IsRunning = true;

            foreach(TCP_ServerEndpoint ep in m_pListenEndpoints){
                if(ep.IPEndPoint.AddressFamily != AddressFamily.InterNetwork &&
                   ep.IPEndPoint.AddressFamily != AddressFamily.InterNetworkV6){
                    continue;
                }

                Socket? listener = null;

                try{
                    listener = new Socket(
                        ep.IPEndPoint.AddressFamily,
                        SocketType.Stream,
                        ProtocolType.Tcp
                    );

                    if(ep.IPEndPoint.AddressFamily == AddressFamily.InterNetworkV6){
                        listener.DualMode = false;
                    }

                    listener.Bind(ep.IPEndPoint);
                    listener.Listen(backlog:500);

                    m_pListeningSockets.Add(listener);

                    Socket listeningSocket = listener;
                    m_pAcceptTasks.Add(Task.Run(
                        () => AcceptConnectionLoopAsync(listeningSocket,ep)
                    ));
                }
                catch(Exception x){
                    listener?.Dispose();
                    m_pListeningSockets.Remove(listener!);

                    errors.Add(x);
                }
            }
        }

        #endregion


        #region Obsolete method Stop

        /// <summary>
        /// Stops the TCP server.
        /// </summary>
        /// <remarks>
        /// This synchronous method is maintained for backward compatibility.
        /// Use <see cref="StopAsync"/> for new implementations.
        /// </remarks>
        [Obsolete("This method will be removed in a future version. Use StopAsync() instead.")]
        public void Stop()
        {
            StopAsync().GetAwaiter().GetResult();
        }

        #endregion

        #region method StopAsync

        /// <summary>
        /// Asynchronously stops the TCP server if it is currently running.
        /// Closes all listening sockets and waits until every accept loop has exited.
        /// Existing client sessions continue running until they exit naturally
        /// or are closed by timeout logic.
        /// </summary>
        /// <returns>A task that completes when all accept loops have exited.</returns>
        public async Task StopAsync()
        {
            await m_pLifecycleLock.WaitAsync().ConfigureAwait(false);
            try{
                if(!m_IsRunning){
                    return;
                }

                await StopCoreAsync().ConfigureAwait(false);
            }
            finally{
                m_pLifecycleLock.Release();
            }

            OnStopped();
        }

        #endregion

        #region method StopCoreAsync

        /// <summary>
        /// Stops accepting new connections and waits until all accept loops have exited.
        /// The caller must hold the lifecycle semaphore.
        /// </summary>
        /// <returns>A task that completes when all accept loops have exited.</returns>
        private async Task StopCoreAsync()
        {
            m_IsRunning = false;

            // Close listening sockets to interrupt pending AcceptAsync calls.
            foreach(Socket socket in m_pListeningSockets){
                socket.Dispose();
            }

            // Wait until all accept loops have exited.
            try{
                await Task.WhenAll(m_pAcceptTasks).ConfigureAwait(false);
            }
            finally{
                m_pAcceptTasks.Clear();
                m_pListeningSockets.Clear();
            }
        }

        #endregion


        #region Obsolete method Restart

        /// <summary>
        /// Restarts the TCP server.
        /// </summary>
        /// <remarks>
        /// This synchronous method is maintained for backward compatibility.
        /// Use <see cref="RestartAsync"/> for new implementations.
        /// </remarks>
        [Obsolete("This method will be removed in a future version. Use RestartAsync() instead.")]
        public void Restart()
        {
            RestartAsync().GetAwaiter().GetResult();
        }

        #endregion

        #region method RestartAsync

        /// <summary>
        /// Asynchronously restarts the TCP server by stopping the current instance
        /// and starting it again. If the server is not running, performs a fresh start.
        /// The entire restart operation is synchronized to prevent concurrent
        /// lifecycle operations from interfering with it.
        /// </summary>
        /// <returns>A task that represents the asynchronous restart operation.</returns>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when the server has been disposed.
        /// </exception>
        public async Task RestartAsync()
        {
            bool raiseStopped = false;
            List<Exception> errors = new();

            await m_pLifecycleLock.WaitAsync().ConfigureAwait(false);
            try{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }

                if(m_IsRunning){
                    await StopCoreAsync().ConfigureAwait(false);
                    raiseStopped = true;
                }

                StartCore(errors);
            }
            finally{
                m_pLifecycleLock.Release();
            }

            if(raiseStopped){
                OnStopped();
            }

            foreach(Exception x in errors){
                OnError(x);
            }

            OnStarted();
        }

        #endregion


        #region virtual method OnMaxConnectionsExceeded

        /// <summary>
        /// Is called when new incoming session and server maximum allowed connections exceeded.
        /// </summary>
        /// <param name="session">Incoming session.</param>
        /// <remarks>
        /// This method allows inherited classes to report error message to connected client.
        /// Session will be disconnected after this method completes.
        /// </remarks>
        protected virtual void OnMaxConnectionsExceeded(T session)
        {
        }

        #endregion

        #region virtual method OnMaxConnectionsPerIPExceeded

        /// <summary>
        /// Is called when new incoming session and server maximum allowed connections per connected IP exceeded.
        /// </summary>
        /// <param name="session">Incoming session.</param>
        /// <remarks>
        /// This method allows inherited classes to report error message to connected client.
        /// Session will be disconnected after this method completes.
        /// </remarks>
        protected virtual void OnMaxConnectionsPerIPExceeded(T session)
        {
        }

        #endregion


        #region method AcceptConnectionLoopAsync

        /// <summary>
        /// Accepts incoming connections on the specified listening socket until
        /// the server is stopped or the listening socket is closed.
        /// </summary>
        private async Task AcceptConnectionLoopAsync(Socket listener,TCP_ServerEndpoint ep)
        {
            try{
                while(m_IsRunning){
                    try{
                        Socket clientSocket = await listener.AcceptAsync().ConfigureAwait(false);

                        // Server may have stopped while AcceptAsync was pending.
                        if(!m_IsRunning){
                            clientSocket.Dispose();
                            break;
                        }

                        clientSocket.NoDelay = true;

                        _ = ProcessConnectionAsync(clientSocket,ep);
                    }
                    catch(ObjectDisposedException){
                        // Listening socket has been closed.
                        break;
                    }
                    catch(Exception x){
                        if(!m_IsRunning){
                            break;
                        }

                        // Do not block the accept loop on user-provided error handlers.
                        // StopAsync may be waiting for this loop to exit.
                        _ = Task.Run(() => {
                            try{
                                OnError(x);
                            }
                            catch{
                                // Prevent user event handler exceptions from escaping.
                            }
                        });
                    }
                }
            }
            finally{
                listener.Dispose();
            }
        }

        #endregion

        #region method ProcessConnectionAsync

        private async Task ProcessConnectionAsync(Socket socket,TCP_ServerEndpoint ep)
        {
            if(socket == null){
                throw new ArgumentNullException(nameof(socket));
            }
            if(ep == null){
                throw new ArgumentNullException(nameof(ep));
            }

            Interlocked.Increment(ref m_ConnectionsProcessed);

            try{
                T session = new T();
                session.Init(this,socket,ep.HostName,ep.TlsMode == TCP_ServerTlsMode.Implicit,ep.Certificate);

                // Maximum allowed connections exceeded, reject connection.
                if(m_MaxConnections != 0 && m_pSessions.Count >= m_MaxConnections){
                    OnMaxConnectionsExceeded(session);
                    session.Dispose();
                }
                // Maximum allowed connections per IP exceeded, reject connection.
                else if(m_MaxConnectionsPerIP != 0 && m_pSessions.GetConnectionsPerIP(session.RemoteEndPoint.Address) >= m_MaxConnectionsPerIP){
                    OnMaxConnectionsPerIPExceeded(session);
                    session.Dispose();
                }
                // Start processing new session.
                else{
                    session.Disposing += new EventHandler(delegate(object? sender,EventArgs e){
                        m_pSessions.Remove(session);
                    });

                    m_pSessions.Add(session);

                    // Raise session created event.
                    if(this.SessionCreatedAsync != null){
                        await this.SessionCreatedAsync(new TCP_Server_e_SessionCreated<T>(session)).ConfigureAwait(false);
                    }

                    await session.StartIAsync().ConfigureAwait(false);
                }
            }
            catch(Exception x){
                OnError(x);
            }
        }

        #endregion

        #region method TimeoutScan

        /// <summary>
        /// Scans all active sessions and disconnects those whose last activity exceeds the configured
        /// <see cref="SessionIdleTimeout"/> threshold.
        /// </summary>
        /// <remarks>
        /// If the server is disposed, not running, or <see cref="SessionIdleTimeout"/> is set to <c>0</c>,
        /// the scan exits immediately without disconnecting any sessions. Individual session exceptions
        /// (such as a session disposing concurrently during iteration) are safely suppressed, while
        /// unexpected scan-level errors are routed to <see cref="OnError(Exception)"/>.
        /// </remarks>
        private void TimeoutScan()
        {
            if(m_IsDisposed || !m_IsRunning || m_SessionIdleTimeout <= 0){
                return;
            }

            try{
                DateTime cutoffTime = DateTime.Now.AddSeconds(-m_SessionIdleTimeout);

                foreach(T session in m_pSessions.ToArray()){
                    try{
                        if(session.TcpStream.LastActivity < cutoffTime){
                            session.OnTimeoutI();
                        }
                    }
                    catch{
                        // Ignore individual session errors (e.g., session already disposed mid-scan).
                    }
                }
            }
            catch(Exception x){
                OnError(x);
            }
        }

        #endregion


        #region Properties Implementation

        /// <summary>
        /// Gets a value indicating whether this server instance has been disposed.
        /// When <c>true</c>, accessing members that require an active instance will
        /// raise an <see cref="ObjectDisposedException"/>.
        /// </summary>
        public bool IsDisposed
        {
            get{ return m_IsDisposed; }
        }

        /// <summary>
        /// Gets a value indicating whether the server is currently running. This becomes
        /// <c>true</c> after the server has been started and remains <c>true</c> until
        /// the server is stopped or disposed.
        /// </summary>
        public bool IsRunning
        {
            get{ return m_IsRunning; }
        }

        /// <summary>
        /// Gets or sets the TCP server listening endpoints. Each endpoint defines an
        /// advertised hostname, bind IP address, port, and TLS configuration used by
        /// the server when accepting incoming connections.
        /// </summary>
        /// <remarks>
        /// The collection specifies all network endpoints on which the server listens.
        /// Assigning <c>null</c> resets the list to an empty array. Accessing this
        /// property after the server has been disposed will raise an
        /// <see cref="ObjectDisposedException"/>.
        /// </remarks>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server instance has been
        /// disposed.
        /// </exception>
        public TCP_ServerEndpoint[] ListenEndpoints
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException(this.GetType().Name);
                }

                return m_pListenEndpoints;
            }

            set{
                if(m_IsDisposed){
                    throw new ObjectDisposedException(this.GetType().Name);
                }
                if(value == null){
                    value = [];
                }

                m_pListenEndpoints = value;
            }
        }

        /// <summary>
        /// Gets or sets the maximum number of concurrent connections the server allows.
        /// A value of <c>0</c> means no limit is enforced.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server has been disposed.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a negative value is assigned.
        /// </exception>
        public long MaxConnections
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }

                return m_MaxConnections;
            }

            set{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }
                if(value < 0){
                    throw new ArgumentException("Property 'MaxConnections' value must be >= 0.");
                }

                m_MaxConnections = value;
            }
        }

        /// <summary>
        /// Gets or sets the maximum number of concurrent connections allowed from a
        /// single IP address. A value of <c>0</c> means no per-IP limit is enforced.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server has been disposed.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a negative value is assigned.
        /// </exception>
        public long MaxConnectionsPerIP
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }

                return m_MaxConnectionsPerIP;
            }

            set{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }
                if(value < 0){
                    throw new ArgumentException("Property 'MaxConnectionsPerIP' value must be >= 0.");
                }

                m_MaxConnectionsPerIP = value;
            }
        }

        /// <summary>
        /// Gets or sets the maximum allowed session idle time, in seconds. When a session
        /// remains idle longer than this value, it will be terminated. A value of <c>0</c>
        /// means no idle timeout is enforced, although this is not recommended.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server has been disposed.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a negative value is assigned.
        /// </exception>
        public int SessionIdleTimeout
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }

                return m_SessionIdleTimeout;
            }

            set{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }
                if(value < 0){
                    throw new ArgumentException("Property 'SessionIdleTimeout' value must be >= 0.");
                }

                m_SessionIdleTimeout = value;
            }
        }

        /// <summary>
        /// Gets or sets the logger used by the server for diagnostic and operational
        /// messages. A value of <c>null</c> disables logging.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server has been disposed.
        /// </exception>
        public Logger? Logger
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException(this.GetType().Name);
                }

                return m_pLogger;
            }

            set{
                if(m_IsDisposed){
                    throw new ObjectDisposedException(this.GetType().Name);
                }

                m_pLogger = value;
            }
        }

        /// <summary>
        /// Gets the time when the server was started.
        /// </summary>
        /// <remarks>
        /// This property is only valid while the server is running. Accessing it before
        /// the server has been started or after it has been stopped will result in an
        /// exception.
        /// </remarks>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server instance has been
        /// disposed.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the server is not running.
        /// </exception>
        public DateTime StartTime
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }
                if(!m_IsRunning){
                    throw new InvalidOperationException("TCP server is not running.");
                }

                return m_StartTime;
            }
        }

        /// <summary>
        /// Gets the total number of connections the server has processed since it was
        /// started.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server has been disposed.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the server is not running.
        /// </exception>
        public long ConnectionsProcessed
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }
                if(!m_IsRunning){
                    throw new InvalidOperationException("TCP server is not running.");
                }

                return Interlocked.Read(ref m_ConnectionsProcessed);
            }
        }

        /// <summary>
        /// Gets the collection of active TCP sessions currently handled by the server.
        /// </summary>
        /// <remarks>
        /// The collection reflects all sessions that are presently connected and not yet
        /// terminated. Accessing this property after the server has been disposed will
        /// raise an <see cref="ObjectDisposedException"/>.
        /// </remarks>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this property is accessed after the server instance has been
        /// disposed.
        /// </exception>
        public TCP_SessionCollection<T> Sessions
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException("TCP_Server");
                }

                return m_pSessions;
            }
        }

        /// <summary>
        /// Gets local listening IP end points.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Is raised when this object is disposed and this property is accessed.
        /// </exception>
        internal IPEndPoint[] LocalEndPoints
        {
            get{
                if(m_IsDisposed){
                    throw new ObjectDisposedException(this.GetType().Name);
                }

                List<IPEndPoint> retVal = new List<IPEndPoint>();

                foreach(TCP_ServerEndpoint bind in this.ListenEndpoints){
                    if(bind.IP.Equals(IPAddress.Any)){
                        foreach(IPAddress ip in System.Net.Dns.GetHostAddresses("")){
                            if(ip.AddressFamily == AddressFamily.InterNetwork && !retVal.Contains(new IPEndPoint(ip,bind.Port))){
                                retVal.Add(new IPEndPoint(ip,bind.Port));
                            }
                        }
                    }
                    else if(bind.IP.Equals(IPAddress.IPv6Any)){
                        foreach(IPAddress ip in System.Net.Dns.GetHostAddresses("")){
                            if(ip.AddressFamily == AddressFamily.InterNetworkV6 && !retVal.Contains(new IPEndPoint(ip,bind.Port))){
                                retVal.Add(new IPEndPoint(ip,bind.Port));
                            }
                        }
                    }
                    else{
                        if(!retVal.Contains(bind.IPEndPoint)){
                            retVal.Add(bind.IPEndPoint);
                        }
                    }
                }

                return retVal.ToArray();
            }
        }

        #endregion


        #region Events Implementation

        /// <summary>
        /// Occurs when the TCP server has started.
        /// </summary>
        /// <remarks>
        /// This event is raised synchronously after the start operation completes.
        /// Event handlers are invoked outside the lifecycle synchronization lock.
        /// </remarks>
        public event EventHandler? Started = null;

        #region method OnStarted

        /// <summary>
        /// Raises <b>Started</b> event.
        /// </summary>
        protected void OnStarted()
        {
            this.Started?.Invoke(this,EventArgs.Empty);
        }

        #endregion

        /// <summary>
        /// Occurs when the TCP server has stopped.
        /// </summary>
        /// <remarks>
        /// This event is raised synchronously after all listening sockets have been
        /// closed and their accept loops have exited.
        /// Existing client sessions may remain active.
        /// Event handlers are invoked outside the lifecycle synchronization lock.
        /// </remarks>
        public event EventHandler? Stopped = null;

        #region method OnStopped

        /// <summary>
        /// Raises <b>Stopped</b> event.
        /// </summary>
        protected void OnStopped()
        {
            this.Stopped?.Invoke(this,EventArgs.Empty);
        }

        #endregion

        /// <summary>
        /// Occurs when the TCP server has been disposed.
        /// </summary>
        /// <remarks>
        /// This event is raised synchronously after the server has stopped and its
        /// internal resources have been released.
        /// Exceptions thrown by event handlers are suppressed.
        /// </remarks>
        public event EventHandler? Disposed = null;

        #region method OnDisposed

        /// <summary>
        /// Raises <b>Disposed</b> event.
        /// </summary>
        protected void OnDisposed()
        {
            this.Disposed?.Invoke(this,EventArgs.Empty);
        }

        #endregion

        /// <summary>
        /// Occurs when a new TCP session has been created. This asynchronous event is
        /// raised immediately after the session object is constructed but before any
        /// protocol-specific processing begins.
        /// </summary>
        /// <remarks>
        /// Handlers may perform initialization, logging, or session-level configuration.
        /// The event argument provides access to the newly created session instance.
        /// </remarks>
        public event Func<TCP_Server_e_SessionCreated<T>,Task>? SessionCreatedAsync = null;

        /// <summary>
        /// Occurs when an unhandled server error is reported.
        /// </summary>
        /// <remarks>
        /// Event handlers are invoked synchronously on the thread reporting the error.
        /// Errors originating from accept loops may be reported on a separate task.
        /// </remarks>
        public event ErrorEventHandler? Error = null;

        #region method OnError

        /// <summary>
        /// Raises <b>Error</b> event.
        /// </summary>
        /// <param name="x">Exception happened.</param>
        private void OnError(Exception x)
        {
            this.Error?.Invoke(this,new Error_EventArgs(x,new System.Diagnostics.StackTrace()));
        }

        #endregion

        #endregion
    }
}