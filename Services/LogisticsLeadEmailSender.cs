using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Website.Models;

namespace Website.Services;

public sealed class LogisticsLeadEmailSender
{
    private const string SmtpHost = "smtpout.secureserver.net";
    private const int SmtpPort = 465;

    private readonly IConfiguration _configuration;

    public LogisticsLeadEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(LogisticsLeadRequest lead, CancellationToken cancellationToken)
    {
        var username = _configuration["TitanMail:Username"]?.Trim();
        var password = _configuration["TitanMail:Password"];
        if (string.IsNullOrWhiteSpace(password))
            password = Environment.GetEnvironmentVariable("TITAN_MAIL_PASSWORD");

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Titan Mail SMTP is not configured. Set TitanMail:Username and TitanMail:Password.");
        }

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(username));
        message.To.Add(MailboxAddress.Parse(username));
        message.ReplyTo.Add(MailboxAddress.Parse(lead.Email.Trim()));

        var companyForSubject = lead.CompanyName.Trim().Replace('\r', ' ').Replace('\n', ' ');
        message.Subject = $"New logistics demo request — {companyForSubject}";

        var rows = new (string Label, string Value)[]
        {
            ("Full name", lead.FullName.Trim()),
            ("Work email", lead.Email.Trim()),
            ("Phone / WhatsApp", lead.Phone.Trim()),
            ("Company", lead.CompanyName.Trim()),
            ("Company type", lead.CompanyType),
            ("Interest", lead.Interest),
            ("Operational challenge", string.IsNullOrWhiteSpace(lead.Challenge) ? "Not provided" : lead.Challenge.Trim()),
            ("UTM source", string.IsNullOrWhiteSpace(lead.UtmSource) ? "Not provided" : lead.UtmSource.Trim()),
            ("UTM medium", string.IsNullOrWhiteSpace(lead.UtmMedium) ? "Not provided" : lead.UtmMedium.Trim()),
            ("UTM campaign", string.IsNullOrWhiteSpace(lead.UtmCampaign) ? "Not provided" : lead.UtmCampaign.Trim()),
            ("Page URL", lead.PageUrl.Trim())
        };

        var htmlRows = string.Join(Environment.NewLine, rows.Select(row =>
            "<tr>"
            + "<th align=\"left\" valign=\"top\" style=\"width:190px;padding:10px 12px;border-top:1px solid #e2e8f0;color:#64748b;font-size:13px\">"
            + WebUtility.HtmlEncode(row.Label)
            + "</th>"
            + "<td style=\"padding:10px 12px;border-top:1px solid #e2e8f0;font-size:14px;white-space:pre-wrap\">"
            + WebUtility.HtmlEncode(row.Value)
            + "</td></tr>"));

        var htmlBody = $"""
            <!doctype html>
            <html lang="en">
            <body style="margin:0;padding:24px;background:#f1f5f9;font-family:Arial,sans-serif;color:#102033">
                <div style="max-width:680px;margin:0 auto;padding:28px;background:#ffffff;border:1px solid #e2e8f0;border-radius:12px">
                    <p style="margin:0 0 8px;color:#8a651c;font-size:12px;font-weight:bold;letter-spacing:1.5px">CODEMIND LOGISTICS</p>
                    <h1 style="margin:0 0 22px;font-size:24px">New demo request</h1>
                    <table style="width:100%;border-collapse:collapse">
                        {htmlRows}
                    </table>
                </div>
            </body>
            </html>
            """;

        var body = new BodyBuilder
        {
            TextBody = string.Join(Environment.NewLine, rows.Select(row => $"{row.Label}: {row.Value}")),
            HtmlBody = htmlBody
        };
        message.Body = body.ToMessageBody();

        using var client = new SmtpClient
        {
            Timeout = 30_000
        };

        await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect, cancellationToken);
        await client.AuthenticateAsync(username, password, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}