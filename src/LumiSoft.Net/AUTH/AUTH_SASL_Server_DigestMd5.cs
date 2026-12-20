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
    /// user's password in clear text.
    ///
    /// This mechanism is retained for compatibility with legacy clients and
    /// servers but is considered obsolete for new deployments.
    /// </remarks>
    public class AUTH_SASL_Server_DigestMd5 : AUTH_SASL_Server
    {
        private bool   m_IsCompleted              = false;
        private bool   m_IsAuthenticated          = false;
        private bool   m_RequiresSecureConnection = false;
        private string m_Realm                    = "";
        private string m_Nonce                    = "";
        private string m_UserName                 = "";
        private int    m_State                    = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Server_DigestMd5"/> class.
        /// </summary>
        /// <param name="requiresSecureConnection">
        /// Specifies whether this mechanism is available only over a secure connection.
        /// </param>
        public AUTH_SASL_Server_DigestMd5(bool requiresSecureConnection)
        {
            m_RequiresSecureConnection = requiresSecureConnection;

            m_Nonce = Auth_HttpDigest.CreateNonce();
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
                
                AUTH_SASL_DigestMD5_Challenge callenge = new AUTH_SASL_DigestMD5_Challenge(new string[]{m_Realm},m_Nonce,new string[]{"auth"},false);
     
                return Encoding.UTF8.GetBytes(callenge.ToChallenge());
            }
            else if(m_State == 1){
                m_State++;

                try{
                    AUTH_SASL_DigestMD5_Response response = AUTH_SASL_DigestMD5_Response.Parse(Encoding.UTF8.GetString(clientResponse));

                    // Verify that the client responded to the expected realm and nonce.
                    if(m_Realm != response.Realm || m_Nonce != response.Nonce){
                        return Encoding.UTF8.GetBytes("rspauth=\"\"");
                    }

                    m_UserName = response.UserName;

                    if(this.GetUserInfoAsync!= null){
                        AUTH_e_UserInfo eArgs = new AUTH_e_UserInfo(response.UserName);
                        await GetUserInfoAsync(eArgs);
                        if(eArgs.UserExists){
                            if(response.Authenticate(eArgs.UserName,eArgs.Password)){
                                m_IsAuthenticated = true;

                                return Encoding.UTF8.GetBytes(response.ToRspauthResponse(eArgs.UserName,eArgs.Password));
                            }
                        }
                    }
                }
                catch{
                    // Authentication failed. Reject the authentication exchange.
                }

                return Encoding.UTF8.GetBytes("rspauth=\"\"");
            }
            else{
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
            get { return "DIGEST-MD5"; }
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
        /// Gets or sets the authentication realm.
        /// </summary>
        /// <remarks>
        /// Typically this is the host name or domain name presented to the client
        /// during authentication.
        /// </remarks>
        public string Realm
        {
            get{ return m_Realm; }

            set{
                if(value == null){
                    value = "";
                }
                m_Realm = value;
            }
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
        /// Occurs when the authentication mechanism requires user information in order
        /// to validate the client's response.
        /// </summary>
        /// <remarks>
        /// The event handler should populate the supplied
        /// <see cref="AUTH_e_UserInfo"/> instance with the requested user information.
        /// </remarks>
        public event Func<AUTH_e_UserInfo,Task>? GetUserInfoAsync;

        #endregion
    }
}
