using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Website.Models;

namespace Website.Services;

public sealed record HomeCareEmailDeliveryResult(bool TeamNotified, bool CustomerAcknowledged);

public sealed class HomeCareLeadEmailSender
{
    private const string SmtpHost = "smtpout.secureserver.net";
    private const int SmtpPort = 465;

    private readonly IConfiguration _configuration;
    private readonly ILogger<HomeCareLeadEmailSender> _logger;

    public HomeCareLeadEmailSender(
        IConfiguration configuration,
        ILogger<HomeCareLeadEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<HomeCareEmailDeliveryResult> SendNotificationsAsync(
        HomeCareLeadRequest lead,
        CancellationToken cancellationToken)
    {
        var username = _configuration["TitanMail:Username"]?.Trim();
        var password = _configuration["TitanMail:Password"];
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Titan Mail SMTP is not configured. Set TitanMail:Username and TitanMail:Password.");
        }

        using var client = new SmtpClient { Timeout = 30_000 };
        await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.SslOnConnect, cancellationToken);
        await client.AuthenticateAsync(username, password, cancellationToken);

        var teamNotified = await TrySendAsync(
            client, CreateTeamNotification(lead, username), "team notification", cancellationToken);
        var customerAcknowledged = await TrySendAsync(
            client, CreateCustomerAcknowledgement(lead, username), "customer acknowledgement", cancellationToken);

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
            _logger.LogWarning(exception, "The SMTP connection could not be closed cleanly after sending a home-care request.");
        }

        return new HomeCareEmailDeliveryResult(teamNotified, customerAcknowledged);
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
            _logger.LogError(exception, "Failed to send the {EmailType} email for a home-care demo request.", emailType);
            return false;
        }
    }

    private static MimeMessage CreateTeamNotification(HomeCareLeadRequest lead, string mailbox)
    {
        var subjectCompany = lead.CompanyName.Trim().Replace('\r', ' ').Replace('\n', ' ');
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(mailbox));
        message.To.Add(MailboxAddress.Parse(mailbox));
        message.ReplyTo.Add(MailboxAddress.Parse(lead.Email.Trim()));
        message.Subject = $"New home-care software demo request — {subjectCompany}";

        var rows = new (string Label, string Value)[]
        {
            ("Full name", lead.FullName.Trim()),
            ("Work email", lead.Email.Trim()),
            ("Company", lead.CompanyName.Trim()),
            ("Job title", lead.JobTitle.Trim()),
            ("Country", lead.Country.Trim()),
            ("Agency type", lead.AgencyType),
            ("Number of caregivers", lead.CaregiverCount),
            ("Main challenge", lead.MainChallenge),
            ("Additional message", string.IsNullOrWhiteSpace(lead.Message) ? "Not provided" : lead.Message.Trim()),
            ("UTM source", string.IsNullOrWhiteSpace(lead.UtmSource) ? "Not provided" : lead.UtmSource.Trim()),
            ("UTM medium", string.IsNullOrWhiteSpace(lead.UtmMedium) ? "Not provided" : lead.UtmMedium.Trim()),
            ("UTM campaign", string.IsNullOrWhiteSpace(lead.UtmCampaign) ? "Not provided" : lead.UtmCampaign.Trim()),
            ("Page URL", lead.PageUrl.Trim())
        };

        var htmlRows = string.Join(Environment.NewLine, rows.Select(row =>
            "<tr><th align=\"left\" valign=\"top\" style=\"width:190px;padding:10px 12px;border-top:1px solid #e2e8f0;color:#64748b;font-size:13px\">"
            + WebUtility.HtmlEncode(row.Label)
            + "</th><td style=\"padding:10px 12px;border-top:1px solid #e2e8f0;font-size:14px;white-space:pre-wrap\">"
            + WebUtility.HtmlEncode(row.Value)
            + "</td></tr>"));

        message.Body = new BodyBuilder
        {
            TextBody = string.Join(Environment.NewLine, rows.Select(row => $"{row.Label}: {row.Value}")),
            HtmlBody = $"""
                <!doctype html>
                <html lang="en">
                <body style="margin:0;padding:24px;background:#f1f5f9;font-family:Arial,sans-serif;color:#102033">
                    <div style="max-width:680px;margin:0 auto;padding:28px;background:#fff;border:1px solid #e2e8f0;border-radius:12px">
                        <p style="margin:0 0 8px;color:#147f82;font-size:12px;font-weight:bold;letter-spacing:1.5px">CODEMIND HOME CARE SOFTWARE</p>
                        <h1 style="margin:0 0 22px;font-size:24px">New personalized demo request</h1>
                        <table style="width:100%;border-collapse:collapse">{htmlRows}</table>
                    </div>
                </body>
                </html>
                """
        }.ToMessageBody();

        return message;
    }

    private static MimeMessage CreateCustomerAcknowledgement(HomeCareLeadRequest lead, string mailbox)
    {
        var safeName = WebUtility.HtmlEncode(lead.FullName.Trim());
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(mailbox));
        message.To.Add(MailboxAddress.Parse(lead.Email.Trim()));
        message.Subject = "Thank you for contacting CodeMind Software Solutions";
        message.Body = new BodyBuilder
        {
            TextBody = $"""
                Hello {lead.FullName.Trim()},

                Thank you for contacting CodeMind Software Solutions about home-care software. We’ve received your request, and our team will get back to you to discuss your agency's workflow.

                CodeMind Software Solutions Team
                """,
            HtmlBody = $"""
                <!doctype html>
                <html lang="en">
                <body style="margin:0;padding:32px 16px;background:#f1f5f9;font-family:Arial,sans-serif;color:#102033">
                    <div style="max-width:620px;margin:0 auto;padding:32px;background:#fff;border:1px solid #e2e8f0;border-radius:14px">
                        <p style="margin:0 0 8px;color:#147f82;font-size:12px;font-weight:bold;letter-spacing:1.5px">CODEMIND SOFTWARE SOLUTIONS</p>
                        <h1 style="margin:0 0 18px;font-size:26px">Thanks, {safeName}.</h1>
                        <p style="font-size:15px;line-height:1.7;color:#435166">We’ve received your home-care software demo request. Our team will get back to you to discuss your agency’s workflows and what you would like to improve.</p>
                        <p style="margin:26px 0 0;font-size:14px;color:#64748b">CodeMind Software Solutions Team</p>
                    </div>
                </body>
                </html>
                """
        }.ToMessageBody();

        return message;
    }
}
