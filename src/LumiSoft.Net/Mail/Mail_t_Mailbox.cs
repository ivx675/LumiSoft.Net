using LumiSoft.Net.MIME;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LumiSoft.Net.Mail
{    
    /// <summary>
    /// Represents a mailbox address.
    /// </summary>
    /// <remarks>
    /// Defined by RFC 5322, section 3.4. A mailbox may contain an optional
    /// display name and an angle-address, or an addr-spec by itself.
    ///
    /// <code>
    /// mailbox    = name-addr / addr-spec
    /// name-addr  = [display-name] angle-addr
    /// angle-addr = [CFWS] &quot;&lt;&quot; addr-spec &quot;&gt;&quot; [CFWS]
    /// addr-spec  = local-part &quot;@&quot; domain
    /// </code>
    /// </remarks>
    public class Mail_t_Mailbox : Mail_t_Address
    {
        private string?  m_DisplayName = null;
        private AddrSpec m_pAddress;

        /// <summary>
        /// Initializes a new instance of the <see cref="Mail_t_Mailbox"/> class.
        /// </summary>
        /// <param name="displayName">The optional display name.</param>
        /// <param name="address">The mailbox email address.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="address"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="displayName"/> contains invalid control characters.
        /// </exception>
        /// <exception cref="FormatException">
        /// Thrown if <paramref name="address"/> is not a valid email address.
        /// </exception>
        public Mail_t_Mailbox(string? displayName, string address)
            : this(displayName, AddrSpec.Parse(address))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Mail_t_Mailbox"/> class.
        /// </summary>
        /// <param name="displayName">The optional display name.</param>
        /// <param name="address">The parsed mailbox email address.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="address"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="displayName"/> contains invalid control characters.
        /// </exception>
        public Mail_t_Mailbox(string? displayName, AddrSpec address)
        {
            if(TextUtils.ContainsControlChars(displayName, allowHorizontalTab: true)) {
                throw new ArgumentException("The display name contains invalid control characters.", nameof(displayName));
            }
            ArgumentNullException.ThrowIfNull(address);

            m_DisplayName = displayName;
            m_pAddress = address;
        }


        #region static method Parse

        /// <summary>
        /// Parses a mailbox from the specified string.
        /// </summary>
        /// <param name="value">The serialized mailbox value, such as <c>user@example.com</c> or <c>John Doe &lt;user@example.com&gt;</c>.</param>
        /// <returns>The parsed mailbox.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        /// <exception cref="ParseException">Thrown when <paramref name="value"/> is not a valid mailbox.</exception>
        public new static Mail_t_Mailbox Parse(string value)
        {
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            MIME_Reader r = new MIME_Reader(value);
            try {
                string? word = r.QuotedReadToDelimiter(new char[]{',','<'});
                // We processed all data.
                if(word == null){
                    throw new ParseException($"The specified value '{value}' is not a valid mailbox.");
                }
                // name-addr
                else if(r.Peek(true) == '<'){
                    string? displayName = (word != null ? MIME_Encoding_EncodedWord.DecodeS(TextUtils.UnQuoteString(word.Trim())) : null);
                    string  address = r.ReadParenthesized();
                    
                    if (!AddrSpec.TryParse(address, out AddrSpec? addrSpec)) {
                        address = RemoveAddressWhitespace(address);
                        addrSpec = AddrSpec.Parse(address);
                    }

                    return new Mail_t_Mailbox(displayName, addrSpec);
                }
                // addr-spec
                else{
                    return new Mail_t_Mailbox(null,word);
                }                
            }
            catch {
            }

            throw new ParseException($"The specified value '{value}' is not a valid mailbox.");
        }

        #endregion
        
        #region method override ToString

        /// <summary>
        /// Returns the mailbox in its serialized mail-header format.
        /// </summary>
        /// <param name="encoding">
        /// Specifies how the mailbox is encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <returns>The serialized mailbox.</returns>
        public override string ToString(HeaderEncoding encoding)
        {
            bool utf8 = (encoding == HeaderEncoding.Utf8 || m_pAddress.RequiresUtf8);
            string address = m_pAddress.ToString(!utf8);

            if(string.IsNullOrEmpty(m_DisplayName)){
                return address;
            }
            else{
                if(!utf8 && MIME_Encoding_EncodedWord.MustEncode(m_DisplayName)){
                    string displayName = MIME_Encoding_EncodedWord.EncodeS(MIME_EncodedWordEncoding.B,Encoding.UTF8,true,m_DisplayName);
                    return  $"{displayName} <{address}>";
                }
                else if(MIME_Utils.NeedsQuoting(m_DisplayName)){
                    return TextUtils.QuoteString(m_DisplayName) + " " + "<" + address + ">";
                }
                else{
                    return m_DisplayName + " " + "<" + address + ">";
                }
            }
        }

        #endregion


        #region static method RemoveAddressWhitespace

        private static string RemoveAddressWhitespace(string address)
        {
            StringBuilder result = new StringBuilder(address.Length);
            bool quoted = false;
            bool escaped = false;

            foreach(char c in address){
                if(escaped){
                    result.Append(c);
                    escaped = false;
                }
                else if(quoted && c == '\\'){
                    result.Append(c);
                    escaped = true;
                }
                else if(c == '"'){
                    quoted = !quoted;
                    result.Append(c);
                }
                else if(!quoted && (c == ' ' || c == '\t' || c == '\r' || c == '\n')){
                    continue;
                }
                else{
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the mailbox address requires UTF-8
        /// and cannot be serialized using ASCII-only encoding.
        /// </summary>
        /// <remarks>
        /// Returns <see langword="true"/> when the mailbox address contains
        /// a non-ASCII local-part that cannot be represented without UTF-8.
        /// </remarks>
        public override bool RequiresUtf8
        {
            get{ return m_pAddress.RequiresUtf8; }
        }

        /// <summary>
        /// Gets the optional display name.
        /// </summary>
        public string? DisplayName
        {
            get{ return m_DisplayName; }
        }

        /// <summary>
        /// Gets the email address.
        /// </summary>
        public string Address
        {
            get{ return m_pAddress.ToString(); }
        }

        /// <summary>
        /// Gets the local part of the email address.
        /// </summary>
        public string LocalPart
        {
            get{ return m_pAddress.LocalPart; }
        }

        /// <summary>
        /// Gets the domain part of the email address.
        /// </summary>
        /// <remarks>
        /// Internationalized domain names are returned in Unicode form.
        /// </remarks>
        public string Domain
        {
            get{ return m_pAddress.Domain; }
        }

        #endregion
    }
}
