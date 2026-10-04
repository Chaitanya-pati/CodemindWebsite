using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Website.Models;

namespace Website.Services;

public sealed record ContactEmailDeliveryResult(bool TeamNotified, bool CustomerAcknowledged);

public sealed class ContactEmailSender
{
    private const string SmtpHost = "smtpout.secureserver.net";
    private const int SmtpPort = 465;

    private readonly IConfiguration _configuration;
    private readonly ILogger<ContactEmailSender> _logger;

    public ContactEmailSender(
        IConfiguration configuration,
        ILogger<ContactEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<ContactEmailDeliveryResult> SendNotificationsAsync(
        ContactFormModel contact,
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
            client,
            CreateTeamNotification(contact, username),
            "team notification",
            cancellationToken);
        var customerAcknowledged = await TrySendAsync(
            client,
            CreateCustomerAcknowledgement(contact, username),
            "customer acknowledgement",
            cancellationToken);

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
            _logger.LogWarning(exception, "The SMTP connection could not be closed cleanly after sending a contact email.");
        }

        return new ContactEmailDeliveryResult(teamNotified, customerAcknowledged);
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
            _logger.LogError(exception, "Failed to send the {EmailType} email for a website contact request.", emailType);
            return false;
        }
    }

    private static MimeMessage CreateTeamNotification(ContactFormModel contact, string mailbox)
    {
        var name = contact.Name.Trim();
        var email = contact.Email.Trim();
        var phone = string.IsNullOrWhiteSpace(contact.Phone) ? "Not provided" : contact.Phone.Trim();
        var messageText = contact.Message.Trim();

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(mailbox));
        message.To.Add(MailboxAddress.Parse(mailbox));
        message.ReplyTo.Add(MailboxAddress.Parse(email));
        message.Subject = "New website contact request";

        var body = new BodyBuilder
        {
            TextBody = $"""
                New website contact request

                Name: {name}
                Email: {email}
                Phone: {phone}

                Message:
                {messageText}
                """,
            HtmlBody = $"""
                <!doctype html>
                <html lang="en">
                <body style="margin:0;padding:24px;background:#f1f5f9;font-family:Arial,sans-serif;color:#102033">
                    <div style="max-width:680px;margin:0 auto;padding:28px;background:#ffffff;border:1px solid #e2e8f0;border-radius:12px">
                        <p style="margin:0 0 8px;color:#8a651c;font-size:12px;font-weight:bold;letter-spacing:1.5px">CODEMIND SOFTWARE SOLUTIONS</p>
                        <h1 style="margin:0 0 22px;font-size:24px">New website contact request</h1>
                        <table style="width:100%;border-collapse:collapse">
                            {HtmlRow("Name", name)}
                            {HtmlRow("Email", email)}
                            {HtmlRow("Phone", phone)}
                            {HtmlRow("Message", messageText)}
                        </table>
                    </div>
                </body>
                </html>
                """
        };
        message.Body = body.ToMessageBody();
        return message;
    }

    private static MimeMessage CreateCustomerAcknowledgement(ContactFormModel contact, string mailbox)
    {
        var customerName = contact.Name.Trim();
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(mailbox));
        message.To.Add(MailboxAddress.Parse(contact.Email.Trim()));
        message.Subject = "Thank you for contacting CodeMind Software Solutions";

        var body = new BodyBuilder
        {
            TextBody = $"""
                Hello {customerName},

                Thank you for contacting CodeMind Software Solutions. We’ve received your message, and our team will get back to you shortly.

                If you have any details to add, you can reply to this email.

                CodeMind Software Solutions Team
                """,
            HtmlBody = $"""
                <!doctype html>
                <html lang="en">
                <body style="margin:0;padding:32px 16px;background:#f1f5f9;font-family:Arial,sans-serif;color:#102033">
                    <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:620px;margin:0 auto;background:#ffffff;border:1px solid #e2e8f0;border-radius:14px;overflow:hidden">
                        <tr><td style="padding:26px 32px;background:#0b1730;color:#ffffff;font-size:14px;font-weight:bold;letter-spacing:1px">CodeMind Software Solutions</td></tr>
                        <tr><td style="padding:34px 32px">
                            <h1 style="margin:0 0 20px;font-size:27px;line-height:1.25;color:#102033">Thank you for contacting us, {WebUtility.HtmlEncode(customerName)}.</h1>
                            <p style="margin:0 0 16px;font-size:16px;line-height:1.65;color:#435166">We’ve received your message, and our team will get back to you shortly.</p>
                            <p style="margin:0;font-size:14px;line-height:1.6;color:#64748b">If you have any details to add, simply reply to this email.</p>
                            <p style="margin:26px 0 0;font-size:15px;line-height:1.6;color:#102033">Warm regards,<br><strong>CodeMind Software Solutions Team</strong></p>
                        </td></tr>
                    </table>
                </body>
                </html>
                """
        };
        message.Body = body.ToMessageBody();
        return message;
    }

    private static string HtmlRow(string label, string value) =>
        "<tr>"
        + "<th align=\"left\" valign=\"top\" style=\"width:150px;padding:10px 12px;border-top:1px solid #e2e8f0;color:#64748b;font-size:13px\">"
        + WebUtility.HtmlEncode(label)
        + "</th>"
        + "<td style=\"padding:10px 12px;border-top:1px solid #e2e8f0;font-size:14px;white-space:pre-wrap\">"
        + WebUtility.HtmlEncode(value)
        + "</td></tr>";
}