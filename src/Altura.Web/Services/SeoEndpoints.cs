using System.Text;
using System.Xml.Linq;

namespace Altura.Web.Services;

/// <summary>
/// Maps the dynamic <c>/robots.txt</c> and <c>/sitemap.xml</c> endpoints.
///
/// Both are generated at request time from <see cref="ISeoService"/> so they are config-driven and
/// consistent with the rest of the SEO story:
/// <list type="bullet">
/// <item>robots.txt disallows everything until the site is both launched (Seo:AllowIndexing) and being
/// served from a recognised production host — so the temporary hosting domain and any dev/staging
/// environment are never opened to crawlers, and the sitemap is only advertised once indexing is live.</item>
/// <item>sitemap.xml always lists the canonical <em>production</em> URLs (built from Seo:ProductionBaseUrl,
/// never the request host) for the public pages only — blocked/placeholder pages and the error page are
/// excluded.</item>
/// </list>
/// </summary>
public static class SeoEndpoints
{
    /// <summary>
    /// Canonical, indexable public routes (site-relative, lower-case, no trailing slash — matching the
    /// canonical form produced by <see cref="SeoService"/>). Blocked/placeholder pages and /Error are
    /// deliberately excluded. Keep in step with the public Razor Pages and Site:BlockedPaths.
    /// </summary>
    private static readonly string[] PublicRoutes =
    {
        "/",
        "/about",
        "/services-1",
        "/faq",
        "/contact",
        "/privacy",
        "/cookies",
        "/articles/fire-risk-assessments",
        "/articles/legal-compliance",
        "/articles/outsourcing",
    };

    public static IEndpointRouteBuilder MapSeoEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/robots.txt", (HttpContext ctx, ISeoService seo) =>
        {
            var sb = new StringBuilder();
            sb.Append("User-agent: *\n");

            if (seo.IsIndexingEnabled(ctx))
            {
                // Launched on a production host: allow everything and advertise the sitemap.
                sb.Append("Allow: /\n");
                sb.Append("Sitemap: ").Append(seo.AbsoluteUrl("/sitemap.xml")).Append('\n');
            }
            else
            {
                // Pre-launch, non-production environment, or the temporary hosting domain: keep the whole
                // site out of search indexes. The sitemap is intentionally NOT advertised here.
                sb.Append("Disallow: /\n");
            }

            return Results.Text(sb.ToString(), "text/plain; charset=utf-8");
        });

        endpoints.MapGet("/sitemap.xml", (ISeoService seo) =>
        {
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            var urlset = new XElement(ns + "urlset",
                PublicRoutes.Select(route =>
                    new XElement(ns + "url",
                        new XElement(ns + "loc", seo.AbsoluteUrl(route)))));

            var doc = new XDocument(new XDeclaration("1.0", "UTF-8", null), urlset);
            return Results.Text(doc.Declaration + "\n" + doc.ToString(SaveOptions.None),
                "application/xml; charset=utf-8");
        });

        return endpoints;
    }
}
