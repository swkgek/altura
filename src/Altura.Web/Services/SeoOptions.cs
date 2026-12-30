namespace Altura.Web.Services;

/// <summary>
/// Site-wide SEO and search-indexing configuration, bound from the "Seo" configuration section.
///
/// Canonical URLs, Open Graph URLs and sitemap entries are ALWAYS built from
/// <see cref="ProductionBaseUrl"/> plus the local request path — never from the incoming
/// Host / X-Forwarded-* headers, which a caller can spoof. Public indexing is disabled by default
/// on every environment and is only enabled at launch via <see cref="AllowIndexing"/>, additionally
/// gated on the production environment and a recognised public host (see <see cref="IndexableHosts"/>)
/// so the temporary hosting domain and any dev/staging environment are never indexed.
/// </summary>
public class SeoOptions
{
    public const string SectionName = "Seo";

    /// <summary>
    /// The confirmed public production base URL (scheme + host, no trailing slash). Used to build
    /// every canonical URL, Open Graph URL and sitemap entry.
    /// </summary>
    public string ProductionBaseUrl { get; set; } = "https://www.alturarisk.co.uk";

    /// <summary>
    /// Master switch for public search-engine indexing. FALSE by default so the site stays out of
    /// the index until launch is explicitly approved. Flip to TRUE (in production configuration or an
    /// environment variable) at go-live. Even when TRUE, indexing is additionally gated on the
    /// production environment and <see cref="IndexableHosts"/>.
    /// </summary>
    public bool AllowIndexing { get; set; } = false;

    /// <summary>
    /// Hosts (lower-case, no scheme or port) permitted to serve indexable pages once
    /// <see cref="AllowIndexing"/> is true — i.e. the confirmed production domain(s). The temporary
    /// SmarterASP.NET host is deliberately NOT listed, so it is never indexed even after launch.
    /// </summary>
    public string[] IndexableHosts { get; set; } = Array.Empty<string>();

    /// <summary>Fallback meta description used when a page does not supply its own.</summary>
    public string DefaultDescription { get; set; } =
        "Altura Risk & Compliance — practical health, safety, risk and compliance consultancy for businesses in Yorkshire and across the UK.";

    /// <summary>Default Open Graph / social share image (site-relative path). Overridable per page.</summary>
    public string DefaultImagePath { get; set; } = "/assets/images/Layout/StockImages/ShakingHands.JPG";

    // --- Organisation facts used for structured data. Confirmed, non-invented values only. ---

    /// <summary>Registered company name.</summary>
    public string OrganisationName { get; set; } = "Altura Risk & Compliance Ltd";

    /// <summary>
    /// Companies House registration number. Verified against the public register
    /// (ALTURA RISK &amp; COMPLIANCE LTD, incorporated 21 December 2026, status Active).
    /// Required on the website by the Companies (Trading Disclosures) Regulations 2008.
    /// </summary>
    public string CompanyNumber { get; set; } = "17646513";

    /// <summary>Place of registration, as disclosed in the footer ("Registered in ...").</summary>
    public string Jurisdiction { get; set; } = "England and Wales";

    // --- Registered office. This is the statutory correspondence address, NOT a customer-facing
    // --- or visitor location, and is labelled as such wherever it appears. The Organization
    // --- structured data is deliberately left as schema.org/Organization (never LocalBusiness) so
    // --- search engines do not treat it as a place of business.

    public string RegisteredOfficeStreet { get; set; } = "33 Mayfair Mount";
    public string RegisteredOfficeLocality { get; set; } = "Leeds";
    public string RegisteredOfficePostalCode { get; set; } = "LS15 8GD";
    public string RegisteredOfficeCountry { get; set; } = "United Kingdom";

    /// <summary>ISO 3166-1 alpha-2 country code used for structured data.</summary>
    public string RegisteredOfficeCountryCode { get; set; } = "GB";

    /// <summary>The registered office rendered as a single line for the footer and the privacy policy.</summary>
    public string RegisteredOfficeOneLine =>
        string.Join(", ", new[]
        {
            RegisteredOfficeStreet, RegisteredOfficeLocality,
            RegisteredOfficePostalCode, RegisteredOfficeCountry,
        }.Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>Trading / display name used for the site name and social metadata.</summary>
    public string OrganisationShortName { get; set; } = "Altura Risk & Compliance";

    /// <summary>Public enquiry email address.</summary>
    public string ContactEmail { get; set; } = "enquiries@alturarisk.co.uk";

    /// <summary>Public contact telephone number (display format).</summary>
    public string ContactPhone { get; set; } = "07753 412254";

    /// <summary>Plain-English description of the geographic area served (no unsupported precision).</summary>
    public string AreaServed { get; set; } = "Yorkshire and the United Kingdom";

    /// <summary>Square raster logo (site-relative) used for Organisation structured data.</summary>
    public string LogoPath { get; set; } = "/assets/images/favicons/android-chrome-512x512.png";
}
