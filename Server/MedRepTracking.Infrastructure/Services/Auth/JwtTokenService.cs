namespace MedRepTracking.Infrastructure.Services.Auth;

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Options;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using JwtClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

public sealed class JwtTokenService : IJwtTokenService
{
    private static readonly TimeSpan ClockSkewTolerance = TimeSpan.FromSeconds(30);

    private readonly JwtOptions _jwt;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public JwtTokenService(IOptions<JwtOptions> jwt, IHttpContextAccessor httpContextAccessor)
    {
        _jwt = jwt.Value;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<string> CreateAccessTokenAsync(
        ApplicationUser user,
        IEnumerable<string> roles,
        IEnumerable<string>? permissions = null,
        CancellationToken cancellationToken = default)
    {
        var claims = new List<Claim>
        {
            new(JwtClaimNames.Sub, user.Id.ToString()),
            new(JwtClaimNames.Email, user.Email ?? string.Empty),
            new(JwtClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(JwtClaimNames.UniqueName, user.UserName ?? string.Empty),
            new("secstamp", user.SecurityStamp ?? string.Empty),
        };

        if (!string.IsNullOrWhiteSpace(user.ProfileImageUrl))
        {
            claims.Add(new Claim("picture", BuildPictureUrl(user.ProfileImageUrl)));
        }

        foreach (var roleName in roles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim("role", roleName));
        }

        if (permissions is not null)
        {
            foreach (var permission in permissions
                         .Where(p => !string.IsNullOrWhiteSpace(p))
                         .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                claims.Add(new Claim("permission", permission));
            }
        }

        var now = DateTime.UtcNow;

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            IssuedAt = now,
            NotBefore = now.Subtract(ClockSkewTolerance),
            Expires = now.AddMinutes(_jwt.AccessTokenExpirationMinutes),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret)),
                SecurityAlgorithms.HmacSha256),
        };

        var token = new JsonWebTokenHandler().CreateToken(tokenDescriptor);

        return Task.FromResult(token);
    }

    private string BuildPictureUrl(string storedPath)
    {
        if (Uri.TryCreate(storedPath, UriKind.Absolute, out _))
        {
            return storedPath;
        }

        var request = _httpContextAccessor.HttpContext?.Request;
        if (request is null)
        {
            return storedPath;
        }

        var relativePath = storedPath.Replace('\\', '/').TrimStart('/');
        return $"{request.Scheme}://{request.Host}/{relativePath}";
    }

    public string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    public string HashToken(string rawToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(hash);
    }
}
