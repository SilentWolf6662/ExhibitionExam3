using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Shared.Exhibition.BuildingBlocksLib.DependencyInjection;

/// <summary>
/// Fælles JWT-opsætning for alle services, så et token fra Core virker overalt
/// </summary>
public static class AuthenticationDI
{
    /// <summary>
    /// Validerer JWT'er med Jwt:Issuer, Jwt:Audience og Jwt:Key fra konfigurationen.
    /// Tokenet læses fra cookien "accessToken", som Core sætter ved login.
    /// Rollen tjekkes på endpoints med [Authorize(Roles = ExhibitionRoles.Administrator)]
    /// </summary>
    public static IServiceCollection AddExhibitionAuthentication(this IServiceCollection services, WebApplicationBuilder builder)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        if (ctx.Request.Cookies.TryGetValue("accessToken", out var accessToken)
                            && !string.IsNullOrEmpty(accessToken))
                            ctx.Token = accessToken;

                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }
}
