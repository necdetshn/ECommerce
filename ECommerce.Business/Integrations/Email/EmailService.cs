using ECommerce.Business.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ECommerce.Business.Integrations.Email;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtpSettings;
    public EmailService(IOptionsSnapshot<SmtpSettings> smtpSettings)
    {
        _smtpSettings = smtpSettings.Value;
    }

    public async Task SendAsync(
        string to, 
        string subject, 
        string body, 
        CancellationToken cancellationToken = default)
    {
        var email = new MimeMessage();

        // Gönderen bilgileri
        email.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromEmail));

        // Email bilgileri
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;
        email.Body = new TextPart("html"){Text = body};

        // SMTP bağlantısı
        using var client = new SmtpClient();

        await client.ConnectAsync(
            _smtpSettings.Host,
            _smtpSettings.Port,
            SecureSocketOptions.StartTls,
            cancellationToken);

        // Kimlik doğrulama
        await client.AuthenticateAsync(
            _smtpSettings.Username,
            _smtpSettings.Password,
            cancellationToken);

        // Mail gönderimi
        await client.SendAsync(email, cancellationToken);

        // Bağlantıyı kapatma
        await client.DisconnectAsync(true, cancellationToken);
    }
}