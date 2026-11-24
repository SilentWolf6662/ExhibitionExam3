using Core.DomainLib.Entities;
using Core.FacadeLib.Commands.DTOs;

namespace Core.ApplicationLib.Security;

/// <summary>
/// Laver JWT'er til administratorer. Implementeres i Infrastructure
/// </summary>
public interface ITokenService
{
    LoginResultDto CreateToken(Administrator administrator);
}
