using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface IEmailService
    {
        Task SendRawEmailAsync(string toEmail, string subject, string htmlContent);
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetUrl);
    }
}
