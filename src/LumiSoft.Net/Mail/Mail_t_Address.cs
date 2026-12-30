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


        #region static method Parse

        /// <summary>
        /// Parses an RFC 5322 address string into either a <see cref="Mail_t_Group"/>
        /// or a <see cref="Mail_t_Mailbox"/>.
        /// </summary>
        /// <param name="value">The address string to parse.</param>
        /// <returns>A parsed <see cref="Mail_t_Address"/> instance.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="value"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="FormatException">
        /// Thrown when <paramref name="value"/> is empty or not a valid RFC 5322 address.
        /// </exception>
        public static Mail_t_Address Parse(string value)
        {
            if (value == null) {
                throw new ArgumentNullException(nameof(value));
            }

            string trimmed = value.Trim();
            if (trimmed.Length == 0) {
                throw new FormatException("Address value cannot be empty.");
            }

            // Distinguish a group (display-name ":" [group-list] ";") from a mailbox.
            if (IsGroup(trimmed)) {
                return Mail_t_Group.Parse(trimmed);
            }

            return Mail_t_Mailbox.Parse(trimmed);
        }

        #endregion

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
        

        #region static method IsGroup

        /// <summary>
        /// Quickly determines whether a trimmed address string is an RFC 5322 group
        /// by requiring a trailing <c>;</c> and an unquoted <c>:</c> before any <c>@</c> or <c>&lt;</c>.
        /// </summary>
        /// <param name="value">The trimmed address string to inspect.</param>
        /// <returns>
        /// <see langword="true"/> if the string ends with <c>;</c> and contains an unquoted
        /// <c>:</c> before <c>@</c> and <c>&lt;</c>; otherwise <see langword="false"/>.
        /// </returns>
        private static bool IsGroup(string value)
        {
            if (value.Length == 0 || value[value.Length - 1] != ';') {
                return false;
            }

            // Fast path for the common case: no quotes at all.
            int colonIndex = value.IndexOf(':');
            if (colonIndex <= 0) {
                return false;
            }

            if (value.IndexOf('"') < 0) {
                int atIndex = value.IndexOf('@');
                int angleIndex = value.IndexOf('<');
                return (atIndex < 0 || colonIndex < atIndex) &&
                       (angleIndex < 0 || colonIndex < angleIndex);
            }

            // Quoted path: respect escapes and quotes while scanning for ':' before '@' or '<'.
            bool inQuotes = false;
            for (int i = 0; i < value.Length - 1; i++) {
                char c = value[i];

                if (c == '\\' && inQuotes && i + 1 < value.Length - 1) {
                    i++;
                    continue;
                }

                if (c == '"') {
                    inQuotes = !inQuotes;
                }
                else if (!inQuotes) {
                    if (c == ':') {
                        return true;
                    }

                    if (c == '@' || c == '<') {
                        return false;
                    }
                }
            }

            return false;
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
