using LumiSoft.Net.MIME;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LumiSoft.Net.Mail
{
    /// <summary>
    /// Represents a <c>Return-Path</c> header field.
    /// </summary>
    /// <remarks>
    /// Defined by RFC 5322, section 3.6.7.
    /// A Return-Path field contains a path enclosed in angle brackets,
    /// or an empty path represented by <c>&lt;&gt;</c>.
    /// </remarks>
    public class Mail_h_ReturnPath : MIME_h
    {
        private string?   m_ParseValue = null;
        private AddrSpec? m_pAddress   = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="Mail_h_ReturnPath"/> class.
        /// </summary>
        /// <param name="address">
        /// The return-path email address. Specify <see langword="null"/> or an
        /// empty string to represent the null reverse-path (<c>&lt;&gt;</c>).
        /// </param>
        /// <exception cref="FormatException">
        /// Thrown if <paramref name="address"/> is not a valid email address.
        /// </exception>
        public Mail_h_ReturnPath(string? address)
        {
            if(!string.IsNullOrEmpty(address)) {
                m_pAddress = AddrSpec.Parse(address);
            }
        }


        #region static method Parse

        /// <summary>
        /// Parses a <c>Return-Path</c> header field from its serialized representation.
        /// </summary>
        /// <param name="value">The serialized header field, including its name; for example, <c>Return-Path: &lt;john.doe@domain.com&gt;</c>.</param>
        /// <returns>A parsed <see cref="Mail_h_ReturnPath"/> instance.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        /// <exception cref="ParseException">Thrown when <paramref name="value"/> does not contain a header field name and value.</exception>
        /// <exception cref="FormatException">
        /// Thrown if the return-path contains an invalid email address.
        /// </exception>
        public static Mail_h_ReturnPath Parse(string value)
        {
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            string[] name_value = value.Split(new char[]{':'},2);
            if(name_value.Length != 2){
                throw new ParseException("The Return-Path header field must contain a field name followed by a colon.");
            }

            MIME_Reader r = new MIME_Reader(name_value[1].Trim());
            r.ToFirstChar();
            string? address = null;
            // Return-Path missing <>, some server won't be honor RFC.            
            if (!r.StartsWith("<")){
                address = r.ToEnd();
            }
            else{
                address = r.ReadParenthesized();
            }

            Mail_h_ReturnPath retVal = new Mail_h_ReturnPath(address);
            retVal.m_ParseValue = value;

            return retVal;
        }

        #endregion


        #region override method ToString

        /// <summary>
        /// Returns the serialized <c>Return-Path</c> header field,
        /// including the terminating CRLF.
        /// </summary>
        /// <param name="encoding">
        /// Specifies how the header field is encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <param name="reEncode">
        /// Specifies whether the header field is regenerated. If
        /// <see langword="false"/> and the parsed value is unchanged, its original
        /// representation is returned.
        /// </param>
        /// <returns>The serialized header field.</returns>
        public override string ToString(HeaderEncoding encoding,bool reEncode)
        {
            if(m_ParseValue != null && !reEncode && !this.IsModified){
                return m_ParseValue;
            }

            if(m_pAddress == null){
                return "Return-Path: <>\r\n";
            }
            else{
                bool utf8 = encoding == HeaderEncoding.Utf8 || m_pAddress.RequiresUtf8;

                return "Return-Path: <" + m_pAddress.ToString(!utf8) + ">\r\n";
            }
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether this header field has been modified
        /// since it was parsed.
        /// </summary>
        public override bool IsModified
        {
            get{ return m_ParseValue == null; }
        }

        /// <summary>
        /// Gets the header field name, which is always <c>Return-Path</c>.
        /// </summary>
        public override string Name
        {
            get{ return "Return-Path"; }
        }

        /// <summary>
        /// Gets a value indicating whether the return-path address requires UTF-8
        /// and cannot be serialized using ASCII-compatible encoding.
        /// </summary>
        /// <remarks>
        /// Returns <see langword="true"/> when the address contains a non-ASCII
        /// local-part. Internationalized domain names can be represented using IDNA.
        /// </remarks>
        public override bool RequiresUtf8
        {
            get{ return m_pAddress != null && m_pAddress.RequiresUtf8; }
        }

        /// <summary>
        /// Gets the mailbox address. A <see langword="null"/> value represents the null path.
        /// </summary>
        public string? Address
        {
            get{ return m_pAddress?.ToString(); }
        }

        #endregion
    }
}
