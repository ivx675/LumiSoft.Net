using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LumiSoft.Net.SMTP
{
    /// <summary>
    /// Represents the value of an SMTP MAIL FROM command, including the
    /// reverse-path address and any associated ESMTP parameters.
    /// </summary>
    public class SMTP_t_MailFrom
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SMTP_t_MailFrom"/> class,
        /// representing the parsed MAIL FROM envelope and its optional parameters.
        /// </summary>
        /// <param name="address">
        /// The reverse-path address supplied in the MAIL FROM command. Specify
        /// <see langword="null"/> for the null reverse-path (<c>&lt;&gt;</c>).
        /// </param>
        /// <param name="size">
        /// The SIZE parameter value, indicating the message size declared by the
        /// client. A value of <c>null</c> indicates that the parameter was not supplied.
        /// </param>
        /// <param name="body">
        /// The BODY parameter value (7BIT, 8BITMIME, or BINARYMIME). Modern servers
        /// typically validate this parameter but do not enforce it, except for
        /// BINARYMIME, which requires CHUNKING/BDAT support.
        /// </param>
        /// <param name="ret">
        /// The DSN RET parameter (FULL or HDRS), specifying the amount of message
        /// content to return in delivery status notifications.
        /// </param>
        /// <param name="envid">
        /// The DSN ENVID parameter, providing a client-supplied envelope identifier.
        /// May be <c>null</c> if not present.
        /// </param>
        /// <param name="smtpUtf8">
        /// Indicates whether the SMTPUTF8 parameter was supplied with the MAIL FROM
        /// command, as defined by RFC 6531.
        /// </param>
        public SMTP_t_MailFrom(AddrSpec? address,long? size,string? body,SMTP_t_DSN_Ret ret,string? envid,bool smtpUtf8)
        {
            Address  = address;
            Size     = size;
            Body     = body;
            RET      = ret;
            ENVID    = envid;
            SmtpUtf8 = smtpUtf8;
        }


        #region Properties implementation        

        /// <summary>
        /// Gets the reverse-path address supplied in the MAIL FROM command.
        /// </summary>
        /// <value>
        /// An <see cref="AddrSpec"/> representing the address contained in the
        /// MAIL FROM command, or <see langword="null"/> if the null reverse-path
        /// (<c>&lt;&gt;</c>) was specified.
        /// </value>
        public AddrSpec? Address
        {
            get;
        }

        /// <summary>
        /// Gets the SIZE parameter value supplied in the MAIL FROM command.
        /// </summary>
        /// <value>
        /// The message size declared by the client. A value of <c>null</c>
        /// indicates that the SIZE parameter was not provided.
        /// </value>
        public long? Size
        {
            get;
        }

        /// <summary>
        /// Gets the BODY parameter value supplied in the MAIL FROM command.
        /// </summary>
        /// <value>
        /// The BODY parameter as provided by the client (7BIT, 8BITMIME, or
        /// BINARYMIME). Modern SMTP servers typically validate this parameter
        /// but do not enforce 7BIT or 8BITMIME, except that BINARYMIME requires
        /// CHUNKING/BDAT support. The value is <c>null</c> if the parameter was
        /// not supplied.
        /// </value>
        public string? Body
        {
            get;
        }

        /// <summary>
        /// Gets the DSN RET parameter value supplied in the MAIL FROM command.
        /// </summary>
        /// <value>
        /// The RET parameter specifies how much of the original message should be
        /// returned in Delivery Status Notifications. Valid values are:
        /// <see cref="SMTP_t_DSN_Ret.FullMessage"/> to return the entire message,
        /// and <see cref="SMTP_t_DSN_Ret.Headers"/> to return only the message
        /// headers. If not specified, <see cref="SMTP_t_DSN_Ret.NotSpecified"/> is used.
        /// </value>
        public SMTP_t_DSN_Ret RET
        {
            get;
        }

        /// <summary>
        /// Gets the DSN ENVID parameter value supplied in the MAIL FROM command.
        /// </summary>
        /// <value>
        /// The ENVID parameter provides a client‑supplied envelope identifier used
        /// to correlate Delivery Status Notifications with the original message.
        /// The value is <c>null</c> if the parameter was not provided.
        /// </value>
        public string? ENVID
        {
            get;
        }

        /// <summary>
        /// Gets a value indicating whether the SMTPUTF8 parameter was supplied
        /// with the MAIL FROM command, as defined by RFC 6531.
        /// </summary>
        /// <value>
        /// <c>true</c> if the client specified the SMTPUTF8 parameter;
        /// otherwise, <c>false</c>.
        /// </value>
        /// <remarks>
        /// When <c>true</c>, the client requests SMTPUTF8 support and the
        /// envelope and message headers may contain UTF-8 characters.
        /// </remarks>
        public bool SmtpUtf8
        {
            get;
        }

        #endregion


        #region Obsolete items

        /// <summary>
        /// Gets the reverse-path mailbox supplied in the MAIL FROM command.
        /// </summary>
        /// <value>
        /// The mailbox portion of the MAIL FROM envelope. This value is the
        /// address inside the angle brackets. For the null sender,
        /// the value is an empty string ("").
        /// </value>
        [Obsolete("Use Address?.ToString() instead.")]
        public string Mailbox
        {
            get{ return Address?.ToString() ?? string.Empty; }
        }

        /// <summary>
        /// Gets the domain portion of the mailbox.
        /// </summary>
        /// <remarks>
        /// The domain is extracted from the <see cref="Mailbox"/> value by
        /// taking the portion following the '@' character. For example,
        /// the mailbox <c>user@example.com</c> returns <c>example.com</c>.
        /// If the mailbox does not contain a domain part, an empty string
        /// is returned.
        /// </remarks>        
        [Obsolete("Use Address?.Domain instead.")]
        public string Domain
        {
            get{ 
                return Address?.Domain ?? string.Empty;
            }
        }

        #endregion
    }
}
