using LumiSoft.Net;
using LumiSoft.Net.IO;
using LumiSoft.Net.Log;
using LumiSoft.Net.Mail;
using LumiSoft.Net.POP3.Client;
using LumiSoft.Net.SMTP.Client;
using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace SMTP_Client_Console 
{
    internal class Program 
    {
        static async Task Main(string[] args)
        {
            string host     = "";
            int    port     = 465;
            bool   ssl      = true;
            bool   tls      = false;
            string userName = "";
            string password = "";
            string from     = "from@domain.com";
            string to       = "to@domain.com";

            try{
                Mail_Message message = Mail_Message.Create(
                    new Mail_t_Mailbox(null,from),
                    new []{new Mail_t_Mailbox(null,to)},
                    null,
                    null,
                    "Test email",
                    "This is test message.",
                    null,
                    null
                );                

                /*
                   If the local part of a From or To address contains Unicode characters
                   (e.g., särg@domain.com), the SMTP server must support SMTPUTF8.
                   Unicode domain names can be encoded using IDN (Punycode) and do not
                   require SMTPUTF8 support.
                 
                   When sending a Mail_Message, use its RequiresUtf8 property to determine
                   whether SMTPUTF8 support is required.
                */
                bool requiresUtf8 = message.RequiresUtf8;

                // Serialize message to stream.
                var messageStream = new MemoryStreamEx();
                await message.ToStreamAsync(messageStream);
                messageStream.Position = 0;

                //------ Quick send -----------------------------------------------------------------------------------
                Logger logger = new Logger();
                logger.WriteLog += (s,e) => { 
                    Console.WriteLine(e.LogEntry.EntryType + " " + e.LogEntry.Text);
                };

                await SMTP_Client.QuickSendAsync(
                    null,
                    null,
                    host,
                    25,
                    AddressFamily.Unspecified, // AddressFamily.Unspecified = .NET dual-stack socket (IPv4 + IPv6)
                    TcpClientSecurity.UseTlsIfSupported,
                    null,
                    userName,
                    password,
                    from,
                    new[] {to},
                    message,
                    logger,
                    CancellationToken.None
                );                
                //-----------------------------------------------------------------------------------------------------
                
                 Console.WriteLine();
                 Console.WriteLine();

                //---- Normal sending ---------------------------------------------------------------------------------
                using(var smtpClient = new SMTP_Client()){
                    smtpClient.Logger = new Logger();
                    smtpClient.Logger.WriteLog += (s,e) => { 
                        Console.WriteLine(e.LogEntry.RemoteEndPoint?.ToString() + " " + e.LogEntry.EntryType + " " + e.LogEntry.Text);
                    };
                    
                    await smtpClient.ConnectAsync(
                        null, // Null = auto allocated.
                        host,
                        port,
                        AddressFamily.Unspecified, // AddressFamily.Unspecified = .NET dual-stack socket (IPv4 + IPv6)
                        ssl,
                        null // Ssl options: Remote certificate validation,client certificate, ...
                    );

                    // Response to server greeting and store server supported capbailities.
                    await smtpClient.EhloHeloAsync(Dns.GetHostName());

                    if(!ssl && tls){
                        await smtpClient.StartTlsAsync(
                            null // Ssl options: Remote certificate validation,client certificate, ...
                        );

                        // Per SMTP specification, we need to send EHLO after STARTTLS.
                        await smtpClient.EhloHeloAsync(Dns.GetHostName());
                    }

                    // Supported auth:
                    // AUTH_SASL_Client_Plain
                    // AUTH_SASL_Client_Login
                    // AUTH_SASL_Client_XOAuth
                    // AUTH_SASL_Client_XOAuth2
                    // AUTH_SASL_Client_Ntlm
                    // AUTH_SASL_Client_CramMd5
                    // AUTH_SASL_Client_DigestMd5
                    await smtpClient.AuthAsync(
                        smtpClient.AuthGetStrongestMethod(userName,password) // Selects the strongest auth method server supports
                    );

                    
                    await smtpClient.MailFromAsync(from,messageStream.Length,smtpUtf8:requiresUtf8);

                    await smtpClient.RcptToAsync(to);

                    await smtpClient.SendMessageAsync(messageStream,true);
                }                
                //-----------------------------------------------------------------------------------------------------
            }
            catch(Exception x){ 
                Console.WriteLine("Error:" + x.ToString());
            }

            Console.WriteLine("Press Enter to exit.");
            Console.ReadLine();
        }
    }
}
