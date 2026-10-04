using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Website.Models;
using Website.Services;

namespace Website.Controllers;

public sealed class LogisticsController : Controller
{
    private readonly LogisticsLeadEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LogisticsController> _logger;

    public LogisticsController(
        LogisticsLeadEmailSender emailSender,
        IConfiguration configuration,
        ILogger<LogisticsController> logger)
    {
        _emailSender = emailSender;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet("/logistics-software")]
    [HttpGet("/logistics")]
    public IActionResult Index()
    {
        ViewData["Ga4MeasurementId"] = _configuration["Analytics:Ga4MeasurementId"];
        ViewData["MetaPixelId"] = _configuration["Analytics:MetaPixelId"];
        ViewData["WhatsAppNumber"] = _configuration["Logistics:WhatsAppNumber"] ?? "91XXXXXXXXXX";
        ViewData["ContactEmail"] = _configuration["Logistics:ContactEmail"] ?? "contact@codemindsoftware.com";
        return View("~/Views/Logistics/Index.cshtml");
    }

    [HttpPost("/logistics/contact")]
    [EnableRateLimiting("logistics-contact")]
    public async Task<IActionResult> Submit([FromBody] LogisticsLeadRequest? request, CancellationToken cancellationToken)
    {
        if (request is null)
            return BadRequest(new { success = false, message = "Please check the form and try again." });

        if (!string.IsNullOrWhiteSpace(request.Website))
            return Ok(new { success = true, message = "Thanks! Your request has been received." });

        if (!Uri.TryCreate(request.PageUrl, UriKind.Absolute, out var pageUri)
            || (pageUri.Scheme != Uri.UriSchemeHttp && pageUri.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError(nameof(request.PageUrl), "Please refresh the page and try again.");
        }

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var delivery = await _emailSender.SendNotificationsAsync(request, cancellationToken);
            var allEmailsSent = delivery.TeamNotified && delivery.CustomerAcknowledged;
            var emailMessage = allEmailsSent
                ? "Thanks! Your request was sent to our team, and a confirmation email is on its way."
                : delivery.TeamNotified
                    ? "Your request was sent to our team, but we couldn't send the confirmation email. If you need a quick response, please contact us by WhatsApp or email."
                    : delivery.CustomerAcknowledged
                        ? "We sent a confirmation email, but our team notification could not be delivered. Please contact us by WhatsApp or email so we can follow up."
                        : "We couldn't send your request by email. Please try again or contact us by WhatsApp or email.";

            return Ok(new
            {
                success = delivery.TeamNotified,
                emailSent = allEmailsSent,
                message = emailMessage
            });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unable to deliver logistics demo-request email notifications.");
            return Ok(new
            {
                success = false,
                emailSent = false,
                message = "We couldn't send your request right now. Please try again or contact us by WhatsApp or email."
            });
        }
    }
}