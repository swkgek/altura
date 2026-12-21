using Altura.Web.Data;
using Altura.Web.Models;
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
