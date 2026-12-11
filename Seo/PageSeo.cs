namespace Website.Seo;

public sealed record Crumb(string Name, string Path);

public sealed record FaqItem(string Question, string Answer);

public sealed record ServiceInfo(string Name, string ServiceType, string Description);

public sealed record ArticleInfo(string Headline, string DatePublished, string DateModified);

/// <summary>
/// Per-page SEO contract: one object per route, rendered by Views/Shared/_SeoHead.cshtml.
/// Keeping title, description, canonical, robots and structured data together makes it
/// impossible for a page to carry another page's metadata.
/// </summary>
public sealed class PageSeo
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Path { get; init; }

    public string Robots { get; init; } = "index, follow, max-image-preview:large, max-snippet:-1";

    /// <summary>og:type – "website" for pages, "article" for insights.</summary>
    public string OpenGraphType { get; init; } = "website";

    public IReadOnlyList<Crumb> Breadcrumbs { get; init; } = Array.Empty<Crumb>();

    public ServiceInfo? Service { get; init; }

    public IReadOnlyList<FaqItem> Faqs { get; init; } = Array.Empty<FaqItem>();

    public ArticleInfo? Article { get; init; }

    /// <summary>The body sections that carry the FAQ questions, for FAQPage parity.</summary>
    public string FaqAnchor { get; init; } = "/#faq";

    public bool IsHome { get; init; }

    /// <summary>Which primary navigation item is current, for aria-current.</summary>
    public string Section { get; init; } = "";

    public string CanonicalUrl => SiteBusiness.Absolute(Path);

    public string FullBreadcrumbList
    {
        get
        {
            var names = new List<string> { "Home" };
            names.AddRange(Breadcrumbs.Select(crumb => crumb.Name));
            return string.Join(" › ", names);
        }
    }
}
