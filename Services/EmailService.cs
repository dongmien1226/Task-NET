using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

namespace ClothingStoreBackend.Services
{
    public class EmailService
    {
        private readonly string _smtpHost = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _fromEmail = "dongmien2612@gmail.com";
        private readonly string _emailPassword = "losvkqlekqzqmmrh";

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Clothing Store", _fromEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpHost, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_fromEmail, _emailPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
