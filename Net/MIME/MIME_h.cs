using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.MIME
{
    /// <summary>
    /// Represents a MIME header field as defined in RFC 2045 section 3.
    /// </summary>
    /// <remarks>
    /// Derived classes provide strongly typed access to specific MIME
    /// header field values.
    /// </remarks>
    public abstract class MIME_h
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MIME_h"/> class.
        /// </summary>
        protected MIME_h()
        {
        }

                
        #region method ToString

        /// <summary>
        /// Returns the serialized header field.
        /// </summary>
        /// <returns>
        /// Returns the serialized header field.
        /// </returns>
        public override string ToString()
        {
            return ToString(HeaderEncoding.Utf8,false);
        }

        /// <summary>
        /// Returns the serialized header field, including the terminating CRLF.
        /// </summary>
        /// <param name="encoding">
        /// Specifies how the header field is encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used, ASCII-compatible
        /// encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <param name="reEncode">
        /// Specifies whether the header field is regenerated. If
        /// <see langword="false"/> and the parsed value is unchanged, its original
        /// representation may be returned.
        /// </param>
        /// <returns>The serialized header field.</returns>
        public abstract string ToString(HeaderEncoding encoding,bool reEncode);

        /// <summary>
        /// Returns the serialized header field using the specified UTF-8 mode.
        /// </summary>
        /// <param name="utf8">
        /// Specifies whether UTF-8 encoding is used. When <see langword="false"/>,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <param name="reEncode">
        /// Specifies whether the header field is regenerated and re-encoded.
        /// If <see langword="false"/> and the parsed value is unchanged, its
        /// original representation may be returned.
        /// </param>
        /// <returns>The serialized header field.</returns>
        /// <remarks>
        /// This method is obsolete and will be removed in a future version.
        /// Use <see cref="ToString(HeaderEncoding, bool)"/> instead.
        /// </remarks>
        [Obsolete("This method will be removed in a future version. Use ToString(HeaderEncoding, bool) instead.")]
        public string ToString(bool utf8,bool reEncode)
        {
            return ToString(utf8 ? HeaderEncoding.Utf8 : HeaderEncoding.AsciiIfPossible, reEncode);
        }

        #endregion

        #region method ValueToString

        /// <summary>
        /// Returns the serialized header field value.
        /// </summary>
        /// <returns>
        /// Returns the serialized header field value.
        /// </returns>
        public string ValueToString()
        {
            return ValueToString(HeaderEncoding.Utf8,false);
        }

        /// <summary>
        /// Returns the serialized header field value as a string.
        /// </summary>
        /// <param name="encoding">
        /// Specifies how the header field is encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used, ASCII-compatible
        /// encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <param name="reEncode">
        /// Specifies whether the header field is regenerated and re-encoded.
        /// If <see langword="false"/> and the parsed value is unchanged, its
        /// original representation may be returned.
        /// </param>
        /// <returns>
        /// The serialized header field value, excluding the field name and
        /// terminating CRLF.
        /// </returns>
        public string ValueToString(HeaderEncoding encoding, bool reEncode)
        {
            string header = ToString(encoding, reEncode);

            int index = header.IndexOf(':');
            if (index < 0) {
                throw new FormatException("The serialized header field does not contain a field name separator.");
            }

            return header[(index + 1)..].TrimStart(' ', '\t').TrimEnd('\r', '\n');
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether this header field has been modified
        /// since it was loaded.
        /// </summary>
        /// <remarks>
        /// Newly created header fields always have a value of
        /// <see langword="true"/>.
        /// </remarks>
        /// <exception cref="ObjectDisposedException">
        /// Raised when this instance is disposed and this property is accessed.
        /// </exception>
        public abstract bool IsModified
        {
            get;
        }

        /// <summary>
        /// Gets the header field name.
        /// </summary>
        /// <remarks>
        /// Examples include <c>Content-Type</c>, <c>Content-Disposition</c>,
        /// and <c>Subject</c>.
        /// </remarks>
        public abstract string Name
        {
            get;
        }

        /// <summary>
        /// Gets a value indicating whether the header field cannot be serialized
        /// using ASCII-compatible encoding.
        /// </summary>
        /// <remarks>
        /// Derived header fields may override this property when their values
        /// require UTF-8 serialization and cannot be represented using
        /// ASCII-compatible encoding mechanisms, such as RFC 2047 encoded-words.
        /// </remarks>
        public virtual bool RequiresUtf8 => false;

        #endregion

    }
}
