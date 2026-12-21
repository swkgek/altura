using Microsoft.AspNetCore.Identity;

namespace Altura.Web.Models;

/// <summary>
/// Application user for ASP.NET Core Identity.
/// Extend with profile properties as the admin area and future customer portal are built
/// (e.g. FirstName, LastName, CompanyName, CustomerId).
/// </summary>
public class ApplicationUser : IdentityUser
{
}
