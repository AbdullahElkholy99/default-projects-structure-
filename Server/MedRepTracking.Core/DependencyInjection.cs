namespace MedRepTracking.Core;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Behaviors;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Services;
using MedRepTracking.Core.Services.Audit;
using MedRepTracking.Core.Services.Security;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(configuration => configuration.RegisterServicesFromAssemblies(assembly));

        services.AddValidatorsFromAssembly(assembly);

        // Pure audit foundation services (no persistence, no HTTP dependencies).
        services.AddScoped<IAuditActorContext, AuditActorContext>();
        services.AddSingleton<IAuditPayloadRedactor, AuditPayloadRedactor>();
        services.AddSingleton<IAuditPayloadSerializer, AuditPayloadSerializer>();
        services.AddSingleton<IAuditDeviceParser, AuditDeviceParser>();

        services.AddScoped<ITokenIssuer, TokenIssuer>();
        services.AddScoped<IUserSessionService, UserSessionService>();
        services.AddScoped<IPrivilegeDelegationService, PrivilegeDelegationService>();

        // Pipeline order — first registered is outermost:
        // Logging -> Authorization -> Validation -> Performance -> Transaction.
        services
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

        return services;
    }
}
