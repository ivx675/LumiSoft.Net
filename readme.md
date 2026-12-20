# LumiSoft.Net

A cross‑platform .NET networking library providing **client and server components** for multiple Internet protocols: **SMTP, POP3, IMAP, FTP**, plus **DNS, MIME, WebDav, STUN.

---

## Features

### Mail Protocols
- **SMTP Client** (STARTTLS, AUTH PLAIN/LOGIN/CRAM-MD5/DIGEST-MD5/NTLM/XOAUTH/XOAUTH2, SMTPUTF8, SIZE, DSN, CHUNKING, ENHANCEDSTATUSCODES, Socks5, http-connect)
 
- **POP3 Client** (STLS, SASL PLAIN/LOGIN/CRAM-MD5/DIGEST-MD5/NTLM/XOAUTH/XOAUTH2, APOP, TOP, USER, UIDL, RESP-CODES, UTF8,Socks5, http-connect)

- **IMAP Client** (STARTTLS, SASL PLAIN/LOGIN/CRAM-MD5/DIGEST-MD5/NTLM/XOAUTH/XOAUTH2, IDLE, LITERAL+, UIDPLUS, ENABLE, UTF8=ACCEPT, Gmail extensions, Socks5, http-connect)

- **SMTP Server** (STARTTLS, AUTH OAUTHBEARER/PLAIN/LOGIN/CRAM-MD5/DIGEST-MD5, SMTPUTF8, SIZE, DSN, CHUNKING, 8BITMIME, ENHANCEDSTATUSCODES)

- **POP3 Server** (STLS, SASL OAUTHBEARER/PLAIN/LOGIN/CRAM-MD5/DIGEST-MD5, TOP, USER, UIDL)

- **IMAP Server** (IMAP4rev2, STARTTLS, AUTH OAUTHBEARER/PLAIN/LOGIN/CRAM-MD5/DIGEST-MD5, NAMESPACE, QUOTA, ACL, IDLE, ENABLE, UTF8=ACCEPT, SASL-IR, UIDPLUS)
 
- **MIME** message creation and parsing. DKIM signing and verification support.

### Networking Components
- **DNS Client** (A,AAAA,CNAME,HINFO,MX,NAPTR,NS,PTR,SOA,SRV,TXT)

- **FTP Client & Server**
- **WebDav Client**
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
