using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using UserManagement.Application.Abstractions;
using UserManagement.Infrastructure.Settings;

namespace UserManagement.Infrastructure.Identity
{
    public class MailKitEmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public MailKitEmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendWelcomeEmailAsync(string email, string displayName)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
            message.To.Add(new MailboxAddress(displayName, email));
            message.Subject = "Welcome to User Management System!";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <h1>Welcome, {displayName}!</h1>
                    <p>Thank you for registering with our system.</p>
                    <p>We are glad to have you on board.</p>
                    <br/>
                    <p>Best regards,<br/>The Team</p>"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, _settings.EnableSsl);

                if (!string.IsNullOrWhiteSpace(_settings.SmtpPassword))
                {
                    await client.AuthenticateAsync(_settings.SenderEmail, _settings.SmtpPassword);
                }

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Logic: Fail gracefully, log the error.
                Console.WriteLine($"[Email Service Error]: {ex.Message}");
            }
        }
    }
}
