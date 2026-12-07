namespace MedRepTracking.Core.Features.Auth.Services;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Options;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

public sealed class TokenIssuer : ITokenIssuer
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPermissionRepository _permissions;
    private readonly IPermissionCache _permissionCache;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtOptions _jwt;
    private readonly PermissionCacheOptions _permissionCacheOptions;

    public TokenIssuer(
        IJwtTokenService jwtTokenService,
        IRefreshTokenRepository refreshTokens,
        IPermissionRepository permissions,
        IPermissionCache permissionCache,
        IDateTimeProvider dateTimeProvider,
        UserManager<ApplicationUser> userManager,
        IOptions<JwtOptions> jwt,
        IOptions<PermissionCacheOptions> permissionCacheOptions)
    {
        _jwtTokenService = jwtTokenService;
        _refreshTokens = refreshTokens;
        _permissions = permissions;
        _permissionCache = permissionCache;
        _dateTimeProvider = dateTimeProvider;
        _userManager = userManager;
        _jwt = jwt.Value;
        _permissionCacheOptions = permissionCacheOptions.Value;
    }

    public async Task<TokenPairResponse> IssueNewPairAsync(ApplicationUser user, string? ipAddress, string? device, CancellationToken cancellationToken = default)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var permissions = await _permissions.GetEffectivePermissionsAsync(user.Id, cancellationToken);
        var accessToken = await _jwtTokenService.CreateAccessTokenAsync(user, roles, permissions, cancellationToken);
        var refreshToken = IssueRefreshToken(user, ipAddress, device);

        await _refreshTokens.AddAsync(refreshToken.Token, cancellationToken);
        await RefreshPermissionsCacheAsync(user.Id, permissions, cancellationToken);

        return new TokenPairResponse(accessToken, refreshToken.Raw, refreshToken.Token.ExpiresAt);
    }

    public async Task<TokenPairResponse> RotateRefreshTokenAsync(
        ApplicationUser user,
        UserRefreshToken oldToken,
        string? ipAddress,
        string? device,
        CancellationToken cancellationToken = default)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var permissions = await _permissions.GetEffectivePermissionsAsync(user.Id, cancellationToken);
        var accessToken = await _jwtTokenService.CreateAccessTokenAsync(user, roles, permissions, cancellationToken);
        var refreshToken = IssueRefreshToken(user, ipAddress, device);

        oldToken.Revoke(_dateTimeProvider.UtcNow, refreshToken.Token.TokenHash);
        _refreshTokens.Update(oldToken);

        await _refreshTokens.AddAsync(refreshToken.Token, cancellationToken);
        await RefreshPermissionsCacheAsync(user.Id, permissions, cancellationToken);

        return new TokenPairResponse(accessToken, refreshToken.Raw, refreshToken.Token.ExpiresAt);
    }

    public async Task<UserAuthView> BuildUserViewAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var permissions = await _permissionCache.GetPermissionsAsync(user.Id, cancellationToken);
        if (permissions.Count == 0)
        {
            permissions = await _permissions.GetEffectivePermissionsAsync(user.Id, cancellationToken);
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new UserAuthView(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            roles.ToArray(),
            permissions);
    }

    private async Task RefreshPermissionsCacheAsync(Guid userId, IReadOnlyList<string> permissions, CancellationToken cancellationToken)
    {
        await _permissionCache.SetAsync(
            userId,
            permissions,
            _permissionCacheOptions.GetPermissionCacheTtl(),
            cancellationToken);
    }

    private (UserRefreshToken Token, string Raw) IssueRefreshToken(ApplicationUser user, string? ipAddress, string? device)
    {
        var raw = _jwtTokenService.GenerateRefreshToken();
        var token = UserRefreshToken.Create(
            user.Id,
            _jwtTokenService.HashToken(raw),
            _dateTimeProvider.UtcNow.AddDays(_jwt.RefreshTokenExpirationDays),
            ipAddress,
            device);

        return (token, raw);
    }
}
