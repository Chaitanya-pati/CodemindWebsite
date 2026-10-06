using Website.Models;

namespace Website.Services;

public sealed class EmailNotificationBackgroundService : BackgroundService
{
    private readonly EmailNotificationQueue _queue;
    private readonly ContactEmailSender _contactEmailSender;
    private readonly LogisticsLeadEmailSender _logisticsEmailSender;
    private readonly HomeCareLeadEmailSender _homeCareEmailSender;
    private readonly ILogger<EmailNotificationBackgroundService> _logger;

    public EmailNotificationBackgroundService(
        EmailNotificationQueue queue,
        ContactEmailSender contactEmailSender,
        LogisticsLeadEmailSender logisticsEmailSender,
        HomeCareLeadEmailSender homeCareEmailSender,
        ILogger<EmailNotificationBackgroundService> logger)
    {
        _queue = queue;
        _contactEmailSender = contactEmailSender;
        _logisticsEmailSender = logisticsEmailSender;
        _homeCareEmailSender = homeCareEmailSender;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                if (job.Contact is not null && job.LogisticsLead is null && job.HomeCareLead is null)
                {
                    var delivery = await _contactEmailSender.SendNotificationsAsync(job.Contact, stoppingToken);
                    LogDeliveryResult("home contact", delivery.TeamNotified, delivery.CustomerAcknowledged);
                }
                else if (job.LogisticsLead is not null && job.Contact is null && job.HomeCareLead is null)
                {
                    var delivery = await _logisticsEmailSender.SendNotificationsAsync(job.LogisticsLead, stoppingToken);
                    LogDeliveryResult("logistics demo request", delivery.TeamNotified, delivery.CustomerAcknowledged);
                }
                else if (job.HomeCareLead is not null && job.Contact is null && job.LogisticsLead is null)
                {
                    var delivery = await _homeCareEmailSender.SendNotificationsAsync(job.HomeCareLead, stoppingToken);
                    LogDeliveryResult("home-care demo request", delivery.TeamNotified, delivery.CustomerAcknowledged);
                }
                else
                {
                    _logger.LogError("An invalid email notification job was found in the background queue.");
                }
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