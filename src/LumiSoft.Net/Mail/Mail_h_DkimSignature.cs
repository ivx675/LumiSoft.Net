using LumiSoft.Net.MIME;
using System;
using System.Collections.Generic;

namespace LumiSoft.Net.Mail
{
    /// <summary>
    /// Represents a DKIM-Signature header field as defined by RFC 6376.
    /// </summary>
    public class Mail_h_DkimSignature : MIME_h
    {
        private readonly string m_Value;
        private readonly Dictionary<string, string> m_Tags;

        private Mail_h_DkimSignature(string value,Dictionary<string, string> tags)
        {
            m_Value = value;
            m_Tags = tags;
        }


        #region static mehod Parse

        /// <summary>
        /// Parses the specified DKIM-Signature header value.
        /// </summary>
        /// <param name="value">The DKIM-Signature header value.</param>
        /// <returns>The parsed DKIM-Signature header.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="value"/> is <c>null</c>.
        /// </exception>
        /// <exception cref="FormatException">
        /// Thrown when the header contains malformed or duplicate tags.
        /// </exception>
        public static Mail_h_DkimSignature Parse(string value)
        {
            ArgumentNullException.ThrowIfNull(value);

            // Unfold header lines.
            string unfolded = System.Text.RegularExpressions.Regex.Replace(
                value,
                @"\r\n[ \t]+",
                " ");

            var tags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string part in unfolded.Split(';')) {
                string item = part.Trim();

                if (item.Length == 0) {
                    continue;
                }

                int separator = item.IndexOf('=');

                if (separator <= 0) {
                    throw new FormatException("Invalid DKIM-Signature tag.");
                }

                string name = item[..separator].Trim();
                string tagValue = item[(separator + 1)..].Trim();

                // Remove permitted folding whitespace from selected tag values.
                if (name.Equals("b", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("bh", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("h", StringComparison.OrdinalIgnoreCase)) {

                    tagValue = string.Concat(tagValue.Where(c => c != ' ' && c != '\t'));
                }

                if (!tags.TryAdd(name, tagValue)) {
                    throw new FormatException($"Duplicate DKIM-Signature tag '{name}'.");
                }
            }

            return new Mail_h_DkimSignature(value, tags);
        }

        #endregion

        #region method ToString

        /// <summary>
        /// Returns the original DKIM-Signature header representation.
        /// </summary>
        public override string ToString(HeaderEncoding encoding,bool reEncode)
        {
            return "DKIM-Signature: " + m_Value + "\r\n";
        }

        #endregion
        

        #region method GetTag

        private string? GetTag(string name)
        {
            return m_Tags.TryGetValue(name, out string? value)
                ? value
                : null;
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether this header field has been modified
        /// since it was parsed.
        /// </summary>
        public override bool IsModified
        {
            get{ return false; }
        }

        /// <summary>
        /// Gets the header field name.
        /// </summary>
        public override string Name => "DKIM-Signature";

        /// <summary>
        /// Gets the signature version specified by the v= tag.
        /// </summary>
        public string? Version => GetTag("v");

        /// <summary>
        /// Gets the signing algorithm specified by the a= tag.
        /// </summary>
        public string? Algorithm => GetTag("a");

        /// <summary>
        /// Gets the signature data specified by the b= tag.
        /// </summary>
        public string? Signature => GetTag("b");

        /// <summary>
        /// Gets the body hash specified by the bh= tag.
        /// </summary>
        public string? BodyHash => GetTag("bh");

        /// <summary>
        /// Gets the header and body canonicalization algorithms
        /// specified by the c= tag.
        /// </summary>
        public string? Canonicalization => GetTag("c");

        /// <summary>
        /// Gets the signing domain specified by the d= tag.
        /// </summary>
        public string? Domain => GetTag("d");

        /// <summary>
        /// Gets the ordered list of header field names included in the DKIM signature.
        /// </summary>
        /// <remarks>
        /// Header field names may appear multiple times, and their order is significant
        /// for DKIM signature verification.
        /// Returns an empty array if the h= tag is not present.
        /// </remarks>
        public string[] SignedHeaders => GetTag("h")?.Split(':') ?? Array.Empty<string>();

        /// <summary>
        /// Gets the signing identity specified by the i= tag.
        /// </summary>
        public string? Identity => GetTag("i");

        /// <summary>
        /// Gets the signed body length specified by the l= tag.
        /// </summary>
        public string? BodyLength => GetTag("l");

        /// <summary>
        /// Gets the public key query method specified by the q= tag.
        /// </summary>
        public string? QueryMethod => GetTag("q");

        /// <summary>
        /// Gets the selector specified by the s= tag.
        /// </summary>
        public string? Selector => GetTag("s");

        /// <summary>
        /// Gets the signature creation timestamp specified by the t= tag.
        /// </summary>
        public string? Timestamp => GetTag("t");

        /// <summary>
        /// Gets the signature expiration timestamp specified by the x= tag.
        /// </summary>
        public string? Expiration => GetTag("x");

        /// <summary>
        /// Gets the copied header fields specified by the z= tag.
        /// </summary>
        public string? CopiedHeaders => GetTag("z");

        #endregion
    }
}