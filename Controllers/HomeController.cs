using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Website.Models;
using Website.Services;
using System.Text.Json;
using System.Text;

namespace Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly string _contactDataPath;
        private readonly string _emailLeadDataPath;
        private readonly ChatbotService _chatbot;

        public HomeController(ILogger<HomeController> logger, ChatbotService chatbot)
        {
            _logger = logger;
            _chatbot = chatbot;
            _contactDataPath = Path.Combine("wwwroot", "contacts.json");
            _emailLeadDataPath = Path.Combine(AppContext.BaseDirectory, "App_Data", "email-leads.json");
        }

        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Contact([FromBody] ContactFormModel model)
        {
            if (ModelState.IsValid)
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
                return Json(new { success = true });
            }
            return BadRequest(ModelState);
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
