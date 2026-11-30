using System.Security.Claims;
using System.Text;
using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Settings;
using CityReport.Domain.Constants;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CityReport.Infrastructure.Identity;

public sealed class TokenService(IOptions<JwtSettings> options, TimeProvider timeProvider) : ITokenService
{
    public TokenDto CreateToken(UserDto user)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(settings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("email", user.Email),
            new("name", user.DisplayName),
            new("jti", Guid.NewGuid().ToString())
        };
        claims.AddRange(user.Roles.Select(role => new Claim("role", role)));
        claims.AddRange(user.Permissions.Select(permission => new Claim(AppPermissions.ClaimType, permission)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new TokenDto(token, expires);
    }
}
