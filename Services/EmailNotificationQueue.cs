using System.Threading.Channels;
using Website.Models;

namespace Website.Services;

public sealed record EmailNotificationJob(
    ContactFormModel? Contact = null,
    LogisticsLeadRequest? LogisticsLead = null);

public sealed class EmailNotificationQueue
{
    private readonly Channel<EmailNotificationJob> _channel =
        Channel.CreateBounded<EmailNotificationJob>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });

    public bool TryQueueContact(ContactFormModel contact)
    {
        var snapshot = new ContactFormModel
        {
            Name = contact.Name,
            Email = contact.Email,
            Phone = contact.Phone,
            Message = contact.Message,
            Website = ""
        };

        return _channel.Writer.TryWrite(new EmailNotificationJob(Contact: snapshot));
    }

    public bool TryQueueLogisticsLead(LogisticsLeadRequest lead)
    {
        var snapshot = new LogisticsLeadRequest
        {
            FullName = lead.FullName,
            Email = lead.Email,
            Phone = lead.Phone,
            CompanyName = lead.CompanyName,
            JobTitle = lead.JobTitle,
            Country = lead.Country,
            CompanyType = lead.CompanyType,
            Challenge = lead.Challenge,
            Message = lead.Message,
            UtmSource = lead.UtmSource,
            UtmMedium = lead.UtmMedium,
            UtmCampaign = lead.UtmCampaign,
            PageUrl = lead.PageUrl,
            Website = ""
        };

        return _channel.Writer.TryWrite(new EmailNotificationJob(LogisticsLead: snapshot));
    }

    public IAsyncEnumerable<EmailNotificationJob> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}