using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH 
{
    /// <summary>
    /// Provides data for OAuth bearer token validation events.
    /// </summary>
    public class AUTH_e_ValidateOAuthToken : EventArgs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_e_ValidateOAuthToken"/> class.
        /// </summary>
        /// <param name="token">
        /// The OAuth bearer token supplied by the client.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="token"/> is <see langword="null"/>.
        /// </exception>
        public AUTH_e_ValidateOAuthToken(string token)
        {
            if(token == null){
                throw new ArgumentNullException(nameof(token));
            }

            Token = token;
        }

        /// <summary>
        /// Gets the OAuth bearer token supplied by the client.
        /// </summary>
        public string Token { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the token has been successfully validated.
        /// </summary>
        public bool IsAuthenticated { get; set; }

        /// <summary>
        /// Gets or sets the name of the authenticated user.
        /// </summary>
        /// <remarks>
        /// This value should be populated when <see cref="IsAuthenticated"/>
        /// is set to <see langword="true"/>.
        /// </remarks>
        public string UserName { get; set; } = "";
    }
}
