using System.Net;
using System.Net.Mail;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Infrastructure.Email;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly EmailSettings _settings;
    private readonly int _maxRetry = 3;

    public EmailService(
        ILogger<EmailService> logger,
        IOptions<EmailSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }


    public async Task SendRawEmailAsync(string toEmail, string subject, string htmlContent)
    {
        await SendEmailWithRetryAsync(toEmail, subject, htmlContent);
    }


    public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetUrl)
    {
        var html = EmailTemplates.PasswordReset(userName, resetUrl);

        await SendEmailWithRetryAsync(toEmail, "Reset Your Password", html);
    }

    private async Task SendEmailWithRetryAsync(string toEmail, string subject, string htmlContent)
    {
        int attempt = 0;

        while (attempt < _maxRetry)
        {
            try
            {
                using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
                {
                    Credentials = new NetworkCredential(
                        _settings.SmtpUser,
                        _settings.SmtpPass
                    ),
                    EnableSsl = true
                };

                var mail = new MailMessage(_settings.From, toEmail, subject, htmlContent)
                {
                    IsBodyHtml = true
                };

                await client.SendMailAsync(mail);

                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
                return;
            }
            catch (Exception ex)
            {
                attempt++;

                _logger.LogWarning(ex,
                    "Email failed. Attempt {Attempt}/{MaxRetry} to {Email}",
                    attempt, _maxRetry, toEmail);

                if (attempt >= _maxRetry)
                {
                    _logger.LogError(ex,
                        "Email FAILED permanently to {Email}",
                        toEmail);

                    throw;
                }

                await Task.Delay(2000);
            }
        }
    }
}