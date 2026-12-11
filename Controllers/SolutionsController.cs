using Microsoft.AspNetCore.Mvc;
using Website.Seo;

namespace Website.Controllers;

/// <summary>
/// One controller for the service and industry routes. Content lives in the site catalog, so a
/// page cannot exist without its metadata, breadcrumbs, FAQs and Service schema.
/// </summary>
public class SolutionsController : Controller
{
    [HttpGet("services/{slug}")]
    public IActionResult Service(string slug) => Render(slug, "service");

    [HttpGet("{slug}")]
    public IActionResult Industry(string slug) => Render(slug, "industry");

    private IActionResult Render(string slug, string kind)
    {
        var page = SolutionCatalog.Find(slug);
        if (page is null || page.Kind != kind)
            return NotFound();

        ViewData["Seo"] = new PageSeo
        {
            Title = page.Title,
            Description = page.Description,
            Path = page.Path,
            Breadcrumbs = new[] { new Crumb(page.Label, page.Path) },
            Service = new ServiceInfo(
                page.Label + " in Belgaum (Belagavi)",
                page.Label,
                page.Description),
            Faqs = page.Faqs,
            Section = page.Kind == "service" ? "services" : "industries"
        };

        return View("Page", page);
    }
}
