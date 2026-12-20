# LumiSoft.Net

A cross-platform .NET networking library providing **client and server components** for multiple Internet protocols, including **SMTP, POP3, IMAP, and FTP**, along with **DNS, MIME, WebDAV, and STUN** support.

---

## Features

### Mail Protocols

- **SMTP Client**
  - STARTTLS
  - Authentication: PLAIN, LOGIN, CRAM-MD5, DIGEST-MD5, NTLM, XOAUTH, XOAUTH2
  - SMTPUTF8, SIZE, DSN, CHUNKING, ENHANCEDSTATUSCODES
  - Automatic IDNA encoding and decoding of internationalized email domains and EHLO/HELO hostnames
  - SOCKS5 and HTTP CONNECT proxy support

- **POP3 Client**
  - STLS
  - Authentication: PLAIN, LOGIN, CRAM-MD5, DIGEST-MD5, NTLM, XOAUTH, XOAUTH2
  - APOP, TOP, USER, UIDL, RESP-CODES, UTF8
  - SOCKS5 and HTTP CONNECT proxy support

- **IMAP Client**
  - IMAP4rev2,
  - STARTTLS
  - Authentication: PLAIN, LOGIN, CRAM-MD5, DIGEST-MD5, NTLM, XOAUTH, XOAUTH2
  - IDLE, LITERAL+, UIDPLUS, ENABLE, UTF8=ACCEPT
  - Gmail extensions
  - SOCKS5 and HTTP CONNECT proxy support

- **SMTP Server**
  - STARTTLS
  - Authentication: OAUTHBEARER, PLAIN, LOGIN, CRAM-MD5, DIGEST-MD5
  - SMTPUTF8, SIZE, DSN, CHUNKING, 8BITMIME, ENHANCEDSTATUSCODES
  - Automatic IDNA encoding and decoding of internationalized email domains and EHLO/HELO hostnames

- **POP3 Server**
  - STLS
  - Authentication: OAUTHBEARER, PLAIN, LOGIN, CRAM-MD5, DIGEST-MD5
  - TOP, USER, UIDL

- **IMAP Server**
  - IMAP4rev2,
  - STARTTLS
  - Authentication: OAUTHBEARER, PLAIN, LOGIN, CRAM-MD5, DIGEST-MD5
  - NAMESPACE, QUOTA, ACL, IDLE, ENABLE, UTF8=ACCEPT, SASL-IR, UIDPLUS

- **MIME**
  - Message creation, parsing, and serialization
  - Internationalized email address support, including Unicode local-parts and automatic IDNA domain conversion
  - Automatic ASCII-compatible or UTF-8 header serialization
  - DKIM signing and verification

### Networking Components

- **DNS Client**
  - A, AAAA, CNAME, HINFO, MX, NAPTR, NS, PTR, SOA, SRV, TXT

- **FTP Client & Server**
- **WebDAV Client**
- **STUN Client**

---

## Version

### 10.9.0 (xx.12.2026)

**MIME Internationalization Improvements**

- Introduced `HeaderEncoding` with `Utf8` and `AsciiIfPossible` modes for automatic header encoding selection.
- Added the shared `AddrSpec` type for SMTP and MIME address handling, including IDNA normalization and Unicode local-part support.
- Updated MIME mailbox, address-list, group, and Received header serialization.
- Improved MIME header parsing and preservation of original serialized values.
- Added RequiresUtf8 support to identify addresses and headers that cannot be represented using ASCII-compatible encoding, 
  such as email addresses with Unicode local-parts (jüri@example.com). 
  Unicode domain names alone do not require UTF-8 because they can be encoded using IDNA (Punycode).



### 10.8.0 (17.12.2026)

#### SMTP Client/Server
- Added automatic IDNA encoding and decoding of internationalized domain names in MAIL FROM and RCPT TO addresses.

#### Other
- Cleaned up and removed deprecated code. (SIP, SDP, RTP, Media, SMTP Relay, UDP)

  For SMTP Relay replacement, see lsMailServer project how to implement it: https://github.com/ivx675/lsMailServer/blob/master/src/lsMailServer/Services/SmtpRelayService.cs


#### For complete version history, see [changelog](https://github.com/ivx675/LumiSoft.Net/blob/master/changelog.md)

---

## Examples

[https://github.com/ivx675/LumiSoft.Net/tree/master/Examples](https://github.com/ivx675/LumiSoft.Net/tree/master/Examples)

A fully operational .NET SMTP, POP3, and IMAP server based on LumiSoft.Net, see
[https://github.com/ivx675/lsMailServer](https://github.com/ivx675/lsMailServer)


## Repository

[https://github.com/ivx675/LumiSoft.Net](https://github.com/ivx675/LumiSoft.Net)


## Installation

Example:

```bash
dotnet add package LumiSoft.Net.dll
