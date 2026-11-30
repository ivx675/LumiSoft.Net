using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Provides user information requested by authentication mechanisms.
    /// </summary>
    public class AUTH_e_UserInfo : EventArgs
    {
        private bool   m_UserExists = false;
        private string m_UserName   = "";
        private string m_Password   = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_e_UserInfo"/> class.
        /// </summary>
        /// <param name="userName">
        /// The user name whose information is being requested.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="userName"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="userName"/> is empty.
        /// </exception>
        public AUTH_e_UserInfo(string userName)
        {
            if(userName == null){
                throw new ArgumentNullException(nameof(userName));
            }
            if(userName == string.Empty){
                throw new ArgumentException("Argument 'userName' value must be specified.",nameof(userName));
            }

            m_UserName = userName;
        }


        #region Properties implementation

        /// <summary>
        /// Gets or sets a value indicating whether the requested user exists.
        /// </summary>
        public bool UserExists 
        {
            get{ return m_UserExists; }

            set{ m_UserExists = value; }
        }

        /// <summary>
        /// Gets the user name whose information was requested.
        /// </summary>
        public string UserName
        {
            get{ return m_UserName; }
        }

        /// <summary>
        /// Gets or sets the user's password.
        /// </summary>
        /// <remarks>
        /// Authentication mechanisms such as CRAM-MD5 and DIGEST-MD5 may require
        /// access to the user's password in order to validate authentication
        /// responses.
        /// </remarks>
        public string Password
        {
            get{ return m_Password; }

            set{ m_Password = value; }
        }

        #endregion

    }
}
