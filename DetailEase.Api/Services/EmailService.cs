using System.Net;
using System.Net.Mail;

namespace DetailEase.Api.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendOtpEmailAsync(
            string recipientEmail,
            string otp)
        {
            string senderEmail =
                _configuration["EmailSettings:SenderEmail"]!;

            string appPassword =
                _configuration["EmailSettings:AppPassword"]!;

            string smtpServer =
                _configuration["EmailSettings:SmtpServer"]!;

            int port = int.Parse(
                _configuration["EmailSettings:Port"] ?? "587"
            );

            using var message = new MailMessage();

            message.From = new MailAddress(senderEmail);
            message.To.Add(recipientEmail);

            message.Subject = "DetailEase Email Verification";

            message.Body = $@"
Hello,

Welcome to DetailEase!

Your email verification OTP is:

{otp}

This OTP is valid for 5 minutes.

Please do not share this code with anyone.

Thank you,
DetailEase Team
";

            message.IsBodyHtml = false;

            using var smtp = new SmtpClient(smtpServer, port);

            smtp.Credentials = new NetworkCredential(
                senderEmail,
                appPassword
            );

            smtp.EnableSsl = true;

            await smtp.SendMailAsync(message);
        }
    }
}