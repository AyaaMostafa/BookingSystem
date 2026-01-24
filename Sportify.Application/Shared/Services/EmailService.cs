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
        private  readonly EmailSettings _emailSettings;

        public  EmailService( IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public  async Task SendEmail(EmailModel emailModel)
        {
            try
            {
                var client = new SmtpClient();
                await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(_emailSettings.FromEmail, "agukurbgkjffrgns");
                var bodyBuilder = new BodyBuilder
                {
                    TextBody = emailModel.Message,
                };

                var message = new MimeMessage
                {
                    Subject = emailModel.Subject ?? "No Subject",
                    Body = bodyBuilder.ToMessageBody()
                };
                message.From.Add(new MailboxAddress("Sportify", _emailSettings.FromEmail));
                message.To.Add(new MailboxAddress("", emailModel.Email));
                await client.SendAsync(message);


            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error sending email: {ex.Message}");
            }

        }
    }
}   