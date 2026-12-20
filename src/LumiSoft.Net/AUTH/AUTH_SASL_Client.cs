using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.AUTH
{
    /// <summary>
    /// Represents the base class for client-side SASL authentication mechanisms.
    /// </summary>
    /// <remarks>
    /// SASL authentication mechanisms are defined by RFC 4422.
    /// </remarks>
    public abstract class AUTH_SASL_Client
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AUTH_SASL_Client"/> class.
        /// </summary>
        public AUTH_SASL_Client()
        {
        }


        #region abstract method Continue

        /// <summary>
        /// Continues the authentication process asynchronously.
        /// </summary>
        /// <param name="serverResponse">
        /// The SASL response received from the server.
        /// </param>
        /// <returns>
        /// A task whose result contains the response that must be sent to the server.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="serverResponse"/> is <see langword="null"/>
        /// and the current authentication state requires a server response.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when authentication has already completed.
        /// </exception>
        public abstract Task<byte[]> ContinueAsync(byte[]? serverResponse);

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the authentication exchange has completed.
        /// </summary>
        public abstract bool IsCompleted
        {
            get;
        }

        /// <summary>
        /// Gets the IANA-registered SASL authentication mechanism name.
        /// </summary>
        /// <remarks>
        /// The registered list is available at:
        /// https://www.iana.org/assignments/sasl-mechanisms
        /// </remarks>
        public abstract string Name
        {
            get;
        }

        /// <summary>
        /// Gets the authentication identity used by this mechanism.
        /// </summary>
        public abstract string UserName
        {
            get;
        }

        /// <summary>
        /// Gets a value indicating whether the mechanism supports an initial client response.
        /// </summary>
        /// <remarks>
        /// When this property returns <see langword="true"/>, the client may send
        /// an authentication response together with the initial AUTHENTICATE command,
        /// avoiding an additional challenge-response round trip.
        /// </remarks>
        public virtual bool SupportsInitialResponse
        {
            get{ return false; }
        }

        #endregion
    }
}
