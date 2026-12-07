namespace MedRepTracking.API.Middleware;

/// <summary>
/// Applies browser-facing HTTP security response headers to every response produced by the API.
/// The middleware is intentionally limited to response hardening; it does not read or alter
/// authentication, authorization, CORS, rate limiting, forwarded headers, or request processing.
/// </summary>
public sealed class SecurityHeadersMiddleware
{
    public const string ApiContentSecurityPolicy =
        "default-src 'none'; base-uri 'none'; object-src 'none'; frame-ancestors 'none'; form-action 'none'";

    public const string PermissionsPolicy =
        "accelerometer=(), camera=(), geolocation=(self), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";

    // The API is intentionally consumed cross-origin by the Vercel SPA (different site).
    // same-origin/same-site would block legitimate frontend API and profile-image reads.
    public const string CrossOriginResourcePolicy = "cross-origin";

    // API responses are not top-level browsing contexts; this is set explicitly for coverage.
    public const string CrossOriginOpenerPolicy = "same-origin";

    // Explicit default. require-corp is NOT safe here without full cross-origin resource/CORP
    // audit and would add no protection for a JSON API consumed cross-origin by the SPA.
    public const string CrossOriginEmbedderPolicy = "unsafe-none";

    private static readonly string[] SuppressedHeaders =
    [
        "Server",
        "X-Powered-By",
        "X-AspNet-Version",
        "X-AspNetMvc-Version",
    ];

    private readonly RequestDelegate _next;
    private readonly bool _isDevelopment;

    public SecurityHeadersMiddleware(RequestDelegate next, IWebHostEnvironment environment)
    {
        _next = next;
        _isDevelopment = environment.IsDevelopment();
    }

    public Task InvokeAsync(HttpContext context)
    {
        ApplyHeaders(context);
        context.Response.OnStarting(ApplyHeadersOnStarting, context);
        return _next(context);
    }

    private Task ApplyHeadersOnStarting(object state)
    {
        ApplyHeaders((HttpContext)state);
        return Task.CompletedTask;
    }

    private void ApplyHeaders(HttpContext context)
    {
        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = PermissionsPolicy;
        headers["Cross-Origin-Opener-Policy"] = CrossOriginOpenerPolicy;
        // Explicitly cross-origin: the SPA on vercel.app must be able to read API responses and
        // load profile images served from /Uploads. same-origin/same-site would break that.
        headers["Cross-Origin-Resource-Policy"] = CrossOriginResourcePolicy;
        headers["Cross-Origin-Embedder-Policy"] = CrossOriginEmbedderPolicy;

        // Swagger UI is a development-only browser document that needs its own script/style
        // sources. Production API responses receive a restrictive policy.
        if (!context.Request.Path.StartsWithSegments("/swagger"))
        {
            headers["Content-Security-Policy"] = ApiContentSecurityPolicy;
        }

        if (!_isDevelopment)
        {
            headers["Strict-Transport-Security"] = "max-age=31536000";
        }

        foreach (var header in SuppressedHeaders)
        {
            headers.Remove(header);
        }
    }
}

public static class SecurityHeadersApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        => app.UseMiddleware<SecurityHeadersMiddleware>();
}
