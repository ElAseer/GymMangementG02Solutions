using GymMangement.MailHelpers;
using GymMangement.Services.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;


namespace GymMangement.Services.Classes
{
    public class MailService : IMailService
    {
        private readonly MailSettings _settings;

        public MailService(IOptions<MailSettings> options)
        {
            _settings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            //1)Build the Message
            var mail = new MimeMessage { Subject = email.Subject };

            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));

            mail.To.Add(MailboxAddress.Parse(email.To));

            mail.Body = new TextPart("html") { Text = email.Body };

            //2) Connection smtp server

            using var smtp = new SmtpClient(); // MailKit.Net.Smtp, not System.Net.Mail

            await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
            await smtp.SendAsync(new MailKit.SendRequest(mail));
            await smtp.DisconnectAsync(true);
        }
    }
}