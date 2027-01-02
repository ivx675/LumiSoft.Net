using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.MIME
{
    /// <summary>
    /// Represents a MIME header field parameter.
    /// </summary>
    public class MIME_h_Parameter
    {
        private bool    m_IsModified = false;
        private string  m_Name       = "";
        private string? m_Value      = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="MIME_h_Parameter"/> class.
        /// </summary>
        /// <param name="name">The parameter name.</param>
        /// <param name="value">
        /// The parameter value, or <see langword="null"/> if not specified.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="name"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="name"/> is empty or if
        /// <paramref name="value"/> contains invalid control characters.
        /// </exception>
        public MIME_h_Parameter(string name,string? value)
        {
            if(name == null){
                throw new ArgumentNullException(nameof(name));
            }
            if(string.IsNullOrEmpty(name)) {
                throw new ArgumentException("Parameter name cannot be empty.",nameof(name));
            }
            if (TextUtils.ContainsControlChars(value, allowHorizontalTab: true)) {
                throw new ArgumentException("The parameter value contains invalid control characters.",nameof(value));
            }

            m_Name  = name;
            m_Value = value;
        }


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether this parameter has been modified
        /// since it was loaded.
        /// </summary>
        public bool IsModified
        {
            get{ return m_IsModified; }
        }

        /// <summary>
        /// Gets the parameter name.
        /// </summary>
        public string Name
        {
            get{ return m_Name; }
        }

        /// <summary>
        /// Gets or sets the parameter value, or <see langword="null"/> if the
        /// value is not specified.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Thrown if the assigned value contains invalid control characters.
        /// </exception>
        public string? Value
        {
            get{ return m_Value; }

            set{ 
                if (TextUtils.ContainsControlChars(value, allowHorizontalTab: true)) {
                    throw new ArgumentException("The parameter value contains invalid control characters.",nameof(value));
                }

                m_Value      = value;
                m_IsModified = true;
            }
        }

        #endregion

    }
}
