using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace LumiSoft.Net 
{
    /// <summary>
    /// Represents an RFC 5322 addr-spec value.
    ///
    /// <para>
    /// An addr-spec consists of a local-part, the '@' character and a domain:
    /// </para>
    ///
    /// <code>
    /// local-part@domain
    /// </code>
    ///
    /// <para>
    /// This type represents a modern email address and intentionally excludes
    /// obsolete RFC syntax.
    /// </para>
    ///
    /// <para>
    /// Local-parts are stored unquoted and unescaped.
    /// Domains are stored in normalized Unicode form.
    /// </para>
    /// </summary>
    public sealed class AddrSpec : IEquatable<AddrSpec>
    {
        private static readonly IdnMapping s_idnMapping = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddrSpec"/> class.
        /// </summary>
        /// <param name="localPart">The local-part.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="isDomainLiteral">
        /// Specifies whether the domain represents a domain-literal enclosed in square
        /// brackets, such as <c>[192.168.1.1]</c> or <c>[IPv6:2001:db8::1]</c>.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="localPart"/> or <paramref name="domain"/>
        /// is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown if <paramref name="localPart"/> is empty, if either
        /// <paramref name="localPart"/> or <paramref name="domain"/> contains
        /// invalid characters, or if the domain is invalid.
        /// </exception>
        public AddrSpec(string localPart, string domain, bool isDomainLiteral = false)
        {
            ArgumentNullException.ThrowIfNull(localPart);
            if (localPart.Length == 0) {
                throw new ArgumentException("The local-part cannot be empty.", nameof(localPart));
            }
            ArgumentNullException.ThrowIfNull(domain);

            if(TextUtils.ContainsControlChars(localPart, allowHorizontalTab: true)) {
                throw new ArgumentException("The local-part contains invalid control characters.", nameof(localPart));
            }
            if(TextUtils.ContainsControlChars(domain)) {
                throw new ArgumentException("The domain cannot contain control characters.", nameof(domain));
            }

            if (!isDomainLiteral) {
                domain = NormalizeDomain(domain);
            }

            LocalPart = localPart;
            Domain = domain;
            IsDomainLiteral = isDomainLiteral;
        }
        

        #region static method TryParse

        /// <summary>
        /// Attempts to parse the specified addr-spec.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <param name="addrSpec">
        /// When this method returns, contains the parsed address if parsing succeeded;
        /// otherwise <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if parsing succeeded; otherwise <see langword="false"/>.
        /// </returns>
        public static bool TryParse(ReadOnlySpan<char> value, [NotNullWhen(true)] out AddrSpec? addrSpec)
        {
            addrSpec = null;

            if (value.IsEmpty) {
                return false;
            }

            int position = 0;

            if (!TryReadLocalPart(value, ref position, out string? localPart)) {
                return false;
            }

            if (position >= value.Length || value[position] != '@') {
                return false;
            }

            position++;

            if (!TryReadDomain(value, ref position, out string? domain, out bool isDomainLiteral)) {
                return false;
            }

            if (position != value.Length) {
                return false;
            }

            try {
                addrSpec = new AddrSpec(localPart, domain, isDomainLiteral);

                return true;
            }
            catch {
                return false;
            }
        }

        /// <summary>
        /// Attempts to parse the specified addr-spec.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <param name="addrSpec">
        /// When this method returns, contains the parsed address if parsing succeeded;
        /// otherwise <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if parsing succeeded; otherwise <see langword="false"/>.
        /// </returns>
        public static bool TryParse(string? value, [NotNullWhen(true)] out AddrSpec? addrSpec)
        {
            if (string.IsNullOrEmpty(value)) {
                addrSpec = null;
                return false;
            }

            return TryParse(value.AsSpan(), out addrSpec);
        }

        #endregion

        #region static method Parse

        /// <summary>
        /// Parses the specified addr-spec.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <returns>The parsed address.</returns>
        /// <exception cref="FormatException">
        /// The specified value is not a valid addr-spec.
        /// </exception>
        public static AddrSpec Parse(ReadOnlySpan<char> value)
        {
            if (!TryParse(value, out AddrSpec? addrSpec)) {
                throw new FormatException("Invalid addr-spec.");
            }

            return addrSpec;
        }

        /// <summary>
        /// Parses the specified addr-spec.
        /// </summary>
        /// <param name="value">The value to parse.</param>
        /// <returns>The parsed address.</returns>
        /// <exception cref="FormatException">
        /// The specified value is not a valid addr-spec.
        /// </exception>
        public static AddrSpec Parse(string value)
        {
            return Parse(value.AsSpan());
        }

        #endregion

        #region method GetAsciiDomain

        /// <summary>
        /// Gets the domain in ASCII Compatible Encoding (ACE) form.
        /// </summary>
        /// <returns>The ACE encoded domain.</returns>
        public string GetAsciiDomain()
        {
            return IsDomainLiteral
                ? Domain
                : s_idnMapping.GetAscii(Domain);
        }

        #endregion

        #region method ToString

        /// <summary>
        /// Returns the address in its serialized form.
        /// </summary>
        /// <param name="asciiIfPossible">
        /// Specifies whether ASCII-compatible encoding is preferred.
        /// When <see langword="true"/>, internationalized domain names are
        /// encoded using IDNA if the local-part contains only ASCII characters.
        /// Otherwise, the address is serialized using Unicode.
        /// </param>
        /// <returns>
        /// The formatted address, with the local-part quoted when required.
        /// </returns>
        public string ToString(bool asciiIfPossible)
        {
            string domain;

            if (IsDomainLiteral) {
                domain = "[" + Domain + "]";
            }
            else {
                domain = (!asciiIfPossible || this.RequiresUtf8)
                    ? Domain
                    : GetAsciiDomain();
            }

            return FormatLocalPart(LocalPart) + "@" + domain;
        }

        /// <summary>
        /// Returns the address as a string.
        /// </summary>
        /// <returns>The formatted address.</returns>
        public override string ToString()
        {
            return ToString(false);
        }

        #endregion

        #region method Equals

        /// <inheritdoc />
        public bool Equals(AddrSpec? other)
        {
            if (other is null) {
                return false;
            }

            return string.Equals(LocalPart, other.LocalPart, StringComparison.Ordinal) &&
                   string.Equals(Domain, other.Domain, StringComparison.OrdinalIgnoreCase) &&
                   IsDomainLiteral == other.IsDomainLiteral;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return Equals(obj as AddrSpec);
        }

        #endregion

        #region method GetHashCode

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(
                LocalPart,
                StringComparer.OrdinalIgnoreCase.GetHashCode(Domain),
                IsDomainLiteral
            );
        }

        #endregion


        #region static method TryReadLocalPart

        private static bool TryReadLocalPart(
            ReadOnlySpan<char> value,
            ref int position,
            [NotNullWhen(true)] out string? localPart)
        {
            if (position >= value.Length) {
                localPart = null;
                return false;
            }

            return value[position] == '"'
                ? TryReadQuotedLocalPart(value, ref position, out localPart)
                : TryReadDotAtom(value, ref position, out localPart);
        }

        #endregion

        #region static method TryReadDomain

        private static bool TryReadDomain(
            ReadOnlySpan<char> value,
            ref int position,
            [NotNullWhen(true)] out string? domain,
            out bool isDomainLiteral)
        {
            if (position >= value.Length) {
                domain = null;
                isDomainLiteral = false;
                return false;
            }

            if (value[position] == '[') {
                isDomainLiteral = true;

                return TryReadDomainLiteral(
                    value,
                    ref position,
                    out domain);
            }

            isDomainLiteral = false;

            if (!TryReadDotAtom(value, ref position, out domain)) {
                return false;
            }

            return true;
        }

        #endregion

        #region static method TryReadQuotedLocalPart

        private static bool TryReadQuotedLocalPart(
            ReadOnlySpan<char> value,
            ref int position,
            [NotNullWhen(true)] out string? localPart)
        {
            StringBuilder buffer = new();

            position++;

            while (position < value.Length) {
                char c = value[position++];

                if (c == '"') {
                    localPart = buffer.ToString();
                    return true;
                }

                if (c == '\\') {
                    if (position >= value.Length) {
                        break;
                    }

                    buffer.Append(value[position++]);
                }
                else {
                    buffer.Append(c);
                }
            }

            localPart = null;
            return false;
        }

        #endregion

        #region static method TryReadDotAtom

        private static bool TryReadDotAtom(
            ReadOnlySpan<char> value,
            ref int position,
            [NotNullWhen(true)] out string? dotAtom)
        {
            int start = position;

            bool expectAtom = true;

            while (position < value.Length) {
                char c = value[position];

                if (c == '.') {
                    if (expectAtom) {
                        dotAtom = null;
                        return false;
                    }

                    expectAtom = true;
                    position++;

                    continue;
                }

                if (!IsAtomChar(c)) {
                    break;
                }

                expectAtom = false;
                position++;
            }

            if (position == start || expectAtom) {
                dotAtom = null;
                return false;
            }

            dotAtom = value[start..position].ToString();

            return true;
        }

        #endregion

        #region static method TryReadDomainLiteral

        private static bool TryReadDomainLiteral(
            ReadOnlySpan<char> value,
            ref int position,
            [NotNullWhen(true)] out string? domainLiteral)
        {
            position++;

            int start = position;

            while (position < value.Length) {
                if (value[position] == ']') {
                    domainLiteral = value[start..position].ToString();
                    position++;

                    return true;
                }

                position++;
            }

            domainLiteral = null;
            return false;
        }

        #endregion

        #region static method NormalizeDomain

        private static string NormalizeDomain(string domain)
        {
            string ascii = s_idnMapping.GetAscii(domain);

            if (ascii.Length == 0 || ascii.Length > 255) {
                throw new ArgumentException("Invalid domain.", nameof(domain));
            }

            foreach (string label in ascii.Split('.')) {
                if (label.Length == 0) {
                    throw new ArgumentException("Invalid domain.", nameof(domain));
                }

                if (label.Length > 63) {
                    throw new ArgumentException("Invalid domain.", nameof(domain));
                }

                if (label.StartsWith('-') || label.EndsWith('-')) {
                    throw new ArgumentException("Invalid domain.", nameof(domain));
                }
            }

            return s_idnMapping.GetUnicode(ascii);
        }

        #endregion

        #region static method FormatLocalPart

        private static string FormatLocalPart(string localPart)
        {
            if (!NeedsQuoting(localPart)) {
                return localPart;
            }

            return "\"" +
                   localPart
                        .Replace("\\", "\\\\")
                        .Replace("\"", "\\\"") +
                   "\"";
        }

        #endregion

        #region static method NeedsQuoting

        /// <summary>
        /// Determines whether the specified local-part must be serialized as a quoted-string.
        /// </summary>
        /// <param name="localPart">The local-part to examine.</param>
        /// <returns>
        /// <see langword="true"/> if the local-part cannot be represented as a valid
        /// dot-atom and therefore must be serialized as a quoted-string; otherwise,
        /// <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// This occurs when the local-part contains characters not permitted in
        /// <c>atext</c>, begins or ends with a dot, or contains consecutive dots.
        /// </remarks>
        private static bool NeedsQuoting(string localPart)
        {        
            if (localPart.Length == 0) {
                return true;
            }

            bool previousDot = false;

            foreach (char c in localPart) {
                if (c == '.') {
                    if (previousDot) {
                        return true;
                    }

                    previousDot = true;
                    continue;
                }

                previousDot = false;

                if (!IsAtomChar(c)) {
                    return true;
                }
            }

            return localPart[0] == '.' ||
                   localPart[^1] == '.';
        }

        #endregion

        #region static method IsAtomChar

        private static bool IsAtomChar(char c)
        {
            if (char.IsLetterOrDigit(c)) {
                return true;
            }

            return c switch
            {
                '!' => true,
                '#' => true,
                '$' => true,
                '%' => true,
                '&' => true,
                '\'' => true,
                '*' => true,
                '+' => true,
                '-' => true,
                '/' => true,
                '=' => true,
                '?' => true,
                '^' => true,
                '_' => true,
                '`' => true,
                '{' => true,
                '|' => true,
                '}' => true,
                '~' => true,
                _ => c > 127
            };
        }

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets the local-part.
        /// </summary>
        public string LocalPart { get; }

        /// <summary>
        /// Gets the domain.
        /// </summary>
        public string Domain { get; }

        /// <summary>
        /// Gets a value indicating whether the domain is a domain-literal.
        /// </summary>
        public bool IsDomainLiteral { get; }

        /// <summary>
        /// Gets a value indicating whether the local-part contains non-ASCII characters.
        /// </summary>
        public bool RequiresUtf8
        {
            get {
                foreach (char c in LocalPart) {
                    if (c > 0x7F) {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the local-part can be represented as a dot-atom.
        /// </summary>
        /// <remarks>
        /// A dot-atom local-part may be emitted without quotes. Local-parts that require
        /// quoted-string representation, such as those containing characters not permitted
        /// in <c>atext</c>, leading or trailing dots, or consecutive dots, return
        /// <see langword="false"/>.
        /// </remarks>
        public bool IsDotAtomLocalPart => !NeedsQuoting(LocalPart);

        #endregion
    }
}