using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Xml.Linq;

namespace LumiSoft.Net.MIME 
{
    /// <summary>
    /// Represents a generic email header field whose value is not interpreted.
    /// </summary>
    /// <remarks>
    /// This class is used for header fields that do not have a dedicated parser.
    /// The header value is preserved without applying structured parsing or
    /// automatic RFC 2047 encoded-word encoding.
    ///
    /// The caller is responsible for ensuring that the value is properly
    /// formatted and encoded for the intended message format.
    /// </remarks>
    public class MIME_h_Generic : MIME_h
    {
        private string? m_ParseValue = null;
        private string  m_Name       = "";
        private string  m_Value      = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="MIME_h_Generic"/> class.
        /// </summary>
        /// <param name="name">The header field name.</param>
        /// <param name="value">The header field value.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="name"/> or <paramref name="value"/>
        /// is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="name"/> is empty or if
        /// <paramref name="value"/> contains invalid control characters.
        /// </exception>
        public MIME_h_Generic(string name,string value)
        {
            if(name == null){
                throw new ArgumentNullException(nameof(name));
            }
            if(name == string.Empty){
                throw new ArgumentException("The header field name cannot be empty.", nameof(name));
            }
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }
            if (ContainsInvalidControlChars(value)) {
                throw new ArgumentException("The header field value contains invalid control characters.",nameof(value));
            }

            m_Name  = name;
            m_Value = value;
        }


        #region static method Parse

        /// <summary>
        /// Parses a generic header field from its serialized representation.
        /// </summary>
        /// <param name="value">
        /// The serialized header field, including its name.
        /// </param>
        /// <returns>The parsed header field.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="value"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ParseException">
        /// Thrown if the header field name is missing or the field syntax is invalid.
        /// </exception>
        public static MIME_h_Generic Parse(string value)
        {
            if(value == null){
                throw new ArgumentNullException(nameof(value));
            }

            string[] name_value = value.Split(new char[]{':'},2);
            if (name_value.Length != 2 || string.IsNullOrWhiteSpace(name_value[0])){
                throw new ParseException("The header field must contain a field name followed by a colon.");
            }

            MIME_h_Generic retVal = new MIME_h_Generic(
                name_value[0],
                MIME_Utils.UnfoldHeader(name_value.Length == 2 ? name_value[1].TrimStart() : ""));

            retVal.m_ParseValue = value;

            return retVal;
        }

        #endregion


        #region method ToString

        /// <summary>
        /// Returns the serialized header field, including the terminating CRLF.
        /// </summary>
        /// <param name="encoding">
        /// Ignored because generic header values are not automatically encoded.
        /// </param>
        /// <param name="reEncode">
        /// Specifies whether the header field is regenerated. When
        /// <see langword="false"/> and the field was parsed, its original
        /// representation is returned.
        /// </param>
        /// <returns>The serialized header field.</returns>
        public override string ToString(HeaderEncoding encoding,bool reEncode)
        {
            if(m_ParseValue != null){
                return m_ParseValue;
            }
            else{
                return m_Name + ": " + m_Value + "\r\n";
            }
        }

        #endregion


        #region static method ContainsInvalidControlChars

        /// <summary>
        /// Determines whether the specified header field value contains invalid
        /// control characters.
        /// </summary>
        /// <param name="value">The header field value to examine.</param>
        /// <returns>
        /// <see langword="true"/> if the value contains invalid control characters;
        /// otherwise <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// Horizontal tabs and CRLF sequences followed by a space or horizontal tab
        /// are permitted. All other control characters are considered invalid.
        /// </remarks>
        private static bool ContainsInvalidControlChars(string value)
        {
            for (int i = 0; i < value.Length; i++) {
                char c = value[i];

                if (c == '\r') {
                    if (i + 2 >= value.Length ||
                        value[i + 1] != '\n' ||
                        (value[i + 2] != ' ' && value[i + 2] != '\t')) {
                        return true;
                    }

                    i++; // Skip LF.
                }
                else if (c != '\t' && char.IsControl(c)) {
                    return true;
                }
            }

            return false;
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the header field contains non-ASCII
        /// characters that require UTF-8 serialization.
        /// </summary>
        /// <remarks>
        /// Generic header values are not automatically encoded using
        /// ASCII-compatible encoding mechanisms.
        /// </remarks>
        public override bool RequiresUtf8
        {
            get{
                string value = (m_ParseValue != null ? m_ParseValue : m_Value);
                foreach(var c in value) {
                    if(c > 127) {
                        return true;
                    }
                }

                return false; 
            }
        }

        /// <summary>
        /// Gets a value indicating whether this header field has been modified
        /// since it was parsed.
        /// </summary>
        public override bool IsModified
        {            
            get{ return m_ParseValue == null; }
        }

        /// <summary>
        /// Gets the header field name.
        /// </summary>
        public override string Name
        {
            get { return m_Name; }
        }

        /// <summary>
        /// Gets or sets the header field value.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the assigned value is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the assigned value contains invalid control characters.
        /// </exception>
        public string Value
        {
            get{ return m_Value; }

            set{
                if(value == null){
                    throw new ArgumentNullException(nameof(value));
                }
                if (ContainsInvalidControlChars(value)) {
                    throw new ArgumentException("The header field value contains invalid control characters.",nameof(value));
                }

                m_Value = value;
                // Reset parse value.
                m_ParseValue = null;
            }
        }

        #endregion
    }
}
