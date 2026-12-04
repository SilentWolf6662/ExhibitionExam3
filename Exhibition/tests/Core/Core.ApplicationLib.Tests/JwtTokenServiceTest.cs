using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Core.DomainLib.Entities;
using Core.InfrastructureLib.Security;
using Exhibition.SharedKernelLib.Security;
using Microsoft.Extensions.Configuration;

namespace Core.ApplicationLib.Tests;

// Tester at login-tokenet har administrator-rollen, som alle admin-endpoints kræver
public class JwtTokenServiceTest
{
    private static JwtTokenService CreateService() => new(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "en-test-noegle-der-er-lang-nok-til-hmac-sha256!!",
            ["Jwt:Issuer"] = "test-issuer",
            ["Jwt:Audience"] = "test-audience",
        })
        .Build());

    [Fact]
    public void Token_Has_The_Administrator_Role()
    {
        var result = CreateService().CreateToken(new Administrator("admin", "hash"));

        var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);

        Assert.Contains(token.Claims, c => c.Type == ClaimTypes.Role && c.Value == ExhibitionRoles.Administrator);
    }
}
