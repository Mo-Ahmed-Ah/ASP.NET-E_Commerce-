using E_Commerce.Application.Contracts;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Infrastructure.Identity.Services;

internal class TokenServices : ITokenServices
{
    private readonly JwtSettings _jwtSettings;

    public TokenServices(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
    {
        var Claims = new List<Claim>()
        {
            new Claim(ClaimTypes.NameIdentifier , userId),
            new Claim(ClaimTypes.Email , email),
            new Claim(ClaimTypes.Name , userName)
        };
        Claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var secKey = _jwtSettings.SecretKey;
        if (string.IsNullOrEmpty(secKey))
            throw new InvalidOperationException("Jwt Secret Key Is Missing");
        if (secKey.Length < 32)
            throw new InvalidOperationException("Jwt Secret Key Is To Short");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));
        var credetials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var Token = new JwtSecurityToken(
            issuer: _jwtSettings.Issure,
            audience: _jwtSettings.Audionce,
            claims: Claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: credetials
            );
        return new JwtSecurityTokenHandler().WriteToken(Token);
    }
}
