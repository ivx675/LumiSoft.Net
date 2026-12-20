using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "LOGIN" authentication mechanism.
    /// </summary>
    /// <remarks>
    /// The LOGIN mechanism is widely supported but is not standardized by an RFC.
    /// User name and password are exchanged in separate authentication steps.
    /// </remarks>
    public class AUTH_SASL_Server_Login : AUTH_SASL_Server
    {
        private bool   m_IsCompleted              = false;
        private bool   m_IsAuthenticated          = false;
        private bool   m_RequiresSecureConnection = false;
        private string m_UserName                 = "";
        private string m_Password                 = "";
        private int    m_State                    = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Server_Login"/> class.
        /// </summary>
        /// <param name="requiresSecureConnection">
        /// Specifies whether this mechanism is available only over a secure connection.
        /// </param>
        public AUTH_SASL_Server_Login(bool requiresSecureConnection)
        {
            m_RequiresSecureConnection = requiresSecureConnection;
        }


        #region override method Reset

        /// <summary>
        /// Resets any authentication state data.
        /// </summary>
        public override void Reset()
        {
            m_IsCompleted     = false;
            m_IsAuthenticated = false;
            m_UserName        = "";
            m_Password        = "";
            m_State           = 0;
        }

        #endregion

        #region override method ContinueAsync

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
        public override async Task<byte[]?> ContinueAsync(byte[] clientResponse)
        {
            if(clientResponse == null){
                throw new ArgumentNullException(nameof(clientResponse));
            }

            /* LOGIN authentication exchange.

                S: "Username:"
                C: userName
                S: "Password:"
                C: password

                NOTE: The user name may be included in the initial client response,
                allowing the server to skip the username challenge.
            */

            // User name provided, so skip that state.
            if(m_State == 0 && clientResponse.Length > 0){
                m_State++;
            }

            if(m_State == 0){
                m_State++;

                return Encoding.ASCII.GetBytes("UserName:");
            }
            else if(m_State == 1){
                m_State++;
                m_UserName = Encoding.UTF8.GetString(clientResponse);
            
                return Encoding.ASCII.GetBytes("Password:");
            }
            else{
                m_Password = Encoding.UTF8.GetString(clientResponse);

                if(this.AuthenticateAsync != null) { 
                    AUTH_e_Authenticate eArgs = new AUTH_e_Authenticate("",m_UserName,m_Password);
                    await this.AuthenticateAsync(eArgs);

                    m_IsAuthenticated = eArgs.IsAuthenticated;
                }

                m_IsCompleted = true;
            }

            return null;
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the authentication exchange has completed.
        /// </summary>
        public override bool IsCompleted
        {
            get{ return m_IsCompleted; }
        }

        /// <summary>
        /// Gets a value indicating whether the user has been authenticated successfully.
        /// </summary>
        public override bool IsAuthenticated
        {
            get{ return m_IsAuthenticated; }
        }

        /// <summary>
        /// Gets the SASL mechanism name.
        /// </summary>
        public override string Name
        {
            get { return "LOGIN"; }
        }

        /// <summary>
        /// Gets a value indicating whether this SASL mechanism requires a secure connection.
        /// </summary>
        /// <remarks>
        /// Authentication using this mechanism is permitted only when the session is
        /// protected by TLS or another secure transport.
        /// </remarks>
        public override bool RequiresSecureConnection
        {
            get{ return m_RequiresSecureConnection; }
        }

        /// <summary>
        /// Gets the name of the authenticated user.
        /// </summary>
        public override string UserName
        {
            get{ return m_UserName; }
        }

        #endregion

        #region Events implementation

        /// <summary>
        /// Occurs when the authentication mechanism needs to validate the credentials
        /// supplied by the client.
        /// </summary>
        /// <remarks>
        /// The event handler should set the authentication result in the provided
        /// <see cref="AUTH_e_Authenticate"/> instance.
        /// </remarks>
        public event Func<AUTH_e_Authenticate,Task>? AuthenticateAsync;

        #endregion
    }
}
