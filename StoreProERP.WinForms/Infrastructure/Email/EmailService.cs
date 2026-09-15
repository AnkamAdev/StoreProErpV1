using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using StoreProERP.Infrastructure.Configuration;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(
        IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendInvoiceAsync(
        string recipientEmail,
        string subject,
        string body,
        IEnumerable<string> attachmentFiles)
    {
        // -------------------------------------------------
        // Validate email configuration
        // -------------------------------------------------

        if (string.IsNullOrWhiteSpace(
                recipientEmail))
        {
            throw new ArgumentException(
                "Recipient email address is required.",
                nameof(recipientEmail));
        }

        if (string.IsNullOrWhiteSpace(
                _settings.SmtpServer))
        {
            throw new InvalidOperationException(
                "EmailSettings:SmtpServer is not configured.");
        }

        if (_settings.SmtpPort <= 0)
        {
            throw new InvalidOperationException(
                "EmailSettings:SmtpPort is not configured.");
        }

        if (string.IsNullOrWhiteSpace(
                _settings.SenderEmail))
        {
            throw new InvalidOperationException(
                "EmailSettings:SenderEmail is not configured.");
        }

        if (string.IsNullOrWhiteSpace(
                _settings.AppPassword))
        {
            throw new InvalidOperationException(
                "EmailSettings:AppPassword is not configured.");
        }

        // -------------------------------------------------
        // Create email message
        // -------------------------------------------------

        var message =
            new MimeMessage();

        message.From.Add(
            new MailboxAddress(
                _settings.SenderName,
                _settings.SenderEmail));

        message.To.Add(
            MailboxAddress.Parse(
                recipientEmail));

        message.Subject =
            subject;

        // -------------------------------------------------
        // Create email body
        // -------------------------------------------------

        var bodyBuilder =
            new BodyBuilder
            {
                TextBody = body
            };

        // -------------------------------------------------
        // Add attachments
        // -------------------------------------------------

        if (attachmentFiles != null)
        {
            var files =
                attachmentFiles
                    .Where(file =>
                        !string.IsNullOrWhiteSpace(file))
                    .Where(File.Exists)
                    .Distinct(
                        StringComparer.OrdinalIgnoreCase)
                    .ToList();

            foreach (var file in files)
            {
                bodyBuilder.Attachments.Add(
                    file);
            }
        }

        message.Body =
            bodyBuilder.ToMessageBody();

        // -------------------------------------------------
        // Connect and send
        // -------------------------------------------------

        using var smtpClient =
            new SmtpClient();

        try
        {
            SecureSocketOptions socketOptions;

            if (_settings.UseSsl)
            {
                socketOptions =
                    SecureSocketOptions.StartTls;
            }
            else
            {
                socketOptions =
                    SecureSocketOptions.None;
            }

            await smtpClient.ConnectAsync(
                _settings.SmtpServer,
                _settings.SmtpPort,
                socketOptions);

            await smtpClient.AuthenticateAsync(
                _settings.SenderEmail,
                _settings.AppPassword);

            await smtpClient.SendAsync(
                message);
        }
        finally
        {
            if (smtpClient.IsConnected)
            {
                await smtpClient.DisconnectAsync(
                    true);
            }
        }
    }
}