using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Website.Models;
using Website.Services;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.RateLimiting;

namespace Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly string _contactDataPath;
        private readonly string _emailLeadDataPath;
        private readonly ChatbotService _chatbot;
        private readonly ContactEmailSender _contactEmailSender;

        public HomeController(
            ILogger<HomeController> logger,
            ChatbotService chatbot,
            ContactEmailSender contactEmailSender)
        {
            _logger = logger;
            _chatbot = chatbot;
            _contactEmailSender = contactEmailSender;
            _contactDataPath = Path.Combine("wwwroot", "contacts.json");
            _emailLeadDataPath = Path.Combine(AppContext.BaseDirectory, "App_Data", "email-leads.json");
        }

        public IActionResult Index() => View();

        [HttpPost]
        [EnableRateLimiting("home-contact")]
        public async Task<IActionResult> Contact(
            [FromBody] ContactFormModel? model,
            CancellationToken cancellationToken)
        {
            if (model is null)
                return BadRequest(new { success = false, message = "Please check the form and try again." });

            // Return the same response as a successful submission so bots cannot detect the trap.
            if (!string.IsNullOrWhiteSpace(model.Website))
                return Ok(new { success = true, message = "Thanks! Your message has been received." });

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var delivery = await _contactEmailSender.SendNotificationsAsync(model, cancellationToken);
                if (!delivery.TeamNotified)
                {
                    return Ok(new
                    {
                        success = false,
                        emailSent = false,
                        message = "We couldn't send your message right now. Please try again or contact us directly."
                    });
                }

                SaveContact(model);
                return Ok(new
                {
                    success = true,
                    emailSent = delivery.CustomerAcknowledged,
                    message = delivery.CustomerAcknowledged
                        ? "Thanks! Your message was sent to our team, and a confirmation email is on its way."
                        : "Your message was sent to our team, but we couldn't send the confirmation email."
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unable to deliver home-page contact email notifications.");
                return Ok(new
                {
                    success = false,
                    emailSent = false,
                    message = "We couldn't send your message right now. Please try again or contact us directly."
                });
            }
        }

        private void SaveContact(ContactFormModel model)
        {
            try
            {
                List<ContactFormModel> contacts = new();
                if (System.IO.File.Exists(_contactDataPath))
                {
                    var json = System.IO.File.ReadAllText(_contactDataPath);
                    if (!string.IsNullOrWhiteSpace(json))
                        contacts = JsonSerializer.Deserialize<List<ContactFormModel>>(json) ?? new();
                }

                contacts.Add(model);
                var updatedJson = JsonSerializer.Serialize(contacts, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(_contactDataPath, updatedJson, Encoding.UTF8);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "The contact message was emailed, but could not be saved to the local contact file.");
            }
        }

        [HttpPost]
        public IActionResult EmailLead([FromBody] EmailLeadModel? model)
        {
            if (model is null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var email = model.Email.Trim().ToLowerInvariant();
            var leads = new List<EmailLeadModel>();

            if (System.IO.File.Exists(_emailLeadDataPath))
            {
                var json = System.IO.File.ReadAllText(_emailLeadDataPath);
                if (!string.IsNullOrWhiteSpace(json))
                    leads = JsonSerializer.Deserialize<List<EmailLeadModel>>(json) ?? new();
            }

            if (!leads.Any(lead => string.Equals(lead.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_emailLeadDataPath)!);
                leads.Add(new EmailLeadModel
                {
                    Email = email,
                    Consent = true,
                    CapturedAtUtc = DateTimeOffset.UtcNow,
                    Source = "cta-click",
                    ConsentVersion = "2026-09-19"
                });

                var updatedJson = JsonSerializer.Serialize(leads, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(_emailLeadDataPath, updatedJson, Encoding.UTF8);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task ChatStream([FromBody] ChatRequest request)
        {
            Response.ContentType = "text/event-stream; charset=utf-8";
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["X-Accel-Buffering"] = "no";

            if (string.IsNullOrWhiteSpace(request?.Message))
            {
                await Response.WriteAsync("data: {\"t\":\"Please type a message.\"}\n\n");
                return;
            }

            var ct = HttpContext.RequestAborted;

            await foreach (var chunk in _chatbot.GetStreamingResponseAsync(
                request.Message, request.History ?? new(), ct))
            {
                if (ct.IsCancellationRequested) break;
                var json = System.Text.Json.JsonSerializer.Serialize(new { t = chunk });
                await Response.WriteAsync($"data: {json}\n\n", ct);
                await Response.Body.FlushAsync(ct);
            }

            await Response.WriteAsync("data: [DONE]\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public class ChatRequest
    {
        public string? Message { get; set; }
        public List<ConversationTurn>? History { get; set; }
    }
}
