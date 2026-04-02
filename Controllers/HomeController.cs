using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Website.Models;
using System.Text.Json;
using System.Text;

namespace Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly string _contactDataPath;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            // Store contacts.json in wwwroot
            _contactDataPath = Path.Combine("wwwroot", "contacts.json");
        }

        public IActionResult Index()
        {
            return View();
        }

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
                    {
                        contacts = JsonSerializer.Deserialize<List<ContactFormModel>>(json) ?? new();
                    }
                }
                contacts.Add(model);
                var updatedJson = JsonSerializer.Serialize(contacts, new JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(_contactDataPath, updatedJson, Encoding.UTF8);
                return Json(new { success = true });
            }
            // Optionally return validation errors
            return BadRequest(ModelState);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
