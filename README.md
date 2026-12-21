# Altura Risk &amp; Compliance — Website

An **ASP.NET Core (.NET 10) Razor Pages** application built from the original Altura static
HTML template. The existing design, styling, animations and responsive behaviour are
preserved; the project adds a maintainable C# foundation (Entity Framework Core + SQL Server,
ASP.NET Core Identity) ready to grow into database-driven content, enquiries, an admin area
and a future customer portal.

> This migration lives on the branch `feature/aspnetcore-razor-migration`. The original
> static template is preserved in `altura-html-files/` for reference until the migration is
> reviewed and merged.

## Technology

- ASP.NET Core Razor Pages, target framework **net10.0** (.NET 10 LTS), C#.
- Entity Framework Core 10 + **SQL Server** (LocalDB for development).
- ASP.NET Core Identity (authentication/authorisation foundation).
- The original Bootstrap 5, jQuery, HTML, CSS and vendor libraries (served from `wwwroot/assets`).

## Prerequisites

- **.NET SDK 10 or newer.** The project targets `net10.0`; it also builds with the .NET 11
  SDK (the .NET 10 runtime must be installed, which it is on the development machine).
- **Visual Studio 2022 (17.12+) or Visual Studio 2026** (any edition), or VS Code / CLI.
- **SQL Server LocalDB** (installed with Visual Studio's "ASP.NET and web development" workload;
  instance `MSSQLLocalDB`). SQL Server Express also works — just change the connection string.

## Open and run in Visual Studio

1. Open **`Altura.sln`**.
2. Set **`Altura.Web`** as the startup project (it is the only project).
3. Press **F5** (the `https` profile). The site opens at `https://localhost:7142`.
   - On first run, accept the prompt to trust the ASP.NET Core HTTPS development certificate.

## Run from the command line

```bash
# from the repository root
dotnet run --project src/Altura.Web            # https://localhost:7142 and http://localhost:5109
# or with live reload while developing:
dotnet watch --project src/Altura.Web
```

## Database setup (local)

The development connection string points at LocalDB and is stored in
`src/Altura.Web/appsettings.Development.json` (no credentials — it uses Windows integrated
security). The database is created by applying EF Core migrations:

```bash
# EF Core tools are pinned as a local tool (.config/dotnet-tools.json)
dotnet tool restore
dotnet ef database update --project src/Altura.Web
```

This creates the `AlturaDb` database with the ASP.NET Core Identity tables. Running the app
with Visual Studio also works once this has been done. To add schema later:

```bash
dotnet ef migrations add <Name> --project src/Altura.Web --output-dir Data/Migrations
dotnet ef database update --project src/Altura.Web
```

## Secrets &amp; configuration

- **Never commit** connection strings with credentials, passwords or API keys.
- **Development:** the LocalDB string contains no secret, so it lives in
  `appsettings.Development.json`. For any real dev secret use **User Secrets**:
  ```bash
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<value>" --project src/Altura.Web
  ```
- **Production:** provide `ConnectionStrings:DefaultConnection` and any secrets via
  **environment variables** or a secret store (e.g. Azure Key Vault). `appsettings.Production.json`
  deliberately contains no connection string.

## Project structure

```
Altura.sln
src/Altura.Web/
├─ Program.cs                      app startup: EF Core, Identity, HTTPS, routing
├─ appsettings*.json               base / Development / Production configuration
├─ Pages/                          Razor Pages (one per original HTML page)
│  ├─ Shared/_Layout.cshtml        shared <head> + script bundle
│  ├─ Shared/_Header.cshtml        shared site header / primary navigation (partial)
│  ├─ Shared/_Footer.cshtml        shared site footer (partial)
│  └─ Shared/_LoginPartial.cshtml  Identity login/logout links
├─ Areas/Admin/Pages/              secured admin area (foundation, [Authorize])
├─ Areas/Portal/                   reserved for the future customer portal
├─ Data/ApplicationDbContext.cs    EF Core context (Identity + future entities)
├─ Data/Migrations/                EF Core migrations
├─ Models/ApplicationUser.cs       Identity user
├─ Services/                       reserved for business services / integrations
└─ wwwroot/assets/                 the template's CSS, JS, images, fonts, vendor libraries
```

## Publishing

```bash
dotnet publish src/Altura.Web -c Release -o ./publish
```

Deploy the contents of `./publish` to any ASP.NET Core-capable host, and set the production
`ConnectionStrings:DefaultConnection` (and `ASPNETCORE_ENVIRONMENT=Production`) on the host.

## Future hosting requirements

- A host that runs **ASP.NET Core (.NET 10)** — e.g. Azure App Service (Windows or Linux),
  a Linux container, or any provider with .NET 10 support.
- A **SQL Server** database reachable from the host (e.g. Azure SQL Database). Apply migrations
  as part of deployment.
- HTTPS/TLS (most platforms provide managed certificates). Keep the existing Microsoft 365
  **email DNS records** intact when pointing the domain at the web host.

## Original template (preserved)

`altura-html-files/` (the original static site) and the Node `http-server` preview
(`package.json`) remain for reference and comparison during review. They are **not** part of
the ASP.NET Core application and can be removed once this migration is approved and merged.
See `DEPENDENCIES.md` and `ALTURA_TECHNICAL_AUDIT.md` for background.
