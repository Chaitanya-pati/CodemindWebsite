using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Website.Models;
using Website.Services;

namespace Website.Controllers;

public sealed class HomeCareController : Controller
{
    private readonly EmailNotificationQueue _emailNotificationQueue;
    private readonly IConfiguration _configuration;

    public HomeCareController(
        EmailNotificationQueue emailNotificationQueue,
        IConfiguration configuration)
    {
        _emailNotificationQueue = emailNotificationQueue;
        _configuration = configuration;
    }

    [HttpGet("/home-care-software")]
    public IActionResult Index()
    {
        ViewData["Ga4MeasurementId"] = _configuration["Analytics:Ga4MeasurementId"];
        ViewData["MetaPixelId"] = _configuration["Analytics:MetaPixelId"];
        ViewData["ContactEmail"] = _configuration["Logistics:ContactEmail"] ?? "contact@codemindsoftware.com";
        return View("~/Views/HomeCare/Index.cshtml");
    }

    [HttpPost("/home-care-software/contact")]
    [EnableRateLimiting("home-care-contact")]
    public IActionResult Submit([FromBody] HomeCareLeadRequest? request)
    {
        if (request is null)
            return BadRequest(new { success = false, message = "Please check the form and try again." });

        if (!string.IsNullOrWhiteSpace(request.Website))
            return Ok(new { success = true, message = "Your request has been received. Our team will contact you shortly." });

        if (!Uri.TryCreate(request.PageUrl, UriKind.Absolute, out var pageUri)
            || (pageUri.Scheme != Uri.UriSchemeHttp && pageUri.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError(nameof(request.PageUrl), "Please refresh the page and try again.");
        }

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (!_emailNotificationQueue.TryQueueHomeCareLead(request))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                success = false,
                message = "We couldn't receive your request right now. Please try again or email our team."
            });
        }

        return Ok(new
        {
            success = true,
            message = "Your request has been received. Our team will contact you shortly."
        });
    }
}
