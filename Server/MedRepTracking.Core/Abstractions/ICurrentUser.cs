namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Identity of the user driving the current request, extracted by the presentation layer
/// (via the HTTP context) and consumed by Application code. Permissions are NOT part of
/// this surface — read them from <see cref="IPermissionCache"/> keyed by <see cref="UserId"/>.
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }

    string? Email { get; }

    string? UserName { get; }

    bool IsAuthenticated { get; }

    string? IpAddress { get; }

    IReadOnlyList<string> Roles { get; }
}