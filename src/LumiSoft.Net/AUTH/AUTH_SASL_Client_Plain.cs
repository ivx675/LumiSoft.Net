using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "PLAIN" authentication mechanism as defined in RFC 4616.
    /// </summary>
    public class AUTH_SASL_Client_Plain : AUTH_SASL_Client
    {
        private bool   m_IsCompleted = false;
        private int    m_State       = 0;
        private string m_UserName;
        private string m_Password;

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Client_Plain"/> class.
        /// </summary>
        /// <param name="userName">
        /// The authentication identity.
        /// </param>
        /// <param name="password">
        /// The user's password.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="userName"/> or <paramref name="password"/> is
        /// <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="userName"/> is empty.
        /// </exception>
        public AUTH_SASL_Client_Plain(string userName,string password)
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
        /// The SASL response received from the server.
        /// </param>
        /// <returns>
        /// A task whose result contains the response that must be sent to the server.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when authentication has already completed.
        /// </exception>
        public override Task<byte[]> ContinueAsync(byte[]? serverResponse)
        {
            if(m_IsCompleted){
                throw new InvalidOperationException("Authentication is completed.");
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

            if(m_State == 0){
                m_State++;
                m_IsCompleted = true;

                return Task.FromResult(Encoding.UTF8.GetBytes("\0" + m_UserName + "\0" + m_Password));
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
            get { return "PLAIN"; }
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
        /// The PLAIN mechanism can transmit credentials as part of the initial
        /// authentication request, avoiding an additional challenge-response round trip.
        /// </remarks>
        public override bool SupportsInitialResponse
        {
            get{ return true; }
        }

        #endregion
    }
}
