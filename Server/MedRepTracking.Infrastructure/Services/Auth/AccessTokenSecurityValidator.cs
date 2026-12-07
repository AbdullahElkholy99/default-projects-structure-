namespace MedRepTracking.Infrastructure.Services.Auth;

using System.Security.Cryptography;
using System.Text;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Entities.Enums;

/// <inheritdoc />
public sealed class AccessTokenSecurityValidator : IAccessTokenSecurityValidator
{
    private readonly IUserRepository _users;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AccessTokenSecurityValidator(IUserRepository users, IDateTimeProvider dateTimeProvider)
    {
        _users = users;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AccessTokenSecurityFailure> ValidateAsync(
        Guid? userId,
        string? securityStampClaim,
        bool hasSecurityStampClaim,
        CancellationToken cancellationToken = default)
    {
        if (userId is null || userId == Guid.Empty)
        {
            return AccessTokenSecurityFailure.MissingSubject;
        }

        if (!hasSecurityStampClaim || string.IsNullOrWhiteSpace(securityStampClaim))
        {
            return AccessTokenSecurityFailure.MissingSecurityStamp;
        }

        var user = await _users.GetByIdAsync(userId.Value, cancellationToken);
        if (user is null)
        {
            return AccessTokenSecurityFailure.UserNotFound;
        }

        if (user.IsDeleted)
        {
            return AccessTokenSecurityFailure.UserDeleted;
        }

        if (user.IsInactive())
        {
            return AccessTokenSecurityFailure.UserInactive;
        }

        var now = _dateTimeProvider.UtcNow;
        if (user.Status == UserStatus.Locked
            || (user.LockoutEnd.HasValue && user.LockoutEnd.Value > now))
        {
            return AccessTokenSecurityFailure.UserLocked;
        }

        if (string.IsNullOrWhiteSpace(user.SecurityStamp)
            || !FixedTimeEquals(user.SecurityStamp, securityStampClaim))
        {
            return AccessTokenSecurityFailure.StampMismatch;
        }

        return AccessTokenSecurityFailure.None;
    }

    private static bool FixedTimeEquals(string expected, string actual)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var actualBytes = Encoding.UTF8.GetBytes(actual);
        return CryptographicOperations.FixedTimeEquals(expectedBytes, actualBytes);
    }
}
