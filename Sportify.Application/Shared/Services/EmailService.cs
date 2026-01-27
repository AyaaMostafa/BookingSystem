using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Options;
using MimeKit;
using Sportify.Domain.ServiceModels;



namespace Sportify.Application.Shared.Services
{
    public class EmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmail(EmailModel emailModel)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_emailSettings.FromEmail, "agukurbgkjffrgns");

                    var bodyBuilder = new BodyBuilder
                    {
                        HtmlBody = emailModel.Message,  // Use HtmlBody for HTML content
                    };

                    var message = new MimeMessage
                    {
                        Subject = emailModel.Subject ?? "No Subject",
                        Body = bodyBuilder.ToMessageBody()
                    };

                    message.From.Add(new MailboxAddress("Sportify", _emailSettings.FromEmail));
                    message.To.Add(new MailboxAddress("", emailModel.Email));

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
                catch (Exception ex)
                {
                    // Throw instead of silently catching
                    throw new InvalidOperationException($"Error sending email: {ex.Message}", ex);
                }
            }
        }
    }
}