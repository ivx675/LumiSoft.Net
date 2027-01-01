using LumiSoft.Net.MIME;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LumiSoft.Net.Mail
{
    /// <summary>
    /// Represents a group address.
    /// </summary>
    /// <remarks>
    /// Defined by RFC 5322, section 3.4. A group consists of a display name,
    /// a colon, zero or more mailbox members, and a terminating semicolon.
    /// </remarks>
    public class Mail_t_Group : Mail_t_Address
    {
        private string?          m_DisplayName = null;
        private Mail_t_Mailbox[] m_pMembers;

        /// <summary>
        /// Initializes a new instance of the <see cref="Mail_t_Group"/> class.
        /// </summary>
        /// <param name="displayName">
        /// The optional group display name.
        /// </param>
        /// <param name="members">The mailbox members of the group.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="members"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="displayName"/> contains invalid control characters.
        /// </exception>
        public Mail_t_Group(string? displayName,Mail_t_Mailbox[] members)
        {
            if(TextUtils.ContainsControlChars(displayName, allowHorizontalTab: true)) {
                throw new ArgumentException("The display name contains invalid control characters.", nameof(displayName));
            }
            if(members == null) {
                throw new ArgumentNullException(nameof(members));
            }

            m_DisplayName = displayName;
            m_pMembers    = members;
        }


        #region static method Parse

        /// <summary>
        /// Parses an RFC 5322 group address string using a lightweight scan for the group colon.
        /// </summary>
        /// <param name="value">The group address string to parse.</param>
        /// <returns>A parsed <see cref="Mail_t_Group"/> instance.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="value"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="FormatException">
        /// Thrown when <paramref name="value"/> is not a valid group address.
        /// </exception>
        public new static Mail_t_Group Parse(string value)
        {
            if (value == null) {
                throw new ArgumentNullException(nameof(value));
            }
            
            /* RFC 5322 §3.4: group = display-name ":" [group-list] ";" (requires a display-name before ":" and a closing ";"). */

            string trimmed = value.Trim();
            int colonIndex = FindGroupColon(trimmed);
            if (colonIndex <= 0) {
                throw new FormatException("Invalid group address: missing group delimiter ':'.");
            }

            string displayName = trimmed.Substring(0, colonIndex).Trim();
            string body = trimmed.Substring(colonIndex + 1).Trim();

            if (body.EndsWith(";", StringComparison.Ordinal)) {
                body = body.Substring(0, body.Length - 1).Trim();
            }

            var members = new List<Mail_t_Mailbox>();
            if (body.Length > 0) {
                foreach (string rawMember in Mail_t_AddressList.SplitTopLevelAddresses(body)) {
                    string member = rawMember.Trim();
                    if (member.Length > 0) {
                        members.Add(Mail_t_Mailbox.Parse(member));
                    }
                }
            }

            return new Mail_t_Group(displayName, members.ToArray());
        }

        #endregion

        #region method override ToString
                
        /// <summary>
        /// Returns the group address in its serialized mail-header format.
        /// </summary>
        /// <param name="encoding">
        /// Specifies how the group address is encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <returns>The serialized group address.</returns>
        public override string ToString(HeaderEncoding encoding)
        {
            bool utf8 = (encoding == HeaderEncoding.Utf8 || this.RequiresUtf8);
            StringBuilder retVal = new StringBuilder();
            if(string.IsNullOrEmpty(m_DisplayName)){
                retVal.Append(":");
            }
            else{
                if(!utf8 && MIME_Encoding_EncodedWord.MustEncode(m_DisplayName)){
                    retVal.Append(MIME_Encoding_EncodedWord.EncodeS(MIME_EncodedWordEncoding.B,Encoding.UTF8,true,m_DisplayName) + ":");
                }
                else if(MIME_Utils.NeedsQuoting(m_DisplayName)){
                    retVal.Append(TextUtils.QuoteString(m_DisplayName) + ":");
                }
                else{
                    retVal.Append(m_DisplayName + ":");
                }
            }
            for(int i=0;i<m_pMembers.Length;i++){
                retVal.Append(m_pMembers[i].ToString(encoding));
                if(i < (m_pMembers.Length - 1)){
                    retVal.Append(",");
                }
            }
            retVal.Append(";");            

            return retVal.ToString();
        }

        #endregion


        #region static method FindGroupColon

        /// <summary>
        /// Finds the index of the top-level group delimiter colon (<c>:</c>) outside
        /// quoted strings, square brackets, and angle brackets.
        /// </summary>
        /// <param name="value">The trimmed group address string to scan.</param>
        /// <returns>
        /// The zero-based index of the group delimiter colon, or <c>-1</c> if none is found.
        /// </returns>
        private static int FindGroupColon(string value)
        {
            // Track lexical depth so colons inside display names, literals, or angle addresses are ignored.
            bool inQuotes = false;
            int bracketDepth = 0;
            int angleDepth = 0;

            for (int i = 0; i < value.Length; i++) {
                char c = value[i];

                // Skip escaped characters inside quoted-strings (e.g., \" or \\).
                if (c == '\\' && inQuotes && i + 1 < value.Length) {
                    i++;
                    continue;
                }

                if (c == '"') {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (inQuotes) {
                    continue;
                }

                switch (c)
                {
                    case '[':
                        bracketDepth++;
                        break;
                    case ']':
                        if (bracketDepth > 0) bracketDepth--;
                        break;
                    case '<':
                        angleDepth++;
                        break;
                    case '>':
                        if (angleDepth > 0) angleDepth--;
                        break;
                    case ':':
                        if (bracketDepth == 0 && angleDepth == 0) {
                            return i;
                        }
                        break;
                }
            }

            return -1;
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether any mailbox in the group requires UTF-8
        /// and cannot be serialized using ASCII-compatible encoding.
        /// </summary>
        /// <remarks>
        /// Returns <see langword="true"/> when at least one member contains
        /// a non-ASCII local-part.
        /// </remarks>
        public override bool RequiresUtf8
        {
            get{ 
                foreach(var address in m_pMembers) {
                    if(address.RequiresUtf8) {
                        return true;
                    }
                }

                return false; 
            }
        }

        /// <summary>
        /// Gets the optional group display name.
        /// </summary>
        public string? DisplayName
        {
            get{ return m_DisplayName; }
        }

        /// <summary>
        /// Gets the mailbox members of the group.
        /// </summary>
        public Mail_t_Mailbox[] Members
        {
            get{ return m_pMembers; }
        }

        #endregion
    }
}
