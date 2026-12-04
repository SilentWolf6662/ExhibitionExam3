using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;
using Shared.Exhibition.ContractsLib.Requests;
using Core.FacadeLib.Queries.Interfaces;
using Exhibition.ContractsLib.Responses;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Exhibition.SharedKernelLib.Security;

namespace Core.Api.Controllers;

[ApiController]
[Route("api/administrator")]
[Tags("Administrator")]
public class AdministratorController(
    ICreateAdministratorHandler create,
    ILoginAdministratorHandler login,
    IChangeAdministratorPasswordHandler changePassword,
    IDeleteAdministratorHandler delete,
    IAdministratorQueries queries) : ControllerBase
{
    // Samme navn som AddExhibitionAuthentication læser tokenet fra
    private const string AccessTokenCookie = "accessToken";

    // CREATE (kun en logget ind admin kan oprette nye admins.
    // Den første admin oprettes ved opstart ud fra konfigurationen, se AdministratorSeed)
    [HttpPost]
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [EndpointSummary("Create an administrator")]
    [EndpointDescription("Creates a new administrator. Requires a logged-in administrator. Username is required (max 50 characters, stored in lowercase) and must be unique. Password must be at least 8 characters.")]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Guid>> CreateAdministrator(AdministratorCreateRequest request)
    {
        try
        {
            var id = await create.HandleAsync(new AdministratorCreateCommand(request.Username, request.Password));

            // 201 Created med det nye id
            return StatusCode(StatusCodes.Status201Created, id);
        }
        catch (DomainException ex)
        {
            // 400 fx manglende brugernavn, for kort adgangskode eller brugernavnet er taget
            return BadRequest(ex.Message);
        }
    }

    // GET all administrators
    [HttpGet] // api/administrator
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [EndpointSummary("Get all administrators")]
    [EndpointDescription("Returns id and username of every administrator, sorted by username. Never returns password hashes.")]
    [ProducesResponseType<IReadOnlyList<AdministratorResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<AdministratorResponse>>> GetAll()
    {
        var list = await queries.GetAllAsync();
        return Ok(list.Select(a => new AdministratorResponse(a.Id, a.Username)).ToList());
    }

    // PUT new password
    [HttpPut("{administratorId:Guid}/password")] // api/administrator/{administratorId}/password
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [EndpointSummary("Set a new password for an administrator")]
    [EndpointDescription("Sets a new password (at least 8 characters) for yourself or another administrator, e.g. if it is forgotten.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangePassword(Guid administratorId, AdministratorPasswordRequest request)
    {
        try
        {
            await changePassword.HandleAsync(new AdministratorChangePasswordCommand(administratorId, request.Password));
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE administrator
    [HttpDelete("{administratorId:Guid}")] // api/administrator/{administratorId}
    [Authorize(Roles = ExhibitionRoles.Administrator)]
    [EndpointSummary("Delete an administrator")]
    [EndpointDescription("Deletes an administrator. You cannot delete yourself, and the last administrator cannot be deleted. Note: the administrator from the configuration (Admin:Username) is created again at startup if it is missing.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid administratorId)
    {
        // Id'et på den der er logget ind står i tokenet ("sub", som ASP.NET kan have omdøbt til NameIdentifier)
        var currentId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!Guid.TryParse(currentId, out var currentAdministratorId))
            return Unauthorized();

        try
        {
            await delete.HandleAsync(new AdministratorDeleteCommand(administratorId, currentAdministratorId));
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // LOGIN
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")] // Højst 10 forsøg pr. minut, se Program.cs
    [EndpointSummary("Log in as administrator")]
    [EndpointDescription("Checks username and password. On success returns a JWT in the body (send it as 'Authorization: Bearer <token>') and also sets it in an HttpOnly 'accessToken' cookie.")]
    [ProducesResponseType<LoginResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResultDto>> Login(LoginRequest request)
    {
        var result = await login.HandleAsync(new AdministratorLoginCommand(request.Username, request.Password));

        // 401 Samme svar ved forkert brugernavn og forkert adgangskode
        if (result is null)
            return Unauthorized();

        // HttpOnly, så JavaScript ikke kan læse tokenet. Browseren sender det selv med
        Response.Cookies.Append(AccessTokenCookie, result.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = result.ExpiresAt,
        });

        return Ok(result);
    }

    // LOGOUT (fjerner cookien. Et Bearer-token i body'en er stadig gyldigt til det udløber)
    [HttpPost("logout")]
    [AllowAnonymous]
    [EndpointSummary("Log out")]
    [EndpointDescription("Removes the 'accessToken' cookie.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AccessTokenCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
        });

        return NoContent();
    }
}
