using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "OAUTHBEARER" authentication mechanism as defined in RFC 7628.
    /// </summary>
    /// <remarks>
    /// Authentication is performed by validating an OAuth 2.0 bearer token
    /// supplied by the client.
    /// </remarks>
    public class AUTH_SASL_Server_OAuthBearer : AUTH_SASL_Server
    {
        private bool   m_IsCompleted              = false;
        private bool   m_IsAuthenticated          = false;
        private bool   m_RequiresSecureConnection = true;
        private string m_UserName                 = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Server_OAuthBearer"/> class.
        /// </summary>
        /// <param name="requiresSecureConnection">
        /// Specifies whether this mechanism is available only over a secure connection.
        /// </param>
        public AUTH_SASL_Server_OAuthBearer(bool requiresSecureConnection)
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

            string token = Encoding.UTF8.GetString(clientResponse);

            if(this.ValidateTokenAsync != null){
                AUTH_e_ValidateOAuthToken eArgs =
                    new AUTH_e_ValidateOAuthToken(token);

                await this.ValidateTokenAsync(eArgs);

                m_IsAuthenticated = eArgs.IsAuthenticated;
                m_UserName        = eArgs.UserName ?? "";
            }

            m_IsCompleted = true;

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
            get{ return "OAUTHBEARER"; }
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
        /// Occurs when the authentication mechanism needs to validate an OAuth bearer token.
        /// </summary>
        /// <remarks>
        /// The event handler should validate the supplied token and populate
        /// the authentication result in the provided
        /// <see cref="AUTH_e_ValidateOAuthToken"/> instance.
        /// </remarks>
        public event Func<AUTH_e_ValidateOAuthToken,Task>? ValidateTokenAsync;

        #endregion
    }
}