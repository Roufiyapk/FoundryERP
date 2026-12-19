
using IdentityService.Application.Interfaces.Services;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace IdentityService.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IConfiguration configuration,
        ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string body)
    {
        _logger.LogInformation(
            "Email sending process started.");

        using var smtp = new SmtpClient();

        try
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                GetRequiredSetting("EmailSettings:SenderName"),
                GetRequiredSetting("EmailSettings:SenderEmail")));

            email.To.Add(MailboxAddress.Parse(toEmail));

            email.Subject = subject;

            email.Body = new TextPart("plain")
            {
                Text = body
            };

            await smtp.ConnectAsync(
                GetRequiredSetting("EmailSettings:Host"),
                int.Parse(GetRequiredSetting("EmailSettings:Port")),
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                GetRequiredSetting("EmailSettings:Username"),
                GetRequiredSetting("EmailSettings:Password"));

            await smtp.SendAsync(email);

            _logger.LogInformation(
                "Email sent successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Email sending failed.");

            throw;
        }
        finally
        {
            if (smtp.IsConnected)
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }

    private string GetRequiredSetting(string key)
    {
        return _configuration[key]
            ?? throw new InvalidOperationException(
                $"Missing configuration: {key}");
    }
}
