using BusinessLayer.Abstract;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.IO; // Dosya işlemleri için bu şart
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class EmailManager : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailManager(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var email = new MimeMessage();
                var senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "sistem@belbim.com";
                var senderName = _configuration["EmailSettings:SenderName"] ?? "İstanbulkart Sistem";

                email.From.Add(new MailboxAddress(senderName, senderEmail));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = htmlBody };
                email.Body = builder.ToMessageBody();
                string directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "TempMails");

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                string safeSubject = subject.Replace(":", "").Replace(" ", "_");

                string fileName = $"{safeSubject}_{DateTime.Now:yyyyMMdd_HHmmss}.eml";
                string filePath = Path.Combine(directoryPath, fileName);

                await email.WriteToAsync(filePath);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[MAİL SİMÜLASYONU BAŞARILI] Mail bilgisayara kaydedildi:");
                Console.WriteLine($"Konum: {filePath}\n");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nMail Kayıt Hatası: {ex.Message}\n");
                Console.ResetColor();
            }
        }
    }
}