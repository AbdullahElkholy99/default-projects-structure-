namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Raised when a role mutation would violate the exactly-one-role or domain-profile invariant.
/// Handlers translate this boundary exception into a safe client error.
/// </summary>
public sealed class UserRoleInvariantException : InvalidOperationException
{
    public UserRoleInvariantException(string message) : base(message)
    {
    }
}
