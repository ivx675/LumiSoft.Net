using LumiSoft.Net.SMTP.Server;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text;
using static LumiSoft.Net.MIME.MIME_MediaTypes;

namespace SPF_Console
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            /*
                Validates an incoming SMTP sender against the sender domain's SPF
                policy. If the domain does not publish an SPF record, validation
                falls back to MX and domain IP authorization checks.

                SPF SoftFail (~all) is treated as a hard failure by this validator.
            */

            // IP address of the SMTP client being validated.
            IPAddress remoteIp = IPAddress.Parse("8.8.8.8");

            /*
                EHLO/HELO hostname.

                RFC 7208 defines two SPF identities:
                  - MAIL FROM (preferred)
                  - EHLO/HELO (used when null reverse-path MAIL FROM:<>)

                For normal messages this value is ignored because SPF is
                evaluated against the sender domain from the MAIL FROM address.
            */
            string? ehloName = null;

            // SMTP MAIL FROM address to validate.
            string from = "user@yourdomainx.com";

            Console.WriteLine(
                "Validating sender {0} from IP {1}...",
                from,
                remoteIp);

            var result = await SMTP_SenderValidator.ValidateAsync(
                remoteIp,
                ehloName,
                from);

            if (result.IsValid) {
                Console.WriteLine("Sender validation passed.");
            }
            else {
                Console.WriteLine(result.Response.LastReplyLine.Text);
            }

            Console.ReadKey();
        }
    }
}