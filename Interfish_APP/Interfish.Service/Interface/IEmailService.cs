using Interfish.Domain;
using Interfish.Web.Models;
using System.Net.Mail;

namespace Interfish.Web.Service.Interface
{
    public interface IEmailService
    {
        Task SendEmailAsync(EmailMessage allMails);
    }
}
