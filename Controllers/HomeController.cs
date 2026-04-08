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
        private readonly ChatbotService _chatbot;

        public HomeController(ILogger<HomeController> logger, ChatbotService chatbot)
        {
            _logger = logger;
            _chatbot = chatbot;
            _contactDataPath = Path.Combine("wwwroot", "contacts.json");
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
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
                return Json(new { reply = "Please type a message." });

            var reply = await _chatbot.GetResponseAsync(request.Message, request.History ?? new());
            return Json(new { reply });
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
