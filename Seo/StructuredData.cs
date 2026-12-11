using System.Text.Json;

namespace Website.Seo;

/// <summary>
/// Builds the JSON-LD graph for a page: the site-wide Organization and WebSite nodes plus
/// the page's own WebPage, BreadcrumbList, Service, FAQPage and Article nodes.
/// </summary>
public static class StructuredData
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static string ForPage(PageSeo seo)
    {
        var graph = new List<object> { Organization(), WebSite(), WebPage(seo) };

        if (seo.Breadcrumbs.Count > 0)
            graph.Add(Breadcrumbs(seo));

        if (seo.Service is not null)
            graph.Add(Service(seo));

        if (seo.Faqs.Count > 0)
            graph.Add(FaqPage(seo));

        if (seo.Article is not null)
            graph.Add(Article(seo));

        return JsonSerializer.Serialize(
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = graph
            },
            JsonOptions);
    }

    public static List<object> FaqQuestions(IEnumerable<FaqItem> faqs) =>
        faqs.Select(faq => (object)new Dictionary<string, object>
        {
            ["@type"] = "Question",
            ["name"] = faq.Question,
            ["acceptedAnswer"] = new Dictionary<string, object>
            {
                ["@type"] = "Answer",
                ["text"] = faq.Answer
            }
        }).ToList();

    private static Dictionary<string, object> Organization() => new()
    {
        ["@type"] = new[] { "Organization", "LocalBusiness" },
        ["@id"] = SiteBusiness.Url + "/#organization",
        ["name"] = SiteBusiness.Name,
        ["url"] = SiteBusiness.Url + "/",
        ["logo"] = new Dictionary<string, object>
        {
            ["@type"] = "ImageObject",
            ["url"] = SiteBusiness.Absolute(SiteBusiness.LogoPath),
            ["width"] = SiteBusiness.LogoWidth,
            ["height"] = SiteBusiness.LogoHeight
        },
        ["image"] = SiteBusiness.Absolute(SiteBusiness.OgImagePath),
        ["description"] = "Software development company in Belagavi (Belgaum), Karnataka building custom software, ERP, CRM, websites, Android apps, AI automation and IoT systems.",
        ["email"] = SiteBusiness.Email,
        ["telephone"] = SiteBusiness.PhoneE164,
        ["priceRange"] = SiteBusiness.PriceRange,
        ["currenciesAccepted"] = "INR",
        ["address"] = new Dictionary<string, object>
        {
            ["@type"] = "PostalAddress",
            ["streetAddress"] = SiteBusiness.Street,
            ["addressLocality"] = SiteBusiness.City,
            ["addressRegion"] = SiteBusiness.Region,
            ["postalCode"] = SiteBusiness.PostalCode,
            ["addressCountry"] = SiteBusiness.Country
        },
        ["areaServed"] = SiteBusiness.AreasServed
            .Select(area => (object)new Dictionary<string, object>
            {
                ["@type"] = area.Type,
                ["name"] = area.Name
            }).ToList(),
        ["openingHoursSpecification"] = new Dictionary<string, object>
        {
            ["@type"] = "OpeningHoursSpecification",
            ["dayOfWeek"] = SiteBusiness.OpeningDays,
            ["opens"] = SiteBusiness.OpensAt,
            ["closes"] = SiteBusiness.ClosesAt
        },
        ["contactPoint"] = new Dictionary<string, object>
        {
            ["@type"] = "ContactPoint",
            ["telephone"] = SiteBusiness.PhoneE164,
            ["email"] = SiteBusiness.Email,
            ["contactType"] = "sales",
            ["areaServed"] = "IN",
            ["availableLanguage"] = new[] { "en", "kn", "hi" }
        },
        ["sameAs"] = SiteBusiness.SameAs,
        ["knowsAbout"] = new[]
        {
            "Custom software development",
            "ERP software",
            "CRM software",
            "Website development",
            "Android app development",
            "AI automation",
            "IoT development",
            "Billing and inventory software"
        }
    };

    private static Dictionary<string, object> WebSite() => new()
    {
        ["@type"] = "WebSite",
        ["@id"] = SiteBusiness.Url + "/#website",
        ["url"] = SiteBusiness.Url + "/",
        ["name"] = SiteBusiness.Name,
        ["inLanguage"] = "en-IN",
        ["publisher"] = new Dictionary<string, object> { ["@id"] = SiteBusiness.Url + "/#organization" }
    };

    private static Dictionary<string, object> WebPage(PageSeo seo)
    {
        var node = new Dictionary<string, object>
        {
            ["@type"] = seo.IsHome ? "WebPage" : "WebPage",
            ["@id"] = seo.CanonicalUrl + "#webpage",
            ["url"] = seo.CanonicalUrl,
            ["name"] = seo.Title,
            ["description"] = seo.Description,
            ["isPartOf"] = new Dictionary<string, object> { ["@id"] = SiteBusiness.Url + "/#website" },
            ["about"] = new Dictionary<string, object> { ["@id"] = SiteBusiness.Url + "/#organization" },
            ["inLanguage"] = "en-IN"
        };

        if (seo.IsHome)
            node["@type"] = "WebPage";

        if (seo.Breadcrumbs.Count > 0)
            node["breadcrumb"] = new Dictionary<string, object> { ["@id"] = seo.CanonicalUrl + "#breadcrumb" };

        if (seo.Article is not null)
            node["primaryImageOfPage"] = new Dictionary<string, object>
            {
                ["@type"] = "ImageObject",
                ["url"] = SiteBusiness.Absolute(SiteBusiness.OgImagePath)
            };

        return node;
    }

    private static Dictionary<string, object> Breadcrumbs(PageSeo seo)
    {
        var items = new List<object>
        {
            new Dictionary<string, object>
            {
                ["@type"] = "ListItem",
                ["position"] = 1,
                ["name"] = "Home",
                ["item"] = SiteBusiness.Url + "/"
            }
        };

        var position = 2;
        foreach (var crumb in seo.Breadcrumbs)
        {
            items.Add(new Dictionary<string, object>
            {
                ["@type"] = "ListItem",
                ["position"] = position++,
                ["name"] = crumb.Name,
                ["item"] = SiteBusiness.Absolute(crumb.Path)
            });
        }

        return new Dictionary<string, object>
        {
            ["@type"] = "BreadcrumbList",
            ["@id"] = seo.CanonicalUrl + "#breadcrumb",
            ["itemListElement"] = items
        };
    }

    private static Dictionary<string, object> Service(PageSeo seo) => new()
    {
        ["@type"] = "Service",
        ["@id"] = seo.CanonicalUrl + "#service",
        ["name"] = seo.Service!.Name,
        ["serviceType"] = seo.Service.ServiceType,
        ["description"] = seo.Service.Description,
        ["url"] = seo.CanonicalUrl,
        ["provider"] = new Dictionary<string, object> { ["@id"] = SiteBusiness.Url + "/#organization" },
        ["areaServed"] = SiteBusiness.AreasServed
            .Select(area => (object)new Dictionary<string, object>
            {
                ["@type"] = area.Type,
                ["name"] = area.Name
            }).ToList()
    };

    private static Dictionary<string, object> FaqPage(PageSeo seo) => new()
    {
        ["@type"] = "FAQPage",
        ["@id"] = seo.CanonicalUrl + "#faq",
        ["isPartOf"] = new Dictionary<string, object> { ["@id"] = seo.CanonicalUrl + "#webpage" },
        ["mainEntity"] = FaqQuestions(seo.Faqs)
    };

    private static Dictionary<string, object> Article(PageSeo seo) => new()
    {
        ["@type"] = "BlogPosting",
        ["@id"] = seo.CanonicalUrl + "#article",
        ["headline"] = seo.Article!.Headline,
        ["description"] = seo.Description,
        ["datePublished"] = seo.Article.DatePublished,
        ["dateModified"] = seo.Article.DateModified,
        ["inLanguage"] = "en-IN",
        ["author"] = new Dictionary<string, object> { ["@id"] = SiteBusiness.Url + "/#organization" },
        ["publisher"] = new Dictionary<string, object> { ["@id"] = SiteBusiness.Url + "/#organization" },
        ["mainEntityOfPage"] = new Dictionary<string, object> { ["@id"] = seo.CanonicalUrl + "#webpage" },
        ["image"] = SiteBusiness.Absolute(SiteBusiness.OgImagePath)
    };
}
