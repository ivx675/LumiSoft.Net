using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{    
    /// <summary>
    /// Represents the base class for server-side SASL authentication mechanisms.
    /// </summary>
    public abstract class AUTH_SASL_Server
    {
        private Dictionary<string,object> m_pTags = new Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Server"/> class.
        /// </summary>
        public AUTH_SASL_Server()
        {
        }


        #region abstract method Reset

        /// <summary>
        /// Resets any authentication state data.
        /// </summary>
        public abstract void Reset();

        #endregion

        #region abstract method ContinueAsync

        /// <summary>
        /// Continues the authentication process asynchronously.
        /// </summary>
        /// <param name="clientResponse">
        /// The SASL response received from the client.
        /// </param>
        /// <returns>
        /// A task whose result contains the challenge that must be sent to the client,
        /// or <see langword="null"/> if authentication has completed.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="clientResponse"/> is <see langword="null"/>.
        /// </exception>
        public abstract Task<byte[]?> ContinueAsync(byte[] clientResponse);

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the authentication exchange has completed.
        /// </summary>
        public abstract bool IsCompleted
        {
            get;
        }

        /// <summary>
        /// Gets a value indicating whether the user has been authenticated successfully.
        /// </summary>
        public abstract bool IsAuthenticated
        {
            get;
        }

        /// <summary>
        /// Gets the IANA-registered SASL authentication mechanism name.
        /// </summary>
        /// <remarks>
        /// The registered list is available at:
        /// https://www.iana.org/assignments/sasl-mechanisms
        /// </remarks>
        public abstract string Name
        {
            get;
        }

        /// <summary>
        /// Gets a value indicating whether this SASL mechanism requires a secure connection.
        /// </summary>
        /// <remarks>
        /// Authentication using this mechanism is permitted only when the session is
        /// protected by TLS or another secure transport.
        /// </remarks>
        public abstract bool RequiresSecureConnection
        {
            get;
        }

        /// <summary>
        /// Gets the authenticated user name.
        /// </summary>
        public abstract string UserName
        {
            get;
        }

        /// <summary>
        /// Gets the collection of user-defined data items associated with the authentication session.
        /// </summary>
        public Dictionary<string,object> Tags
        {
            get{ return m_pTags; }
        }
        
        #endregion

    }
}
