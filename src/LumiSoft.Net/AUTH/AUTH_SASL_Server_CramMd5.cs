using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Implements the SASL "CRAM-MD5" authentication mechanism as defined in RFC 2195.
    /// </summary>
    /// <remarks>
    /// CRAM-MD5 uses a challenge-response exchange based on HMAC-MD5 and does not
    /// transmit the user's password in clear text.
    /// </remarks>
    public class AUTH_SASL_Server_CramMd5 : AUTH_SASL_Server
    {
        private bool   m_IsCompleted              = false;
        private bool   m_IsAuthenticated          = false;
        private bool   m_RequiresSecureConnection = false;
        private string m_UserName                 = "";
        private int    m_State                    = 0;
        private string m_Key                      = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Server_CramMd5"/> class.
        /// </summary>
        /// <param name="requiresSecureConnection">
        /// Specifies whether this mechanism is available only over a secure connection.
        /// </param>
        public AUTH_SASL_Server_CramMd5(bool requiresSecureConnection)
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
            m_State           = 0;
            m_Key             = "";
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

            /* RFC 2195 2. Challenge-Response Authentication Mechanism.
                The authentication type associated with CRAM is "CRAM-MD5".

                The data encoded in the first ready response contains an
                presumptively arbitrary string of random digits, a timestamp, and the
                fully-qualified primary host name of the server.  The syntax of the
                unencoded form must correspond to that of an RFC 822 'msg-id'
                [RFC822] as described in [POP3].

                The client makes note of the data and then responds with a string
                consisting of the user name, a space, and a 'digest'.  The latter is
                computed by applying the keyed MD5 algorithm from [KEYED-MD5] where
                the key is a shared secret and the digested text is the timestamp
                (including angle-brackets).

                This shared secret is a string known only to the client and server.
                The `digest' parameter itself is a 16-octet value which is sent in
                hexadecimal format, using lower-case ASCII characters.

                When the server receives this client response, it verifies the digest
                provided.  If the digest is correct, the server should consider the
                client authenticated and respond appropriately.
              
                Example:
                    The examples in this document show the use of the CRAM mechanism with
                    the IMAP4 AUTHENTICATE command [IMAP-AUTH].  The base64 encoding of
                    the challenges and responses is part of the IMAP4 AUTHENTICATE
                    command, not part of the CRAM specification itself.

                    S: * OK IMAP4 Server
                    C: A0001 AUTHENTICATE CRAM-MD5
                    S: + PDE4OTYuNjk3MTcwOTUyQHBvc3RvZmZpY2UucmVzdG9uLm1jaS5uZXQ+
                    C: dGltIGI5MTNhNjAyYzdlZGE3YTQ5NWI0ZTZlNzMzNGQzODkw
                    S: A0001 OK CRAM authentication successful

                    In this example, the shared secret is the string
                    'tanstaaftanstaaf'.  Hence, the Keyed MD5 digest is produced by
                    calculating

                    MD5((tanstaaftanstaaf XOR opad),
                        MD5((tanstaaftanstaaf XOR ipad),
                        <1896.697170952@postoffice.reston.mci.net>))

                    where ipad and opad are as defined in the keyed-MD5 Work in
                    Progress [KEYED-MD5] and the string shown in the challenge is the
                    base64 encoding of <1896.697170952@postoffice.reston.mci.net>. The
                    shared secret is null-padded to a length of 64 bytes. If the
                    shared secret is longer than 64 bytes, the MD5 digest of the
                    shared secret is used as a 16 byte input to the keyed MD5
                    calculation.

                    This produces a digest value (in hexadecimal) of

                        b913a602c7eda7a495b4e6e7334d3890

                    The user name is then prepended to it, forming

                        tim b913a602c7eda7a495b4e6e7334d3890

                    Which is then base64 encoded to meet the requirements of the IMAP4
                    AUTHENTICATE command (or the similar POP3 AUTH command), yielding

                    dGltIGI5MTNhNjAyYzdlZGE3YTQ5NWI0ZTZlNzMzNGQzODkw
            */

            if(m_State == 0){
                m_State++;
                m_Key = "<" + Guid.NewGuid().ToString() + "@host" + ">";

                return Encoding.UTF8.GetBytes(m_Key);
            }
            else{
                // Parse client response. response = userName SP hash.
                string[] user_hash = Encoding.UTF8.GetString(clientResponse).Split(' ');
                if(user_hash.Length == 2 && !string.IsNullOrEmpty(user_hash[0])){
                    m_UserName = user_hash[0];

                    if(this.GetUserInfoAsync!= null){
                        AUTH_e_UserInfo eArgs = new AUTH_e_UserInfo(user_hash[0]);
                        await GetUserInfoAsync(eArgs);
                        if(eArgs.UserExists){
                            // hash = Hex(HmacMd5(hashKey,password))
                            string hash = Net_Utils.ToHex(HmacMd5(m_Key,eArgs.Password));
                            if(hash == user_hash[1]){
                                m_IsAuthenticated = true;
                            }
                        }
                    }
                }

                m_IsCompleted = true;
            }

            return null;
        }

        #endregion


        #region method HmacMd5

		/// <summary>
        /// Computes an HMAC-MD5 hash for the specified text using the specified key.
        /// </summary>
        /// <param name="hashKey">
        /// The key used to compute the HMAC-MD5 hash.
        /// </param>
        /// <param name="text">
        /// The text to hash.
        /// </param>
        /// <returns>
        /// The computed HMAC-MD5 hash value.
        /// </returns>
		private byte[] HmacMd5(string hashKey,string text)
		{
			HMACMD5 kMd5 = new HMACMD5(Encoding.Default.GetBytes(text));
			
			return kMd5.ComputeHash(Encoding.ASCII.GetBytes(hashKey));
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
            get { return "CRAM-MD5"; }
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
