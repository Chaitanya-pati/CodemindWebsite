using Microsoft.AspNetCore.Mvc;
using Website.Seo;

namespace Website.Controllers;

public class InsightsController : Controller
{
    [HttpGet("insights")]
    public IActionResult Index()
    {
        ViewData["Seo"] = new PageSeo
        {
            Title = "Software Insights for Growing Businesses | CodeMind",
            Description = "Practical notes on choosing, building and running business software: vendor selection, ERP decisions, billing and inventory, and IoT monitoring.",
            Path = "/insights",
            Breadcrumbs = new[] { new Crumb("Insights", "/insights") },
            Section = "insights"
        };

        return View(InsightsCatalog.All);
    }

    [HttpGet("insights/{slug}")]
    public IActionResult Article(string slug)
    {
        var article = InsightsCatalog.Find(slug);
        if (article is null)
            return NotFound();

        ViewData["Seo"] = new PageSeo
        {
            Title = article.Title,
            Description = article.Description,
            Path = article.Path,
            OpenGraphType = "article",
            Breadcrumbs = new[]
            {
                new Crumb("Insights", "/insights"),
                new Crumb(article.H1, article.Path)
            },
            Article = new ArticleInfo(article.H1, article.Published, article.Updated),
            Section = "insights"
        };

        return View(article);
    }
}
