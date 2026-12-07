namespace MedRepTracking.Infrastructure.Audit;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Services.Audit;
using MedRepTracking.Entities.Audit;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Resolves server-owned request metadata once per scope. The IP is taken from the connection
/// (never from X-Forwarded-For: no trusted proxy configuration exists), the clock is the
/// injected server clock, and missing metadata simply stays null.
/// </summary>
public sealed class AuditRequestContext : IAuditRequestContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IAuditDeviceParser _deviceParser;
    private readonly Lazy<AuditRequestSnapshot> _snapshot;

    public AuditRequestContext(
        IHttpContextAccessor httpContextAccessor,
        ICurrentUser currentUser,
        IDateTimeProvider dateTimeProvider,
        IAuditDeviceParser deviceParser)
    {
        _httpContextAccessor = httpContextAccessor;
        _currentUser = currentUser;
        _dateTimeProvider = dateTimeProvider;
        _deviceParser = deviceParser;
        _snapshot = new Lazy<AuditRequestSnapshot>(BuildSnapshot, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    /// <inheritdoc />
    public AuditRequestSnapshot Current => _snapshot.Value;

    private AuditRequestSnapshot BuildSnapshot()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var ipAddress = AuditRequestMetadataNormalizer.NormalizeIp(
            _currentUser.IpAddress ?? httpContext?.Connection.RemoteIpAddress?.ToString());
        var userAgent = AuditRequestMetadataNormalizer.NormalizeUserAgent(
            httpContext?.Request.Headers["User-Agent"].ToString());

        return new AuditRequestSnapshot(
            ipAddress,
            userAgent,
            Guid.NewGuid(),
            _dateTimeProvider.UtcNow.ToUniversalTime(),
            SessionId: null,
            _deviceParser.Parse(userAgent),
            AuditLocationMetadata.None);
    }
}
