

## Version History

### 10.10.0 (xx.01.2027)

- Improved email address and mailbox list parsing to better follow RFC 5322 standards:
  - Properly ignores parenthetical comments while preserving quoted display names and escaped characters.
  - Handles empty or whitespace-only entries in mailbox lists more reliably.
  - Improved quoting checks for display names containing special characters.

### 10.9.0 (27.12.2026)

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
