// using Microsoft.AspNetCore.Identity.UI.Services;
// using Microsoft.Extensions.Options;
// using System.Net;
// using System.Net.Mail;
// using System.Threading.Tasks;

// namespace ERPSolutions.Services
// {
//     public class EmailSender : IEmailSender
//     {
//         private readonly SmtpSettings _smtpSettings;

//         public EmailSender(IOptions<SmtpSettings> smtpSettings)
//         {
//             _smtpSettings = smtpSettings.Value;
//         }

//         public async Task SendEmailAsync(string email, string subject, string htmlMessage)
//         {
//             using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
//             {
//                 Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
//                 EnableSsl = _smtpSettings.UseSSL
//             };

//             var mailMessage = new MailMessage
//             {
//                 From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
//                 Subject = subject,
//                 Body = htmlMessage,
//                 IsBodyHtml = true
//             };
//             mailMessage.To.Add(email);

//             await client.SendMailAsync(mailMessage);
//         }
//     }

//     public class SmtpSettings
//     {
//         public string Host { get; set; } = "smtp.gmail.com";
//         public int Port { get; set; } = 587;
//         public string Username { get; set; } = "";
//         public string Password { get; set; } = "";
//         public string FromEmail { get; set; } = "";
//         public string FromName { get; set; } = "ERPSolutions";
//         public bool UseSSL { get; set; } = true;
//     }
// }



using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ERPSolutions.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly SmtpSettings _smtpSettings;

        public EmailSender(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromEmail));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;

            message.Body = new TextPart("html")
            {
                Text = htmlMessage
            };

            using var client = new SmtpClient();

            // Port 587 => STARTTLS (this is what Gmail expects; SslOnConnect is for port 465)
            await client.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }

    public class SmtpSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string FromEmail { get; set; } = "";
        public string FromName { get; set; } = "ERPSolutions";
        public bool UseSSL { get; set; } = true;
    }
}