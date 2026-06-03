using System;
using System.IO;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using EmployeeMonitor.Models;

namespace EmployeeMonitor.Services
{
    public class EmailService
    {
        private EmailSettings _settings;

        public EmailService(EmailSettings settings)
        {
            _settings = settings;
        }

        public void UpdateSettings(EmailSettings settings)
        {
            _settings = settings;
        }

        public async Task SendScreenshotAsync(string employeeName, byte[] screenshotBytes, DateTime capturedAt)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Employee Monitor", _settings.SenderEmail));
            message.To.Add(new MailboxAddress("Admin", _settings.RecipientEmail));
            message.Subject = $"Screenshot - {employeeName} - {capturedAt:yyyy-MM-dd HH:mm}";

            var body = new TextPart("plain")
            {
                Text = $"Screenshot captured from {employeeName}'s computer at {capturedAt:yyyy-MM-dd HH:mm:ss}"
            };

            var attachment = new MimePart("image", "jpeg")
            {
                Content = new MimeContent(new MemoryStream(screenshotBytes)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = $"screenshot_{capturedAt:yyyyMMdd_HHmmss}.jpg"
            };

            var multipart = new Multipart("mixed");
            multipart.Add(body);
            multipart.Add(attachment);
            message.Body = multipart;

            await SendAsync(message);
        }

        public async Task SendDailyReportAsync(string employeeName, string reportText, string date, byte[] chartBytes)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Employee Monitor", _settings.SenderEmail));
            message.To.Add(new MailboxAddress("Admin", _settings.RecipientEmail));
            message.Subject = $"Daily Activity Report - {employeeName} - {date}";

            var body = new TextPart("plain")
            {
                Text = reportText
            };

            var multipart = new Multipart("mixed");
            multipart.Add(body);

            if (chartBytes != null && chartBytes.Length > 0)
            {
                var attachment = new MimePart("image", "png")
                {
                    Content = new MimeContent(new MemoryStream(chartBytes)),
                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                    ContentTransferEncoding = ContentEncoding.Base64,
                    FileName = $"activity_chart_{date.Replace("/", "-")}.png"
                };
                multipart.Add(attachment);
            }

            message.Body = multipart;

            await SendAsync(message);
        }

        private async Task SendAsync(MimeMessage message)
        {
            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, _settings.UseSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None);

            await client.AuthenticateAsync(_settings.SenderEmail, _settings.SenderPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
