using Altura.Web.Data;
using Altura.Web.Models;
using Altura.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using System.IO.Compression;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Don't advertise the server software. Under IIS in-process hosting (the production setup) the
// "Server" header is IIS's own and this has no effect — that one is removed in the hosting panel
// (see docs/TASK5-launch-handover.md) because the web.config switch for it is usually locked on
// shared hosting. This line covers the Kestrel-direct case, so the header never reappears if the
// hosting model ever changes.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// ---------------------------------------------------------------------------
// Optional database + Identity — feature flag "Features:Database".
//
// The public website and the contact form require NO database. When the flag is
// FALSE (the production default) EF Core, SQL Server and ASP.NET Core Identity are
// not registered, no connection string is required to start, and the admin / Identity
// endpoints are blocked by the request guard below. Set it TRUE (the Development
// default) to work on the retained admin / Identity scaffolding.
//
// The EF Core / Identity packages, DbContext, migration and Admin area are all kept
// in the solution for future development — they are simply not wired up when disabled.
// ---------------------------------------------------------------------------
var databaseEnabled = builder.Configuration.GetValue<bool>("Features:Database");

if (databaseEnabled)
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Connection string 'DefaultConnection' is required when Features:Database is true. " +
            "Set it in appsettings.Development.json (dev) or via an environment variable / user-secrets (prod).");

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));

    builder.Services
        .AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>();
}

// Rate limiting for the contact form: a per-IP, POST-only cap on contact-form submissions.
//
// The policy is PER CLIENT IP and only throttles POST (the actual form submission); GET requests
// that merely render the page are never limited, so browsing the page stays unrestricted. The
// client is identified by the connection's remote IP address — deliberately NOT the
// X-Forwarded-For / Forwarded headers, which a caller can spoof to dodge the limit or to lock out
// another visitor. Under IIS in-process hosting (SmarterASP.NET) the connection remote IP is the
// real client address, so this is both accurate and tamper-resistant.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // A GLOBAL limiter that runs on every request and decides per request what to do. It throttles
    // ONLY POST submissions to the contact page, keyed by client IP. Everything else is unlimited:
    // every GET (so browsing stays unrestricted), any POST to another page, and the POST that
    // UseStatusCodePagesWithReExecute replays to "/Error" after a 4xx — none of which should spend
    // the contact-form budget. A global limiter is used in preference to an endpoint policy because
    // it runs reliably for every request without depending on Razor Pages endpoint-metadata plumbing.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        if (!HttpMethods.IsPost(httpContext.Request.Method) ||
            !httpContext.Request.Path.StartsWithSegments("/contact", StringComparison.OrdinalIgnoreCase))
        {
            return RateLimitPartition.GetNoLimiter("no-limit");
        }

        // One fixed-window partition per client IP, so a single abusive client can't exhaust a
        // shared budget and lock everyone else out.
        var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,                    // submissions...
            Window = TimeSpan.FromMinutes(1),   // ...per minute, per IP
            QueueLimit = 0,                     // excess is rejected immediately (429), never queued
        });
    });
});

builder.Services.AddRazorPages();

// Response compression. The template ships ~710 KB of CSS and ~670 KB of JS on every page, none of
// which was being compressed, so this is the single biggest non-image win available.
//
// EnableForHttps is deliberately ON. The usual caution is the BREACH attack, which needs (a) a
// secret in the response, (b) attacker-controlled input reflected into that same response and
// (c) observable response sizes. The only secret served here is the contact form's anti-forgery
// token, and the page that carries it (GET /contact) reflects no caller-supplied input — the form
// POST redirects before re-rendering (Post-Redirect-Get). There is no authenticated session and no
// state-changing action beyond sending a rate-limited enquiry email, so condition (b) does not hold.
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
    {
        "application/xml",            // sitemap.xml
        "application/manifest+json",  // site.webmanifest
        "image/svg+xml",              // the Altura logo marks
        "application/ld+json",
    });
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Optimal);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Optimal);

// SEO / indexing. Canonical URLs and the indexing decision are centralised here so they are
// config-driven (production domain + a launch switch) and never derived from untrusted request headers.
builder.Services.Configure<SeoOptions>(builder.Configuration.GetSection(SeoOptions.SectionName));
builder.Services.AddSingleton<ISeoService, SeoService>();

// Contact-form email. Delivery is swappable via Email:DeliveryMethod ("File" | "Smtp" | "Graph" |
// "Disabled") so the provider can change WITHOUT touching the form. Secrets (the SMTP password and
// the Graph client secret) come from user-secrets / environment variables — never committed.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection(EmailSettings.SectionName));

var emailDelivery = builder.Configuration.GetValue<string>($"{EmailSettings.SectionName}:DeliveryMethod");
if (string.Equals(emailDelivery, "Smtp", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddTransient<IMailDelivery, SmtpMailDelivery>();
}
else if (string.Equals(emailDelivery, "Graph", StringComparison.OrdinalIgnoreCase))
{
    // Microsoft Graph (app-only / client credentials, mailbox-scoped). Credentials are read from
    // configuration and the Graph client is built lazily at send time.
    builder.Services.AddTransient<IMailDelivery, GraphMailDelivery>();
}
else if (string.Equals(emailDelivery, "File", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddTransient<IMailDelivery, FileMailDelivery>();
}
else
{
    // "Disabled" / unset (the production default): send nothing. The contact page detects this
    // via EmailSettings.IsDeliveryEnabled and shows an alternative contact method.
    builder.Services.AddTransient<IMailDelivery, NullMailDelivery>();
}

builder.Services.AddTransient<IEnquiryMailer, EnquiryMailer>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// HTTP request pipeline.
// ---------------------------------------------------------------------------

// Indexing control (every environment, every response). Until launch — and always on non-production
// environments or the temporary hosting domain — emit "X-Robots-Tag: noindex, nofollow" so the site
// cannot be indexed even for responses that carry no robots <meta> (static assets, redirects, errors).
// This deliberately does NOT rely on robots.txt alone. The decision is centralised in ISeoService and
// is driven by config (Seo:AllowIndexing + Seo:IndexableHosts), never by untrusted request headers.
app.Use(async (context, next) =>
{
    var seo = context.RequestServices.GetRequiredService<ISeoService>();
    if (!seo.IsIndexingEnabled(context))
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
    }

    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error");
    app.UseHsts();

    // Security headers (production). The Content-Security-Policy intentionally allows the
    // template's inline styles/scripts, Google Fonts and the Google Maps embed; it can be
    // tightened if those third parties are removed/self-hosted.
    app.Use(async (context, next) =>
    {
        var headers = context.Response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "SAMEORIGIN";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
        headers["Content-Security-Policy"] =
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline'; " +
            "style-src 'self' 'unsafe-inline'; " +
            "font-src 'self' data:; " +
            "img-src 'self' data: https:; " +
            "frame-src 'none'; " +
            "connect-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'self'";
        await next();
    });
}

app.UseHttpsRedirection();

// Must run before UseStaticFiles so the template's CSS/JS are compressed too.
app.UseResponseCompression();

// Static assets with explicit caching. Nothing under wwwroot was sending Cache-Control at all, so
// every repeat visit re-downloaded the whole template. Files requested with the cache-busting
// version query that asp-append-version adds (the Altura CSS/JS) can be cached indefinitely because
// the URL changes whenever the file does; everything else (vendor bundles, images, fonts) gets a
// one-week cache so an asset swap is picked up quickly. Development is left uncached so edits show
// up immediately.
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (app.Environment.IsDevelopment())
        {
            return;
        }

        var fingerprinted = ctx.Context.Request.Query.ContainsKey("v");
        ctx.Context.Response.Headers[HeaderNames.CacheControl] = fingerprinted
            ? "public,max-age=31536000,immutable"
            : "public,max-age=604800";
    }
});

// Guard: keep unfinished template pages out of the public site (always), and block the
// admin / Identity surface whenever the database is disabled. Returns 404 so the content
// is not publicly accessible while the page files are retained for future development.
var blockedPaths = builder.Configuration.GetSection("Site:BlockedPaths").Get<string[]>() ?? Array.Empty<string>();
app.Use(async (context, next) =>
{
    var path = context.Request.Path;

    var blocked = blockedPaths.Any(p =>
        !string.IsNullOrWhiteSpace(p) && path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));

    if (!databaseEnabled &&
        (path.StartsWithSegments("/Admin", StringComparison.OrdinalIgnoreCase) ||
         path.StartsWithSegments("/Identity", StringComparison.OrdinalIgnoreCase)))
    {
        blocked = true;
    }

    if (blocked)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    await next();
});

app.UseRouting();

app.UseRateLimiter();

if (databaseEnabled)
{
    app.UseAuthentication();
    app.UseAuthorization();
}

app.MapRazorPages();

// Dynamic, config-driven robots.txt + sitemap.xml (see SeoEndpoints). Kept out of the blocked-path
// guard above because neither path matches a blocked segment.
app.MapSeoEndpoints();

app.Run();
