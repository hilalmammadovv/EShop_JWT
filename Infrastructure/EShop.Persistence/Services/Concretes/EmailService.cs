using EShop.Application.Services.Abstracts;
using EShop.Application.Settings;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace EShop.Persistence.Services.Concretes;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;
        email.Body = new TextPart("html") { Text = body };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_settings.SmtpServer, _settings.Port, SecureSocketOptions.StartTls);

        // *** ŞIFRƏ ***
        // appsettings.json -> EmailConfig -> Password sahəsinə
        // Gmail App Password yazın (16 simvol, boşluqsuz)
        await smtp.AuthenticateAsync(_settings.Username, _settings.Password);

        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}
