using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "LOGIN" authentication mechanism.
    /// </summary>
    /// <remarks>
    /// LOGIN is a widely supported authentication mechanism that exchanges the
    /// user name and password in separate authentication steps.
    /// </remarks>
    public class AUTH_SASL_Client_Login : AUTH_SASL_Client
    {
        private bool   m_IsCompleted = false;
        private int    m_State       = 0;
        private string m_UserName;
        private string m_Password;

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Client_Login"/> class.
        /// </summary>
        /// <param name="userName">
        /// The authentication identity.
        /// </param>
        /// <param name="password">
        /// The user's password.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="userName"/> or <paramref name="password"/>
        /// is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="userName"/> is empty.
        /// </exception>
        public AUTH_SASL_Client_Login(string userName,string password)
        {
            if(userName == null){
                throw new ArgumentNullException(nameof(userName));
            }
            if(userName == string.Empty){
                throw new ArgumentException("Argument 'username' value must be specified.",nameof(userName));
            }
            if(password == null){
                throw new ArgumentNullException(nameof(password));
            }

            m_UserName = userName;
            m_Password = password;
        }


        #region method ContinueAsync

        /// <summary>
        /// Continues the authentication process asynchronously.
        /// </summary>
        /// <param name="serverResponse">
        /// The SASL challenge received from the server.
        /// </param>
        /// <returns>
        /// A task whose result contains the response that must be sent to the server.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="serverResponse"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when authentication has already completed.
        /// </exception>
        public override Task<byte[]> ContinueAsync(byte[]? serverResponse)
        {
            if(serverResponse == null){
                throw new ArgumentNullException(nameof(serverResponse));
            }
            if(m_IsCompleted){
                throw new InvalidOperationException("Authentication is completed.");
            }

            /* LOGIN authentication exchange.

                S: "Username:"
                C: userName
                S: "Password:"
                C: password

                NOTE: Some servers allow the user name to be supplied as an
                initial client response.
            */

            if(m_State == 0){
                m_State++;

                return Task.FromResult(Encoding.UTF8.GetBytes(m_UserName));
            }
            else if(m_State == 1){
                m_State++;
                m_IsCompleted = true;

                return Task.FromResult(Encoding.UTF8.GetBytes(m_Password));
            }
            else{
                throw new InvalidOperationException("Authentication is completed.");
            }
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
            get { return "LOGIN"; }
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
        /// The LOGIN mechanism can transmit the user name as part of the initial
        /// authentication request, allowing the server to skip the user name
        /// challenge and reducing the number of authentication round trips.
        /// </remarks>
        public override bool SupportsInitialResponse
        {
            get { return true; }
        }

        #endregion
    }
}
