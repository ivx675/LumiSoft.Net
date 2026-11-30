using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "DIGEST-MD5" authentication mechanism as defined in RFC 2831.
    /// </summary>
    /// <remarks>
    /// DIGEST-MD5 uses a challenge-response exchange and avoids transmitting the
    /// password in clear text.
    /// </remarks>
    public class AUTH_SASL_Client_DigestMd5 : AUTH_SASL_Client
    {
        private bool                          m_IsCompleted = false;
        private int                           m_State       = 0;
        private string                        m_Protocol;
        private string                        m_ServerName;
        private string                        m_UserName;
        private string                        m_Password;
        private AUTH_SASL_DigestMD5_Response? m_pResponse   = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Client_DigestMd5"/> class.
        /// </summary>
        /// <param name="protocol">
        /// The application protocol name, for example "SMTP", "IMAP", or "POP3".
        /// </param>
        /// <param name="server">
        /// The remote server host name or IP address.
        /// </param>
        /// <param name="userName">
        /// The authentication identity.
        /// </param>
        /// <param name="password">
        /// The user's password.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="protocol"/>, <paramref name="server"/>,
        /// <paramref name="userName"/>, or <paramref name="password"/> is
        /// <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="protocol"/>, <paramref name="server"/>,
        /// or <paramref name="userName"/> is empty.
        /// </exception>
        public AUTH_SASL_Client_DigestMd5(string protocol,string server,string userName,string password)
        {
            if(protocol == null){
                throw new ArgumentNullException(nameof(protocol));
            }
            if(protocol == string.Empty){
                throw new ArgumentException("Argument 'protocol' value must be specified.",nameof(protocol));
            }
            if(server == null){
                throw new ArgumentNullException(nameof(server));
            }
            if(server == string.Empty){
                throw new ArgumentException("Argument 'server' value must be specified.",nameof(server));
            }
            if(userName == null){
                throw new ArgumentNullException(nameof(userName));
            }
            if(userName == string.Empty){
                throw new ArgumentException("Argument 'username' value must be specified.",nameof(userName));
            }
            if(password == null){
                throw new ArgumentNullException(nameof(password));
            }

            m_Protocol   = protocol;
            m_ServerName = server;
            m_UserName   = userName;
            m_Password   = password;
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

            /* RFC 2831.
                The base64-decoded version of the SASL exchange is:

                S: realm="elwood.innosoft.com",nonce="OA6MG9tEQGm2hh",qop="auth",
                   algorithm=md5-sess,charset=utf-8
                C: charset=utf-8,username="chris",realm="elwood.innosoft.com",
                   nonce="OA6MG9tEQGm2hh",nc=00000001,cnonce="OA6MHXh6VqTrRk",
                   digest-uri="imap/elwood.innosoft.com",
                   response=d388dad90d4bbd760a152321f2143af7,qop=auth
                S: rspauth=ea40f60335c427b5527b84dbabcdfffd
                C: 
                S: ok

                The password in this example was "secret".
            */

            if(m_State == 0){
                m_State++;

                // Parse server challenge.
                AUTH_SASL_DigestMD5_Challenge challenge = AUTH_SASL_DigestMD5_Challenge.Parse(Encoding.UTF8.GetString(serverResponse));

                // Construct our response to server challenge.
                m_pResponse = new AUTH_SASL_DigestMD5_Response(
                    challenge,
                    challenge.Realm[0],
                    m_UserName,
                    m_Password,
                    Guid.NewGuid().ToString().Replace("-",""),
                    1,
                    challenge.QopOptions[0],
                    m_Protocol + "/" + m_ServerName
                );

                return Task.FromResult(Encoding.UTF8.GetBytes(m_pResponse.ToResponse()));
            }
            else if(m_State == 1){
                m_State++;
                m_IsCompleted = true;

                // Server server 'rspauth' value mismatch with local 'rspauth' value. Abort auth.
                if(!string.Equals(Encoding.UTF8.GetString(serverResponse),m_pResponse?.ToRspauthResponse(m_UserName,m_Password),StringComparison.InvariantCultureIgnoreCase)){
                    return Task.FromResult(new byte[]{(byte)'='});
                }
                else{
                    return Task.FromResult(new byte[0]);
                }                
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
            get { return "DIGEST-MD5"; }
        }

        /// <summary>
        /// Gets the authentication identity used by this mechanism.
        /// </summary>
        public override string UserName
        {
            get{ return m_UserName; }
        }

        #endregion
    }
}
