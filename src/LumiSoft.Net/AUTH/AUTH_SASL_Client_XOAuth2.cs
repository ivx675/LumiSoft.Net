using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "XOAUTH2" authentication mechanism.
    /// </summary>
    /// <remarks>
    /// XOAUTH2 is a non-standard OAuth-based SASL mechanism commonly used by
    /// mail servers and clients to authenticate using OAuth access tokens.
    /// </remarks>
    public class AUTH_SASL_Client_XOAuth2 : AUTH_SASL_Client
    {
        private bool   m_IsCompleted = false;
        private string m_UserName;
        private string m_AccessToken;

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Client_XOAuth2"/> class.
        /// </summary>
        /// <param name="userName">
        /// The authentication identity.
        /// </param>
        /// <param name="accessToken">
        /// The OAuth access token.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="userName"/> or <paramref name="accessToken"/>
        /// is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="userName"/> or <paramref name="accessToken"/>
        /// is empty.
        /// </exception>
        public AUTH_SASL_Client_XOAuth2(string userName, string accessToken)
        {
            if(userName == null){
                throw new ArgumentNullException(nameof(userName));
            }
            if(userName == ""){
                throw new ArgumentException("Argument 'userName' value must be specified.", nameof(userName));
            }
            if(accessToken == null){
                throw new ArgumentNullException(nameof(accessToken));
            }
            if(accessToken == ""){
                throw new ArgumentException("Argument 'accessToken' value must be specified.", nameof(accessToken));
            }

            m_UserName = userName;
            m_AccessToken = accessToken;
        }


        #region method ContinueAsync

        /// <summary>
        /// Continues the authentication process asynchronously.
        /// </summary>
        /// <param name="serverResponse">
        /// The SASL response received from the server. This parameter is ignored by
        /// the XOAUTH2 mechanism.
        /// </param>
        /// <returns>
        /// A task whose result contains the initial XOAUTH2 authentication response.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when authentication has already completed.
        /// </exception>
        public override Task<byte[]> ContinueAsync(byte[]? serverResponse)
        {
            if(m_IsCompleted){
                throw new InvalidOperationException("Authentication is completed.");
            }

            m_IsCompleted = true; 

            string initialClientResponse = "user=" + m_UserName + "\u0001auth=Bearer " + m_AccessToken + "\u0001\u0001"; 

            return Task.FromResult(Encoding.UTF8.GetBytes(initialClientResponse));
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
        /// Gets the SASL mechanism name.
        /// </summary>
        public override string Name
        {
            get{ return "XOAUTH2"; }
        }

        /// <summary>
        /// Gets the authentication identity used by this mechanism.
        /// </summary>
        public override string UserName
        {
            get{ return m_UserName; }
        }

        /// <summary>
        /// Gets a value indicating whether the mechanism supports an initial client response.
        /// </summary>
        /// <remarks>
        /// XOAUTH2 sends the access token as part of the initial authentication
        /// request and therefore does not require an additional challenge-response
        /// round trip.
        /// </remarks>
        public override bool SupportsInitialResponse
        {
            get{ return true; }
        }

        #endregion
    }
}
