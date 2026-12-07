using MedRepTracking.API.Extensions;
using MedRepTracking.API.Middleware;
using MedRepTracking.Core;
using MedRepTracking.Infrastructure;
using MedRepTracking.Infrastructure.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// Kestrel adds a Server header by default. Suppress it where Kestrel serves the request; the
// security-headers middleware also removes application-added technology disclosure headers.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration, builder.Environment)
    .AddPresentation(builder.Configuration, builder.Environment);

var app = builder.Build();

// Applies migrations when DatabaseStartup:ApplyMigrationsOnStartup is enabled, then runs the
// idempotent seeders once the schema is up to date. Never takes the API down when the
// database is unreachable or not yet migrated.
await app.Services.BootstrapDatabaseAsync();

// Applied before the exception handler so error responses receive the same hardening headers.
app.UseSecurityHeaders();

app.UseExceptionHandler();

// The SPA talks to the API over plain HTTP in development (http://localhost:5048). The dev
// launch profile also exposes HTTPS on 7081, so redirecting would bounce every authorized
// request to a different origin — and clients drop the Authorization header on that hop,
// which turns perfectly valid JWTs into 401s. Only redirect outside development.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRequestLocalization();

app.UseStaticFiles();
app.UseRouting();

// Must run after UseRouting and before UseAuthentication/UseAuthorization so that
// preflight (OPTIONS) requests are answered with the access-control headers.
app.UseCors("Api");

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program { }