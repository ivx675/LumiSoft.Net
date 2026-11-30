using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Provides data for user name and password authentication operations.
    /// </summary>
    public class AUTH_e_Authenticate : EventArgs
    {
        private bool   m_IsAuthenticated = false;
        private string m_AuthorizationID = "";
        private string m_UserName        = "";
        private string m_Password        = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_e_Authenticate"/> class.
        /// </summary>
        /// <param name="authorizationID">
        /// The authorization identity requested by the client.
        /// </param>
        /// <param name="userName">
        /// The authentication identity supplied by the client.
        /// </param>
        /// <param name="password">
        /// The password supplied by the client.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="userName"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="userName"/> is empty.
        /// </exception>
        public AUTH_e_Authenticate(string authorizationID,string userName,string password)
        {
            if(userName == null){
                throw new ArgumentNullException(nameof(userName));
            }
            if(userName == string.Empty){
                throw new ArgumentException("Argument 'userName' value must be specified.",nameof(userName));
            }

            m_AuthorizationID = authorizationID;
            m_UserName        = userName;
            m_Password        = password;
        }


        #region Properties implementation

        /// <summary>
        /// Gets or sets a value indicating whether the supplied credentials have been successfully authenticated.
        /// </summary>
        public bool IsAuthenticated
        {
            get{ return m_IsAuthenticated; }

            set{ m_IsAuthenticated = value; }
        }

        /// <summary>
        /// Gets the authorization identity requested by the client.
        /// </summary>
        /// <remarks>
        /// This value may be empty when no explicit authorization identity was supplied.
        /// </remarks>
        public string AuthorizationID
        {
            get{ return m_AuthorizationID; }
        }

        /// <summary>
        /// Gets the authentication identity supplied by the client.
        /// </summary>
        public string UserName
        {
            get{ return m_UserName; }
        }

        /// <summary>
        /// Gets the password supplied by the client.
        /// </summary>
        public string Password
        {
            get{ return m_Password; }
        }

        #endregion
    }
}
