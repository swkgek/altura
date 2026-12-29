using Altura.Web.Data;
using Altura.Web.Models;
using Altura.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Database (SQL Server via EF Core).
// Connection string resolution order (ASP.NET Core configuration):
//   appsettings.json  <  appsettings.{Environment}.json  <  User Secrets  <  environment variables
//   - Development: LocalDB string lives in appsettings.Development.json (no secret).
//   - Production : supply via environment variable or secret store. NEVER commit it.
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found. " +
        "Set it in appsettings.Development.json (dev) or via an environment variable / user-secrets (prod).");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity foundations (secure admin now; customer accounts later).
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddRazorPages();

// Contact-form email. Delivery is swappable via Email:DeliveryMethod ("File" | "Smtp" | "Disabled")
// so a production provider (SMTP relay or Microsoft Graph) can be integrated later WITHOUT changing
// the form. Any SMTP password comes from user-secrets / environment variables — never committed.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection(EmailSettings.SectionName));

var emailDelivery = builder.Configuration.GetValue<string>($"{EmailSettings.SectionName}:DeliveryMethod");
if (string.Equals(emailDelivery, "Smtp", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddTransient<IMailDelivery, SmtpMailDelivery>();
}
else if (string.Equals(emailDelivery, "File", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddTransient<IMailDelivery, FileMailDelivery>();
}
else
{
    // "Disabled" / unset: send nothing. The contact page detects this via
    // EmailSettings.IsDeliveryEnabled and shows an alternative contact method.
    builder.Services.AddTransient<IMailDelivery, NullMailDelivery>();
}

builder.Services.AddTransient<IEnquiryMailer, EnquiryMailer>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// HTTP request pipeline + security foundations.
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    // Developer exception page is enabled automatically in Development.
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
