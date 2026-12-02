using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.ApplicationLib.Security;
using Core.DomainLib.Entities;
using Core.FacadeLib.Commands.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Core.InfrastructureLib.Security;

/// <summary>
/// Laver JWT'er med de samme Jwt:Issuer, Jwt:Audience og Jwt:Key som AddExhibitionAuthentication validerer med.
/// </summary>
public class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public const string AdministratorRole = "Administrator";

    public LoginResultDto CreateToken(Administrator administrator)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key mangler i konfigurationen");

        var minutes = int.TryParse(configuration["Jwt:ExpiresMinutes"], out var m) ? m : 60;
        var expiresAt = DateTime.UtcNow.AddMinutes(minutes);

        Claim[] claims =
        [
            new(JwtRegisteredClaimNames.Sub, administrator.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, administrator.Username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Role, AdministratorRole),
        ];

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));

        return new LoginResultDto(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
