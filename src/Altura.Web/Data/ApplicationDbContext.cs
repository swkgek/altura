using Altura.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Altura.Web.Data;

/// <summary>
/// Entity Framework Core database context, including ASP.NET Core Identity tables.
/// Add <c>DbSet&lt;T&gt;</c> properties here for business entities in later phases
/// (e.g. Enquiries, QuoteRequests, Services, NewsArticles, CaseStudies, Testimonials,
/// TeamProfiles, Documents, AuditLogs), then add an EF Core migration.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}
