namespace Website.Seo;

/// <summary>
/// Single source of truth for the business name, address, phone and links.
/// Every page, footer and structured-data block reads from here so NAP data cannot drift.
/// </summary>
public static class SiteBusiness
{
    public const string Name = "CodeMind Software Solutions";
    public const string Url = "https://codemindsoftware.com";

    public const string Email = "contact@codemindsoftware.com";
    public const string PhoneE164 = "+918746084638";
    public const string PhoneDisplay = "+91 87460 84638";
    public const string WhatsAppNumber = "918746084638";
    public const string WhatsAppLink = "https://wa.me/918746084638";

    public const string Street = "Gandhi Nagar";
    public const string City = "Belagavi";
    public const string CityAlias = "Belgaum";
    public const string Region = "Karnataka";
    public const string PostalCode = "590016";
    public const string Country = "IN";
    public const string Locality = "Belagavi (Belgaum), Karnataka";

    public const string LogoPath = "/Image/CompanyLogo.png";
    public const int LogoWidth = 500;
    public const int LogoHeight = 500;

    public const string OgImagePath = LogoPath;
    public const int OgImageWidth = LogoWidth;
    public const int OgImageHeight = LogoHeight;
    public const string OgImageAlt = "CodeMind Software Solutions logo";

    public const string PriceRange = "₹₹";

    public static string Absolute(string path) =>
        string.IsNullOrEmpty(path) || path == "/" ? Url + "/" : Url + path.TrimEnd('/');

    /// <summary>Public profiles used as schema.org sameAs. Verified 2026-12-11.</summary>
    public static readonly string[] SameAs =
    {
        "https://www.linkedin.com/company/codemind-software-solutions",
        "https://www.instagram.com/codemindsoftwaresolutions"
    };

    /// <summary>Cities and regions the team serves. Belgaum is the former name of Belagavi.</summary>
    public static readonly (string Name, string Type)[] AreasServed =
    {
        ("Belagavi", "City"),
        ("Belgaum", "City"),
        ("Hubballi", "City"),
        ("Dharwad", "City"),
        ("Gokak", "City"),
        ("Bailhongal", "City"),
        ("Athani", "City"),
        ("Nipani", "City"),
        ("Karnataka", "AdministrativeArea"),
        ("India", "Country")
    };

    public static readonly string[] OpeningDays =
    {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
    };

    public const string OpensAt = "09:00";
    public const string ClosesAt = "18:00";
}
