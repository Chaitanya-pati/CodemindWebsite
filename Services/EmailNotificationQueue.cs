using System.Threading.Channels;
using Website.Models;

namespace Website.Services;

public sealed record EmailNotificationJob(ContactFormModel Contact);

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

        return _channel.Writer.TryWrite(new EmailNotificationJob(snapshot));
    }

    public IAsyncEnumerable<EmailNotificationJob> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}
