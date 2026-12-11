namespace Website.Seo;

public sealed record SolutionFeature(string Name, string Detail);

public sealed record SolutionStep(string Title, string Detail);

/// <summary>
/// A clearly labelled illustrative scenario. Not a client case study: no project details,
/// client names or measured results are claimed anywhere on these pages.
/// </summary>
public sealed record SolutionScenario(string Title, string Context, string Outcome);

public sealed record SolutionPage
{
    public required string Slug { get; init; }

    /// <summary>"service" or "industry" – decides the URL shape and the breadcrumb label.</summary>
    public required string Kind { get; init; }

    public required string Label { get; init; }
    public required string Eyebrow { get; init; }
    public required string H1 { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Summary { get; init; }
    public required string[] Highlights { get; init; }
    public required string Problems { get; init; }
    public required string[] ProblemItems { get; init; }
    public required string Solutions { get; init; }
    public required string[] SolutionItems { get; init; }
    public required SolutionFeature[] Features { get; init; }
    public required string[] Technologies { get; init; }
    public required SolutionStep[] Process { get; init; }
    public required string[] Benefits { get; init; }
    public required SolutionScenario[] Scenarios { get; init; }
    public required FaqItem[] Faqs { get; init; }
    public required string[] RelatedSlugs { get; init; }

    public string Path => Kind == "service" ? "/services/" + Slug : "/" + Slug;

    public string BreadcrumbLabel => Kind == "service" ? "Services" : "Industries";

    public string CtaHeading => Kind == "service"
        ? "Talk to a developer about your " + Label.ToLowerInvariant() + " project"
        : "Discuss " + Label.ToLowerInvariant() + " for your business";
}

public static class SolutionCatalog
{
    public static readonly SolutionPage[] Services = ServicesContent.All;

    public static readonly SolutionPage[] Industries = IndustriesContent.All;

    public static readonly SolutionPage[] All = Services.Concat(Industries).ToArray();

    public static SolutionPage? Find(string? slug) =>
        slug is null ? null : All.FirstOrDefault(page => string.Equals(page.Slug, slug, StringComparison.OrdinalIgnoreCase));

    public static SolutionPage? FindAny(string? slug) => Find(slug);

    public static IEnumerable<SolutionPage> Related(SolutionPage page) =>
        page.RelatedSlugs.Select(Find).Where(related => related is not null).Cast<SolutionPage>();
}
