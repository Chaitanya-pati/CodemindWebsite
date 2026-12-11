namespace Website.Services;

public sealed class EmailNotificationBackgroundService : BackgroundService
{
    private readonly EmailNotificationQueue _queue;
    private readonly ContactEmailSender _contactEmailSender;
    private readonly ILogger<EmailNotificationBackgroundService> _logger;

    public EmailNotificationBackgroundService(
        EmailNotificationQueue queue,
        ContactEmailSender contactEmailSender,
        ILogger<EmailNotificationBackgroundService> logger)
    {
        _queue = queue;
        _contactEmailSender = contactEmailSender;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                var delivery = await _contactEmailSender.SendNotificationsAsync(job.Contact, stoppingToken);
                LogDeliveryResult("home contact", delivery.TeamNotified, delivery.CustomerAcknowledged);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "A queued email notification could not be delivered.");
            }
        }
    }

    private void LogDeliveryResult(string requestType, bool teamNotified, bool customerAcknowledged)
    {
        if (!teamNotified)
            _logger.LogError("The team notification email for a {RequestType} could not be delivered.", requestType);

        if (!customerAcknowledged)
            _logger.LogWarning("The customer acknowledgment email for a {RequestType} could not be delivered.", requestType);
    }
}
