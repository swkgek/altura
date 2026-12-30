using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Altura.Web.Services;

/// <inheritdoc cref="ISeoService"/>
public sealed class SeoService : ISeoService
{
    private readonly SeoOptions _options;
    private readonly IWebHostEnvironment _env;

    // Site-wide structured data depends only on configuration, so build it once.
    private readonly string _structuredDataJson;

    public SeoService(IOptions<SeoOptions> options, IWebHostEnvironment env)
    {
        _options = options.Value;
        _env = env;
        _structuredDataJson = BuildStructuredData();
    }

    public bool IsIndexingEnabled(HttpContext context)
    {
        // Three independent gates, all required. The host check is deliberately an allow-list so the
        // temporary hosting domain is never indexed even if the master switch is turned on.
        if (!_options.AllowIndexing) return false;
        if (!_env.IsProduction()) return false;

        var host = context.Request.Host.Host;
        if (string.IsNullOrEmpty(host)) return false;

        return _options.IndexableHosts.Any(h => string.Equals(h, host, StringComparison.OrdinalIgnoreCase));
    }

    public string AbsoluteUrl(string relativePath)
    {
        var baseUrl = _options.ProductionBaseUrl.TrimEnd('/');
        if (string.IsNullOrEmpty(relativePath)) return baseUrl;
        return relativePath.StartsWith('/') ? baseUrl + relativePath : baseUrl + "/" + relativePath;
    }

    public PageSeo BuildForCurrentRequest(HttpContext context, string? title, string? description,
        string? imagePath = null, string? ogType = null)
    {
        // The canonical path is taken ONLY from the local request path (never the Host header) and
        // normalised so a page resolves to a single canonical URL (duplicate-content prevention).
        var path = context.Request.Path.HasValue ? context.Request.Path.Value! : "/";
        path = NormalisePath(path);

        var canonical = AbsoluteUrl(path);
        var desc = string.IsNullOrWhiteSpace(description) ? _options.DefaultDescription : description!.Trim();
        var img = AbsoluteUrl(string.IsNullOrWhiteSpace(imagePath) ? _options.DefaultImagePath : imagePath!);

        // Error / non-OK responses must never be marked indexable, even once the site goes live.
        var indexable = IsIndexingEnabled(context) && context.Response.StatusCode < 400;

        return new PageSeo
        {
            Title = string.IsNullOrWhiteSpace(title) ? _options.OrganisationShortName : title!.Trim(),
            Description = desc,
            CanonicalUrl = canonical,
            Robots = indexable ? "index, follow" : "noindex, nofollow",
            OgType = string.IsNullOrWhiteSpace(ogType) ? "website" : ogType!,
            OgUrl = canonical,
            ImageUrl = img,
            SiteName = _options.OrganisationShortName,
            StructuredDataJson = _structuredDataJson,
        };
    }

    /// <summary>
    /// Builds Schema.org JSON-LD (Organization + WebSite) from confirmed organisation facts only.
    /// No invented addresses, ratings, founding dates or prices. Serialised with System.Text.Json so
    /// all values are correctly escaped.
    /// </summary>
    private string BuildStructuredData()
    {
        var baseUrl = _options.ProductionBaseUrl.TrimEnd('/');
        var orgId = baseUrl + "/#organisation";
        var siteId = baseUrl + "/#website";
        var telephone = ToInternationalPhone(_options.ContactPhone);

        var organisation = new Dictionary<string, object?>
        {
            // Deliberately "Organization" and NOT "LocalBusiness": the only postal address Altura
            // has is its registered office, which is not a customer-facing location, and
            // LocalBusiness would invite search engines to present it as somewhere to visit.
            ["@type"] = "Organization",
            ["@id"] = orgId,
            ["name"] = _options.OrganisationName,
            ["legalName"] = _options.OrganisationName,
            ["url"] = baseUrl + "/",
            ["logo"] = AbsoluteUrl(_options.LogoPath),
            ["image"] = AbsoluteUrl(_options.LogoPath),
            ["description"] = _options.DefaultDescription,
            ["email"] = _options.ContactEmail,
            ["telephone"] = telephone,
            ["areaServed"] = _options.AreaServed,
            // Registered office, flagged as the statutory address via the PostalAddress name.
            ["address"] = new Dictionary<string, object?>
            {
                ["@type"] = "PostalAddress",
                ["name"] = "Registered office",
                ["streetAddress"] = _options.RegisteredOfficeStreet,
                ["addressLocality"] = _options.RegisteredOfficeLocality,
                ["postalCode"] = _options.RegisteredOfficePostalCode,
                ["addressCountry"] = _options.RegisteredOfficeCountryCode,
            },
            // Companies House number. Schema.org has no dedicated company-number property, so the
            // generic identifier/PropertyValue pattern is used rather than misusing vatID/taxID.
            ["identifier"] = new Dictionary<string, object?>
            {
                ["@type"] = "PropertyValue",
                ["name"] = "Companies House company number",
                ["value"] = _options.CompanyNumber,
            },
            ["sameAs"] = new[] { "https://www.linkedin.com/company/altura-risk-compliance/" },
            ["contactPoint"] = new Dictionary<string, object?>
            {
                ["@type"] = "ContactPoint",
                ["contactType"] = "customer service",
                ["telephone"] = telephone,
                ["email"] = _options.ContactEmail,
                ["areaServed"] = "GB",
                ["availableLanguage"] = "English",
            },
        };

        var website = new Dictionary<string, object?>
        {
            ["@type"] = "WebSite",
            ["@id"] = siteId,
            ["url"] = baseUrl + "/",
            ["name"] = _options.OrganisationShortName,
            ["inLanguage"] = "en-GB",
            ["publisher"] = new Dictionary<string, object?> { ["@id"] = orgId },
        };

        var graph = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[] { organisation, website },
        };

        // Default encoder escapes <, > and & to \uXXXX, so no value can ever break out of the
        // surrounding <script> element. The escapes are still valid JSON-LD.
        return JsonSerializer.Serialize(graph);
    }

    /// <summary>Converts a UK display number ("07753 412254") to international form ("+44 7753 412254").</summary>
    private static string ToInternationalPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return phone;
        var trimmed = phone.Trim();
        if (trimmed.StartsWith('0')) return "+44 " + trimmed[1..].TrimStart();
        return trimmed;
    }

    /// <summary>Lower-cases the path and strips a trailing slash (except the site root).</summary>
    private static string NormalisePath(string path)
    {
        if (string.IsNullOrEmpty(path)) return "/";
        if (path.Length > 1 && path.EndsWith('/')) path = path.TrimEnd('/');
        return path.ToLowerInvariant();
    }
}
