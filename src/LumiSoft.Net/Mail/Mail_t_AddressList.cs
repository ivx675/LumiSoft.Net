using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using LumiSoft.Net.MIME;

namespace LumiSoft.Net.Mail
{
    /// <summary>
    /// Represents an RFC 5322 address list.
    /// </summary>
    /// <remarks>
    /// Defined by RFC 5322, section 3.4. An address list contains mailboxes
    /// and groups separated by commas.
    ///
    /// <code>
    /// address-list = address *(&quot;,&quot; address)
    /// address      = mailbox / group
    /// </code>
    /// </remarks>
    public class Mail_t_AddressList : IEnumerable<Mail_t_Address>
    {
        private bool                 m_IsModified = false;
        private List<Mail_t_Address> m_pList;

        /// <summary>
        /// Initializes an empty address list.
        /// </summary>
        public Mail_t_AddressList()
        {
            m_pList = new List<Mail_t_Address>();
        }


        #region static method Parse

        /// <summary>
        /// Parses an address list from the specified string.
        /// </summary>
        /// <param name="value">The serialized address list.</param>
        /// <returns>The parsed address list.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        /// <exception cref="ParseException">Thrown when <paramref name="value"/> is not a valid address list.</exception>
        public static Mail_t_AddressList Parse(string value)
        {
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            /* RFC 5322 3.4.
                address         =   mailbox / group
                mailbox         =   name-addr / addr-spec
                name-addr       =   [display-name] angle-addr
                angle-addr      =   [CFWS] "<" addr-spec ">" [CFWS] / obs-angle-addr
                group           =   display-name ":" [group-list] ";" [CFWS]
                display-name    =   phrase
                mailbox-list    =   (mailbox *("," mailbox)) / obs-mbox-list
                address-list    =   (address *("," address)) / obs-addr-list
                group-list      =   mailbox-list / CFWS / obs-group-list
            */

            Mail_t_AddressList retVal = new Mail_t_AddressList();

            string uncommentedValue = MIME_Utils.StripCommentsOutsideQuotes(value);
            foreach (string address in SplitTopLevelAddresses(uncommentedValue)) {
                string trimmed = address.Trim();
                if (trimmed.Length == 0) {
                    continue;
                }

                retVal.Add(Mail_t_Address.Parse(trimmed));
            }

            return retVal;
        }

        #endregion


        #region method Insert

        /// <summary>
        /// Inserts an address into the collection at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index at which to insert the address.</param>
        /// <param name="value">The address to insert.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside the valid insertion range.</exception>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        public void Insert(int index,Mail_t_Address value)
        {
            if(index < 0 || index > m_pList.Count){
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            m_pList.Insert(index,value);
            m_IsModified = true;
        }

        #endregion

        #region method Add

        /// <summary>
        /// Adds an address to the end of the collection.
        /// </summary>
        /// <param name="value">The address to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        public void Add(Mail_t_Address value)
        {
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            m_pList.Add(value);
            m_IsModified = true;
        }

        #endregion

        #region method Remove

        /// <summary>
        /// Removes the specified address from the collection.
        /// </summary>
        /// <param name="value">The address to remove.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        public void Remove(Mail_t_Address value)
        {
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            m_pList.Remove(value);            
            m_IsModified = true;
        }

        #endregion

        #region method Clear

        /// <summary>
        /// Removes all items from the collection.
        /// </summary>
        public void Clear()
        {
            m_pList.Clear();
            m_IsModified = true;
        }

        #endregion

        #region method ToArray

        /// <summary>
        /// Copies the addresses to a new array.
        /// </summary>
        /// <returns>An array containing the addresses in the list.</returns>
        public Mail_t_Address[] ToArray()
        {
            return m_pList.ToArray();
        }

        #endregion

        #region override method ToString

        /// <summary>
        /// Returns the address list in serialized mail-header format.
        /// </summary>
        /// <returns>The serialized address list.</returns>
        public override string ToString()
        {
            StringBuilder retVal = new StringBuilder();
            for(int i=0;i<m_pList.Count;i++){
                if(i == (m_pList.Count - 1)){
                    retVal.Append(m_pList[i].ToString());
                }
                else{
                    retVal.Append(m_pList[i].ToString() + ",");
                }
            }

            return retVal.ToString();
        }

        #endregion


        #region method AcceptChanges

        /// <summary>
        /// Marks the address list as unchanged.
        /// </summary>
        internal void AcceptChanges()
        {
            m_IsModified = false;
        }

        #endregion


        #region static method SplitTopLevelAddresses

        /// <summary>
        /// Splits a comment-stripped RFC 5322 address-list string into top-level item strings,
        /// preserving group spans (<c>name: members;</c>), skipping empty/whitespace-only slices,
        /// and ignoring delimiters inside quotes, angle brackets, or domain literals.
        /// </summary>
        /// <param name="input">The header value after comment stripping.</param>
        /// <returns>A list of raw top-level address or group strings.</returns>
        internal static List<string> SplitTopLevelAddresses(string input)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(input)) {
                return result;
            }

            int start = 0;
            bool inQuotes = false;
            int bracketDepth = 0;
            int angleDepth = 0;
            bool inGroup = false;
            bool seenAtBeforeColon = false;

            for (int i = 0; i < input.Length; i++) {
                char c = input[i];

                // Skip escaped characters inside quoted strings (e.g., \", \\).
                if (c == '\\' && inQuotes) {
                    if (i + 1 < input.Length) {
                        i++;
                    }

                    continue;
                }

                if (c == '"') {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (inQuotes) {
                    continue;
                }

                if (c == '[') {
                    bracketDepth++;
                    continue;
                }

                if (c == ']' && bracketDepth > 0) {
                    bracketDepth--;
                    continue;
                }

                if (c == '<') {
                    angleDepth++;
                    continue;
                }

                if (c == '>' && angleDepth > 0) {
                    angleDepth--;
                    continue;
                }

                if (bracketDepth == 0 && angleDepth == 0) {
                    if (c == '@' && !inGroup) {
                        seenAtBeforeColon = true;
                    }
                    else if (c == ':' && !inGroup && !seenAtBeforeColon) {
                        inGroup = true;
                    }
                    else if (c == ';' && inGroup) {
                        string groupSlice = input.Substring(start, i - start + 1);
                        if (!string.IsNullOrWhiteSpace(groupSlice)) {
                            result.Add(groupSlice);
                        }

                        inGroup = false;
                        seenAtBeforeColon = false;

                        // Consume an immediately following ',' (after optional whitespace) so ";, next"
                        // does not leave an empty item behind.
                        int next = i + 1;
                        while (next < input.Length && char.IsWhiteSpace(input[next])) {
                            next++;
                        }

                        if (next < input.Length && input[next] == ',') {
                            i = next;
                        }

                        start = i + 1;
                    }
                    else if (c == ',' && !inGroup) {
                        string slice = input.Substring(start, i - start);
                        if (!string.IsNullOrWhiteSpace(slice)) {
                            result.Add(slice);
                        }

                        start = i + 1;
                        seenAtBeforeColon = false;
                    }
                }
            }

            if (start < input.Length) {
                string tail = input.Substring(start);
                if (!string.IsNullOrWhiteSpace(tail)) {
                    result.Add(tail);
                }
            }

            return result;
        }


        #endregion


        #region interface IEnumerator

        /// <summary>
        /// Returns an enumerator that iterates through the addresses.
		/// </summary>
        /// <returns>An enumerator for the addresses.</returns>
        IEnumerator IEnumerable.GetEnumerator()
		{
			return m_pList.GetEnumerator();
		}

        /// <summary>
        /// Returns a generic enumerator that iterates through the addresses.
        /// </summary>
        /// <returns>An enumerator for the addresses.</returns>
        public IEnumerator<Mail_t_Address> GetEnumerator()
        {
            return m_pList.GetEnumerator();
        }

        #endregion

        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the list has been modified
        /// since it was parsed.
        /// </summary>
        public bool IsModified
        {            
            get{ return m_IsModified; }
        }

        /// <summary>
        /// Gets the number of addresses in the list.
        /// </summary>
        public int Count
        {
            get{ return m_pList.Count; }
        }

        /// <summary>
        /// Gets the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element to get.</param>
        /// <returns>The element at the specified index.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside the valid range.</exception>
        public Mail_t_Address this[int index]
        {
            get{ 
                if(index < 0 || index >= m_pList.Count){
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                return m_pList[index]; 
            }
        }

        /// <summary>
        /// Gets all mailboxes in the address list, including mailboxes contained
        /// in group addresses.
        /// </summary>
        public Mail_t_Mailbox[] Mailboxes
        {
            get{
                List<Mail_t_Mailbox> retVal = new List<Mail_t_Mailbox>();
                foreach(Mail_t_Address address in this){
                    if(address is Mail_t_Mailbox){
                        retVal.Add((Mail_t_Mailbox)address);
                    }
                    else{
                        retVal.AddRange(((Mail_t_Group)address).Members);
                    }
                }

                return retVal.ToArray(); 
            }
        }

        #endregion
    }
}
