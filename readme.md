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

## Version History

### 10.8.0 (xx.12.2026)
- Cleaned up and removed deprecated code. (SIP, SDP, RTP, Media, SMTP Relay, UDP)

  For SMTP Relay replacement, see lsMailServer project how to implement it: https://github.com/ivx675/lsMailServer/blob/master/src/lsMailServer/Services/SmtpRelayService.cs

### 10.7.0 (06.12.2026)

#### SMTP Client/Server POP3 Client/Server
- Reworked SMTP/POP3 period-terminated stream handling to use span-based
  block scanning instead of line-by-line processing. Improves dot-stuffing
  performance 6x.

  For other improvements and fixes, see the Git change log for additional details.
  https://github.com/ivx675/LumiSoft.Net/activity

### 10.6.0 (23.11.2026)

#### SMTP Client/Server
- Implemented SMTPUTF8 support

#### MIME/Mail_Message
- Implemented DKIM signing and verification in the DkimService class.

Many other improvements and fixes, many of which were required by the new lsMailServer project, 
a fully operational .NET SMTP, POP3, and IMAP server. See the Git change log for additional details.
https://github.com/ivx675/LumiSoft.Net/activity

Feel free to try out the new lsMailServer:
https://github.com/ivx675/lsMailServer

### 10.5.0 (10.11.2026)

#### MIME/Mail_Message
- Complete rewrite featuring a modern async/await architecture and a fully redesigned parser. 
  Significant performance improvements: parsing a 16 MB test message with four attachments 
  decreased from 560 ms in v10.3.0 to 12 ms in v10.5.0, delivering over 40× faster performance.

### 10.4.0 (28.10.2026)

#### IMAP Server
- Complete rewrite with fully modern async/await implementation 
- Added usage example, see Examples link below

### 10.3.0 (08.10.2026)

#### SMTP Server
- Complete rewrite with fully modern async/await implementation 
- Added usage example, see Examples link below

#### POP3 Server
- Complete rewrite with fully modern async/await implementation 
- Added usage example, see Examples link below

#### DNS Client
- Complete rewrite with fully modern async/await implementation 
- Added usage example, see Examples link below


### 10.2.0 (25.09.2026)

#### IMAP Client
- Complete rewrite with fully modern async/await implementation  
- Added Socks5 and http-connect proxy support  
- Added usage example, see Examples link below

#### POP3 Client
- Fix Connect and ConnectAsync ssl connect.
- Remove maxCount from POP3_ClientMessage methods. Replaced by automatic server reported 
  message size + 1MB safety limit. 
- Added usage example, see Examples link below

### 10.1.0 (09.09.2026)

#### SMTP Client
- Complete rewrite with fully modern async/await implementation  
- Added Socks5 and http-connect proxy support  
- Improved STARTTLS handling  
- Updated SASL authentication pipeline  
- Better error handling and session state management  

#### POP3 Client
- Complete rewrite with fully modern async/await implementation  
- Added Socks5 and http-connect proxy support  
- Improved TOP, UIDL, and partial RETR handling  
- Full MIME integration including partial MIME parsing 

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
