using Altura.Web.Data;
using Altura.Web.Models;
using Altura.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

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
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
            "font-src 'self' https://fonts.gstatic.com data:; " +
            "img-src 'self' data: https:; " +
            "frame-src https://www.google.com https://maps.google.com; " +
            "connect-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'self'";
        await next();
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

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

app.Run();
