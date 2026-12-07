namespace MedRepTracking.API.Extensions;

using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
using MedRepTracking.API.Middleware;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        // Bound the multipart reader as a whole; individual image handlers enforce the 5 MB image limit.
        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 10L * 1024 * 1024;
        });

        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddHealthChecks();

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<CorsOptions>(configuration.GetSection("Cors"));
        services.Configure<LocalizationOptions>(configuration.GetSection("Localization"));
        services.Configure<ClientOptions>(configuration.GetSection("Client"));
        services.Configure<RateLimitOptions>(configuration.GetSection("RateLimit"));

        AddLocalization(services, configuration);
        AddCors(services, configuration, environment);
        AddJwtAuthentication(services, configuration);
        AddAuthorization(services);
        AddRateLimiting(services, configuration);
        AddSwagger(services);

        services.AddHttpContextAccessor();

        return services;
    }

    private static void AddLocalization(IServiceCollection services, IConfiguration configuration)
    {
        services.AddLocalization();

        var localization = configuration.GetSection("Localization").Get<LocalizationOptions>() ?? new LocalizationOptions();

        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(localization.DefaultCulture);
            options.SupportedCultures = localization.SupportedCultures.Select(culture => new CultureInfo(culture)).ToList();
            options.SupportedUICultures = localization.SupportedCultures.Select(culture => new CultureInfo(culture)).ToList();
            options.ApplyCurrentCultureToResponseHeaders = true;
        });
    }

    private static void AddCors(IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var cors = configuration.GetSection("Cors").Get<CorsOptions>() ?? new CorsOptions();
        var allowedOrigins = cors.AllowedOrigins
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        services.AddCors(options =>
        {
            options.AddPolicy("Api", policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy
                        .WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                }
                else if (environment.IsDevelopment())
                {
                    // Development-only fallback to avoid blocking local tooling when origins are not configured.
                    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                }
                else
                {
                    throw new InvalidOperationException(
                        "Cors:AllowedOrigins must be configured with at least one origin outside Development.");
                }
            });
        });
    }

    private static void AddJwtAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();

        if (string.IsNullOrWhiteSpace(jwt.Secret) || Encoding.UTF8.GetByteCount(jwt.Secret) < 32)
        {
            throw new InvalidOperationException("Jwt:Secret must be configured with at least 32 bytes of key material.");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = jwt.ValidateIssuerSigningKey,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    ValidateIssuer = jwt.ValidateIssuer,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = jwt.ValidateAudience,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = jwt.ValidateLifetime,
                    ClockSkew = TimeSpan.Zero,
                    // Access tokens emit short claim names (e.g. "role", "sub") while inbound
                    // claim mapping is disabled, so role-based authorization must read the
                    // emitted claim types directly.
                    RoleClaimType = "role",
                    NameClaimType = "sub",
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        // Resolve options at request time so test factories can opt out via
                        // PostConfigure and deployments can change the setting without a rebuild.
                        var options = context.HttpContext.RequestServices
                            .GetRequiredService<IOptions<JwtOptions>>().Value;

                        if (!options.RequireSecurityStampValidation)
                        {
                            return;
                        }

                        try
                        {
                            var validator = context.HttpContext.RequestServices
                                .GetRequiredService<IAccessTokenSecurityValidator>();

                            var subject = context.Principal?.FindFirst("sub")?.Value;
                            var stampClaim = context.Principal?.FindFirst("secstamp");
                            var hasUserId = Guid.TryParse(subject, out var userId);

                            var failure = await validator.ValidateAsync(
                                hasUserId ? userId : null,
                                stampClaim?.Value,
                                stampClaim is not null,
                                context.HttpContext.RequestAborted);

                            if (failure != AccessTokenSecurityFailure.None)
                            {
                                context.Fail("Token is no longer valid for the current account state.");
                            }
                        }
                        catch (Exception exception) when (exception is not OperationCanceledException)
                        {
                            // Fail closed: an unavailable authority must not authorize stale tokens.
                            context.Fail("Token could not be validated against current account state.");
                        }
                    }
                };
            });
    }

    private static void AddAuthorization(IServiceCollection services)
    {
        // Dedicated role-only policy. The existing Audit.Read permission includes Manager and
        // must never be used for audit-log reads.
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuditAuthorization.PolicyName, policy => policy
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .RequireRole(AuditAuthorization.AllowedRoles));
        });
    }

    private static void AddRateLimiting(IServiceCollection services, IConfiguration configuration)
    {
        var rateLimit = configuration.GetSection("RateLimit").Get<RateLimitOptions>() ?? new RateLimitOptions();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // "auth" policy used by the auth endpoints; counts per caller IP, fixed window.
            options.AddPolicy("auth", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = rateLimit.PermitLimit,
                        Window = TimeSpan.FromSeconds(rateLimit.WindowSeconds),
                        QueueLimit = rateLimit.QueueLimit,
                    }));

            // Business page-view telemetry was removed with the generic boilerplate conversion.
        });
    }

    private static void AddSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "MedRepTracking Project API",
                Version = "v1",
                Description = "MedRepTracking Architecture + CQRS template: AuthN/AuthZ, roles & permissions, user management, audit trail.",
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>(),
            });
        });
    }
}