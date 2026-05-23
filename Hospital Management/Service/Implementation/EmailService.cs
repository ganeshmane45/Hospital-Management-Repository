using Hospital_Management.Service.Defination;
using System.Net;
using System.Net.Mail;

namespace Hospital_Management.Service.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpClient =
                new SmtpClient(
                _configuration[
                "EmailSettings:SmtpServer"])
                {
                    Port =
                    Convert.ToInt32(
                    _configuration[
                    "EmailSettings:Port"]),

                    Credentials =
                    new NetworkCredential(
                        _configuration[
                        "EmailSettings:SenderEmail"],

                        _configuration[
                        "EmailSettings:Password"]),

                    EnableSsl =
                        true
                };

            MailMessage mail =
                new MailMessage
                {
                    From =
                    new MailAddress(
                    _configuration[
                    "EmailSettings:SenderEmail"]),

                    Subject =
                        subject,

                    Body =
                        body,

                    IsBodyHtml =
                        true
                };

            mail.To.Add(
                toEmail);

            await smtpClient
                .SendMailAsync(
                mail);
        }
    }
}