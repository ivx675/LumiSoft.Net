using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "XOAUTH" authentication mechanism.
    /// </summary>
    /// <remarks>
    /// XOAUTH is a legacy OAuth-based SASL mechanism that authenticates using a
    /// pre-generated OAuth authentication string.
    /// </remarks>
    public class AUTH_SASL_Client_XOAuth : AUTH_SASL_Client
    {
        private bool   m_IsCompleted = false;
        private string m_UserName;
        private string m_AuthString;       

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Client_XOAuth"/> class.
        /// </summary>
        /// <param name="userName">
        /// The authentication identity.
        /// </param>
        /// <param name="authString">
        /// The OAuth authentication string.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="userName"/> or <paramref name="authString"/>
        /// is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="userName"/> or <paramref name="authString"/>
        /// is empty.
        /// </exception>
        public AUTH_SASL_Client_XOAuth(string userName,string authString)
        {
            if(userName == null){
                throw new ArgumentNullException(nameof(userName));
            }
            if(userName == ""){
                throw new ArgumentException("Argument 'userName' value must be specified.",nameof(userName));
            }
            if(authString == null){
                throw new ArgumentNullException(nameof(authString));
            }
            if(authString == ""){
                throw new ArgumentException("Argument 'authString' value must be specified.",nameof(authString));
            }

            m_UserName   = userName;
            m_AuthString = authString;
        }


        #region method ContinueAsync

        /// <summary>
        /// Continues the authentication process asynchronously.
        /// </summary>
        /// <param name="serverResponse">
        /// The SASL response received from the server. This parameter is ignored by
        /// the XOAUTH mechanism.
        /// </param>
        /// <returns>
        /// A task whose result contains the initial XOAUTH authentication response.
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

            return Task.FromResult(Encoding.UTF8.GetBytes(m_AuthString));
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
            get { return "XOAUTH"; }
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
        /// XOAUTH sends the authentication data as part of the initial authentication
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
