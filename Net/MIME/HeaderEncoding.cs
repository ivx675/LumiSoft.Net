using System;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.MIME 
{
    /// <summary>
    /// Specifies how email header fields are encoded during serialization.
    /// </summary>
    public enum HeaderEncoding
    {
        /// <summary>
        /// Serializes header fields using UTF-8.
        /// </summary>
        Utf8,

        /// <summary>
        /// Uses ASCII-compatible encoding where possible and falls back
        /// to UTF-8 when ASCII serialization is not possible.
        /// </summary>
        AsciiIfPossible
    }
}
