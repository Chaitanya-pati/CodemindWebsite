using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Website.Models;

namespace Website.Services;

public sealed record LogisticsEmailDeliveryResult(bool TeamNotified, bool CustomerAcknowledged);

public sealed class LogisticsLeadEmailSender
{
    private const string SmtpHost = "smtpout.secureserver.net";
    private const int SmtpPort = 465;

    private readonly IConfiguration _configuration;
    private readonly ILogger<LogisticsLeadEmailSender> _logger;

    public LogisticsLeadEmailSender(
        IConfiguration configuration,
        ILogger<LogisticsLeadEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LogisticsEmailDeliveryResult> SendNotificationsAsync(
        LogisticsLeadRequest lead,
        CancellationToken cancellationToken)
    {
        var username = _configuration["TitanMail:Username"]?.Trim();
        var password = _configuration["TitanMail:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Titan Mail SMTP is not configured. Set TitanMail:Username and TitanMail:Password.");
        }

        var teamMessage = CreateTeamNotification(lead, username);
        var customerMessage = CreateCustomerAcknowledgement(lead, username);

        using var client = new SmtpClient
        {
            Timeout = 30_000
        };

        await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect, cancellationToken);
        await client.AuthenticateAsync(username, password, cancellationToken);

        var teamNotified = await TrySendAsync(client, teamMessage, "team notification", cancellationToken);
        var customerAcknowledged = await TrySendAsync(client, customerMessage, "customer acknowledgement", cancellationToken);

        try
        {
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "The SMTP connection could not be closed cleanly after sending demo-request emails.");
        }

        return new LogisticsEmailDeliveryResult(teamNotified, customerAcknowledged);
    }

    private async Task<bool> TrySendAsync(
        SmtpClient client,
        MimeMessage message,
        string emailType,
        CancellationToken cancellationToken)
    {
        try
        {
            await client.SendAsync(message, cancellationToken);
            return true;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to send the {EmailType} email for a logistics demo request.", emailType);
            return false;
        }
    }

    private static MimeMessage CreateTeamNotification(LogisticsLeadRequest lead, string mailbox)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(mailbox));
        message.To.Add(MailboxAddress.Parse(mailbox));
        message.ReplyTo.Add(MailboxAddress.Parse(lead.Email.Trim()));

        var companyForSubject = lead.CompanyName.Trim().Replace('\r', ' ').Replace('\n', ' ');
        message.Subject = $"New logistics demo request — {companyForSubject}";

        var rows = new (string Label, string Value)[]
        {
            ("Full name", lead.FullName.Trim()),
            ("Work email", lead.Email.Trim()),
            ("Phone / WhatsApp", string.IsNullOrWhiteSpace(lead.Phone) ? "Not provided" : lead.Phone.Trim()),
            ("Company", lead.CompanyName.Trim()),
            ("Job title", lead.JobTitle.Trim()),
            ("Country", lead.Country.Trim()),
            ("Company type", lead.CompanyType),
            ("Main challenge", lead.Challenge.Trim()),
            ("Additional message", string.IsNullOrWhiteSpace(lead.Message) ? "Not provided" : lead.Message.Trim()),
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

        var body = new BodyBuilder
        {
            TextBody = string.Join(Environment.NewLine, rows.Select(row => $"{row.Label}: {row.Value}")),
            HtmlBody = $"""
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
                """
        };
        message.Body = body.ToMessageBody();
        return message;
    }

    private static MimeMessage CreateCustomerAcknowledgement(LogisticsLeadRequest lead, string mailbox)
    {
        var customerName = lead.FullName.Trim();
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(mailbox));
        message.To.Add(MailboxAddress.Parse(lead.Email.Trim()));
        message.Subject = "Thank you for contacting CodeMind Software Solutions";

        var body = new BodyBuilder
        {
            TextBody = $"""
                Hello {customerName},

                Thank you for contacting CodeMind Software Solutions. We’ve received your demo request, and our team will get back to you shortly.

                Thank you for choosing CodeMind Software Solutions. We look forward to speaking with you.

                If you have any details to add, you can reply to this email.

                CodeMind Software Solutions Team
                """,
            HtmlBody = $"""
                <!doctype html>
                <html lang="en">
                <body style="margin:0;padding:32px 16px;background:#f1f5f9;font-family:Arial,sans-serif;color:#102033">
                    <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:620px;margin:0 auto;background:#ffffff;border:1px solid #e2e8f0;border-radius:14px;overflow:hidden">
                        <tr>
                            <td style="padding:26px 32px;background:#0b1730;color:#ffffff">
                                <div style="font-size:12px;font-weight:bold;letter-spacing:2px;text-transform:uppercase;color:#f0bd4f">CodeMind Software Solutions</div>
                                <div style="margin-top:8px;font-size:13px;color:#c5ceda">LOGISTICS SOFTWARE SOLUTIONS</div>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding:34px 32px">
                                <div style="margin-bottom:12px;font-size:12px;font-weight:bold;letter-spacing:1.4px;text-transform:uppercase;color:#9a721f">Demo request received</div>
                                <h1 style="margin:0 0 20px;font-size:27px;line-height:1.25;color:#102033">Thank you for contacting us, {WebUtility.HtmlEncode(customerName)}.</h1>
                                <p style="margin:0 0 16px;font-size:16px;line-height:1.65;color:#435166">We’ve received your request. Our team will get back to you shortly.</p>
                                <div style="margin:24px 0;padding:18px 20px;border-left:3px solid #eab543;background:#fff8e8;color:#39465a;font-size:15px;line-height:1.6">
                                    Thank you for choosing <strong>CodeMind Software Solutions</strong>. We look forward to speaking with you.
                                </div>
                                <p style="margin:0;font-size:14px;line-height:1.6;color:#64748b">If you have any details to add, simply reply to this email.</p>
                                <p style="margin:26px 0 0;font-size:15px;line-height:1.6;color:#102033">Warm regards,<br><strong>CodeMind Software Solutions Team</strong></p>
                            </td>
                        </tr>
                        <tr>
                            <td style="padding:16px 32px;background:#f8fafc;border-top:1px solid #e2e8f0;font-size:12px;line-height:1.5;color:#718096">
                                This is an automatic confirmation that we received your demo request.
                            </td>
                        </tr>
                    </table>
                </body>
                </html>
                """
        };
        message.Body = body.ToMessageBody();
        return message;
    }
}