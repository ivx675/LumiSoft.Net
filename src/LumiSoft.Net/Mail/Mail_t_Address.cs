using System;
using System.Collections.Generic;
using System.Text;

using LumiSoft.Net.MIME;

namespace LumiSoft.Net.Mail
{
    /// <summary>
    /// Represents an RFC 5322 address.
    /// </summary>
    /// <remarks>
    /// This is the base class for <see cref="Mail_t_Mailbox"/> and
    /// <see cref="Mail_t_Group"/> address types.
    /// </remarks>
    public abstract class Mail_t_Address
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Mail_t_Address"/> class.
        /// </summary>
        protected Mail_t_Address()
        {
        }


        #region abstract method ToString

        /// <summary>
        /// Returns the address in its serialized mail-header format.
        /// </summary>
        /// <param name="encoding">
        /// Specifies how the address is encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <returns>The serialized address.</returns>
        public abstract string ToString(HeaderEncoding encoding);

        /// <summary>
        /// Returns the address in its serialized mail-header format.
        /// </summary>
        /// <returns>The serialized address.</returns>
        public override string ToString()
        {
            return ToString(HeaderEncoding.Utf8);
        }

        /// <summary>
        /// Returns the address in its serialized mail-header format.
        /// </summary>
        /// <param name="utf8">
        /// Specifies whether UTF-8 encoding is used. When <see langword="false"/>,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <returns>The serialized address.</returns>
        /// <remarks>
        /// This method is obsolete and will be removed in a future version.
        /// Use <see cref="ToString(HeaderEncoding)"/> instead.
        /// </remarks>
        [Obsolete("This method will be removed in a future version. Use ToString(HeaderEncoding) instead.")]
        public string ToString(bool utf8)
        {
            return ToString(utf8 ? HeaderEncoding.Utf8 : HeaderEncoding.AsciiIfPossible);
        }

        #endregion


        #region Poperties implementation

        /// <summary>
        /// Gets a value indicating whether the address requires UTF-8
        /// and cannot be serialized using ASCII-compatible encoding.
        /// </summary>
        /// <remarks>
        /// Derived address types determine whether ASCII-compatible encoding,
        /// such as RFC 2047 encoded-words or IDNA, can represent their values.
        /// </remarks>
        public abstract bool RequiresUtf8
        {
            get;
        }

        #endregion
    }
}
