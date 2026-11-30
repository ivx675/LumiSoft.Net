using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements "PLAIN" authenticaiton. Defined in RFC 4616.
    /// </summary>
    public class AUTH_SASL_Server_Plain : AUTH_SASL_Server
    {
        private bool   m_IsCompleted              = false;
        private bool   m_IsAuthenticated          = false;
        private bool   m_RequiresSecureConnection = false;
        private string m_UserName                 = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Server_Plain"/> class.
        /// </summary>
        /// <param name="requiresSecureConnection">
        /// Specifies whether this mechanism is available only over a secure connection.
        /// </param>
        public AUTH_SASL_Server_Plain(bool requiresSecureConnection)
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

            /* RFC 4616.2. PLAIN SASL Mechanism.                
                The mechanism consists of a single message, a string of [UTF-8]
                encoded [Unicode] characters, from the client to the server.  The
                client presents the authorization identity (identity to act as),
                followed by a NUL (U+0000) character, followed by the authentication
                identity (identity whose password will be used), followed by a NUL
                (U+0000) character, followed by the clear-text password.  As with
                other SASL mechanisms, the client does not provide an authorization
                identity when it wishes the server to derive an identity from the
                credentials and use that as the authorization identity.
             
                message   = [authzid] UTF8NUL authcid UTF8NUL passwd
             
                Example:
                    C: a002 AUTHENTICATE "PLAIN"
                    S: + ""
                    C: {21}
                    C: <NUL>tim<NUL>tanstaaftanstaaf
                    S: a002 OK "Authenticated"
            */

            if(clientResponse.Length == 0){
                return [];
            }
            // Parse response
            else{
                string[] authzid_authcid_passwd = Encoding.UTF8.GetString(clientResponse).Split('\0');
                if(authzid_authcid_passwd.Length == 3 && !string.IsNullOrEmpty(authzid_authcid_passwd[1])){  
                    m_UserName = authzid_authcid_passwd[1];

                    if(this.AuthenticateAsync != null) { 
                        AUTH_e_Authenticate eArgs = new AUTH_e_Authenticate(
                            authzid_authcid_passwd[0],authzid_authcid_passwd[1],authzid_authcid_passwd[2]);
                        await this.AuthenticateAsync(eArgs);

                        m_IsAuthenticated = eArgs.IsAuthenticated;
                    }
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
            get { return "PLAIN"; }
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
