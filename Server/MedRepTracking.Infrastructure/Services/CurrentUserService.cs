namespace MedRepTracking.Infrastructure.Services;

using System.Security.Claims;
using MedRepTracking.Core.Abstractions;
using Microsoft.AspNetCore.Http;

public sealed class CurrentUserService : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    public Guid? UserId => TryParseClaim("sub") ?? TryParseClaim(ClaimTypes.NameIdentifier);

    public string? Email => GetClaim("email") ?? GetClaim(ClaimTypes.Email);

    public string? UserName => GetClaim("unique_name") ?? GetClaim("name") ?? GetClaim(ClaimTypes.Name);

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public string? IpAddress => _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();

    public IReadOnlyList<string> Roles =>
        _httpContextAccessor.HttpContext?.User
            ?.FindAll("role")
            .Select(claim => claim.Value)
            .ToArray()
        ?? Array.Empty<string>();

    private string? GetClaim(string type) => _httpContextAccessor.HttpContext?.User?.FindFirst(type)?.Value;

    private Guid? TryParseClaim(string type) => Guid.TryParse(GetClaim(type), out var id) ? id : null;
}