using Microsoft.AspNetCore.Http;

namespace Altura.Web.Services;

/// <summary>
/// Builds per-request SEO metadata (title, description, canonical URL, robots directive and social
/// tags) and decides whether the current request may be indexed. All absolute URLs are derived from
/// the configured production base URL — never from untrusted request headers.
/// </summary>
public interface ISeoService
{
    /// <summary>Builds the SEO view-model for the current request from optional per-page values.</summary>
    PageSeo BuildForCurrentRequest(HttpContext context, string? title, string? description,
        string? imagePath = null, string? ogType = null);

    /// <summary>
    /// True only when public indexing is permitted: the master switch is on, the app is running in the
    /// Production environment, and the request host is a recognised public (production) host.
    /// </summary>
    bool IsIndexingEnabled(HttpContext context);

    /// <summary>Combines the configured production base URL with a site-relative path into an absolute URL.</summary>
    string AbsoluteUrl(string relativePath);
}

/// <summary>Immutable per-request SEO values consumed by the layout's &lt;head&gt;.</summary>
public sealed class PageSeo
{
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public string CanonicalUrl { get; init; } = "";
    public string Robots { get; init; } = "noindex, nofollow";
    public string OgType { get; init; } = "website";
    public string OgUrl { get; init; } = "";
    public string ImageUrl { get; init; } = "";
    public string SiteName { get; init; } = "";

    /// <summary>
    /// Pre-serialised Schema.org JSON-LD (Organization + WebSite) for the document head. Built from
    /// confirmed organisation facts only; emitted inside a &lt;script type="application/ld+json"&gt; block.
    /// </summary>
    public string StructuredDataJson { get; init; } = "";
}
