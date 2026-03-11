using Interfish.Domain;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;



namespace Interfish.Service.Implementation
{
    public class EmailSender : IEmailSender
    {
        
           private readonly MailSettings _mailSettings;

            public EmailSender(IOptions<MailSettings> mailSettings)
            {
                _mailSettings = mailSettings.Value;
            }

            public async Task SendEmailAsync(string email, string subject, string htmlMessage)
            {
                var message = new MailMessage();
                message.From = new MailAddress(_mailSettings.SmtpUserName, _mailSettings.SendersName);
                message.To.Add(email);
                message.Subject = subject;
                message.Body = htmlMessage;
                message.IsBodyHtml = true;

                using var client = new SmtpClient(_mailSettings.SmtpServer, _mailSettings.SmtpServerPort);
                client.Credentials = new NetworkCredential(
                    _mailSettings.SmtpUserName,
                    _mailSettings.SmtpPassword
                );
                client.EnableSsl = _mailSettings.EnableSsl;
                client.UseDefaultCredentials = false;

                await client.SendMailAsync(message);
        }
     }
}
