namespace Website.Seo;

/// <summary>
/// Metadata for the pages that are rendered by hand-written views (home and privacy).
/// Catalog-driven pages build their own <see cref="PageSeo"/> in their controller.
/// </summary>
public static class SeoPages
{
    public static PageSeo Home => new()
    {
        Title = "Software Company in Belgaum | CodeMind Software Solutions",
        Description = "CodeMind is a software development company in Belgaum (Belagavi), offering custom ERP, websites, mobile apps, AI solutions and business automation.",
        Path = "/",
        IsHome = true,
        Section = "home"
    };

    public static PageSeo Privacy => new()
    {
        Title = "Privacy Policy | CodeMind Software Solutions",
        Description = "How CodeMind Software Solutions collects, uses and protects the information you share through this website, including contact and enquiry details.",
        Path = "/Home/Privacy",
        Breadcrumbs = new[] { new Crumb("Privacy policy", "/Home/Privacy") },
        Section = "privacy"
    };
}
