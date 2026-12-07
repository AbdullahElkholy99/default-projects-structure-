namespace MedRepTracking.Infrastructure;

using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Entities.Models.Roles;
using Microsoft.AspNetCore.Identity;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Services;
using MedRepTracking.Infrastructure.Audit;
using MedRepTracking.Infrastructure.Services.Auth;
using MedRepTracking.Infrastructure.Services.Storage;
using Microsoft.Extensions.Hosting;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment hostEnvironment)
    {
        services.AddScoped<AuditSaveChangesInterceptor>();

        // Monster SQL Server is the only supported SQL database for this workflow.
        // Development and non-development environments resolve ConnectionStrings:DefaultConnection.
        // LocalDB/local SQL fallback is intentionally disabled to prevent accidental local writes.
        const string connectionStringName = "DefaultConnection";
        var connectionString = configuration.GetConnectionString(connectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{connectionStringName}' is not configured. " +
                "Configure the Monster SQL Server connection string via User Secrets " +
                $"('ConnectionStrings:{connectionStringName}') or an environment variable " +
                $"('ConnectionStrings__{connectionStringName}'). LocalDB fallback is disabled.");
        }

        if (connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("\\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "LocalDB connection strings are not allowed for this workflow. " +
                $"Configure 'ConnectionStrings:{connectionStringName}' to point to the Monster SQL Server database.");
        }

        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            options.UseSqlServer(connectionString,
                    sql => sql.MigrationsAssembly(typeof(DependencyInjection).Assembly.GetName().Name))
                .AddInterceptors(serviceProvider.GetRequiredService<AuditSaveChangesInterceptor>()));

        var permissionCacheOptions = configuration
            .GetSection(PermissionCacheOptions.SectionName)
            .Get<PermissionCacheOptions>() ?? new PermissionCacheOptions();

        services.Configure<PermissionCacheOptions>(configuration.GetSection(PermissionCacheOptions.SectionName));
        services.AddMemoryCache(options => options.SizeLimit = permissionCacheOptions.GetMaxEntries());
        services.Configure<AdminDefaultsOptions>(configuration.GetSection("AdminDefaults"));
        services.Configure<DatabaseStartupOptions>(configuration.GetSection("DatabaseStartup"));
        services.Configure<SmtpOptions>(configuration.GetSection("Smtp"));
        services.Configure<ExternalAuthOptions>(configuration.GetSection("ExternalAuth"));
        services.Configure<ExternalAuthFeatureOptions>(configuration.GetSection(ExternalAuthFeatureOptions.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection("Storage"));
        services.Configure<MfaOptions>(configuration.GetSection("Mfa"));

        services.AddHttpContextAccessor();

        // Purpose-scoped protectors for AUTH-05 secret-at-rest protection. Key ring management
        // is delegated to the platform's established Data Protection stack.
        services.AddDataProtection();

        services
            .AddScoped<ICurrentUser, CurrentUserService>()
            .AddScoped<IAuditRequestContext, AuditRequestContext>()
            .AddScoped<IDateTimeProvider, DateTimeProvider>()
            .AddSingleton<IBusinessTimeZoneProvider, BusinessTimeZoneProvider>()
            .AddScoped<IPermissionCache, InMemoryPermissionCache>();

        services
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IRoleRepository, RoleRepository>()
            .AddScoped<IPermissionRepository, PermissionRepository>()
            .AddScoped<IRefreshTokenRepository, RefreshTokenRepository>()
            .AddScoped<IEmailTokenRepository, EmailTokenRepository>()
            .AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>()
            .AddScoped<IAuditLogRepository, AuditLogRepository>()
            .AddScoped<IAuditEventWriter, AuditEventWriter>()
            .AddSingleton<ILoginFailureAuditor, LoginFailureAuditor>()
            .AddScoped<IAdminDashboardReadService, Services.AdminDashboardReadService>()
            .AddScoped<IUnitOfWork, UnitOfWork>();

        services
            .AddScoped<IJwtTokenService, JwtTokenService>()
            .AddScoped<IAccessTokenSecurityValidator, AccessTokenSecurityValidator>()
            .AddScoped<ILoginAttemptVerifier, LoginAttemptVerifier>()
            .AddScoped<IMfaEnrollmentService, MfaEnrollmentService>()
            .AddScoped<IRecoveryCodeService, RecoveryCodeService>()
            .AddScoped<ITotpService, TotpService>()
            .AddScoped<IEmailSender, MailKitEmailSender>()
            .AddScoped<IFileStorage, LocalFileStorage>();

        // Notifications feature and infrastructure removed for the generic boilerplate.

        // External providers are opt-in. Keeping them out of DI while the feature is disabled
        // makes the dormant handler unable to resolve a validator even if the endpoint gate is
        // bypassed by future code.
        if (configuration.GetValue<bool>("Authentication:ExternalProvidersEnabled"))
        {
            services
                .AddScoped<IExternalAuthProvider, GoogleExternalAuthProvider>()
                .AddScoped<IExternalAuthProvider, FacebookExternalAuthProvider>()
                .AddHttpClient<FacebookExternalAuthProvider>();
        }

        services.AddScoped<IDataSeeder, PermissionSeeder>()
            .AddScoped<IDataSeeder, RoleSeeder>()
            .AddScoped<IDataSeeder, AdminSeeder>();

        // ADD IDENTITY SERVICES
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // Password settings
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;

            // Lockout settings
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.AllowedForNewUsers = true;

            // User settings
            options.User.RequireUniqueEmail = true;
        })
        .AddSignInManager<SignInManager<ApplicationUser>>()
        .AddRoles<ApplicationRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}


