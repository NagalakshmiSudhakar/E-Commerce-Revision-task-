# Authentication configuration

The API requires a JWT issuer, audience, and a signing key of at least 32 UTF-8 bytes. Keep the key and bootstrap administrator password out of source control. Configure them with .NET user-secrets for local development or the hosting environment's secret store:

```powershell
dotnet user-secrets set "Jwt:Key" "<random-secret-of-at-least-32-bytes>" --project .\ECommerce.API.csproj
dotnet user-secrets set "Admin:Email" "admin@example.com" --project .\ECommerce.API.csproj
dotnet user-secrets set "Admin:Password" "<strong-bootstrap-password>" --project .\ECommerce.API.csproj
dotnet user-secrets set "Admin:Name" "Site Administrator" --project .\ECommerce.API.csproj
```

The issuer and audience are set in `appsettings.json`. Admin seeding is skipped unless all three `Admin:*` values are provided. Registration always creates a Customer account; the database role constraint and API authorization policies prevent self-registration as an administrator. Passwords are stored as ASP.NET Core Identity password hashes, never as plaintext. Run EF Core migrations before starting the API.
