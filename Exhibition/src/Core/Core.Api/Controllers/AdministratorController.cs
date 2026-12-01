using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;
using Shared.Exhibition.ContractsLib.Requests;

namespace Core.Api.Controllers;

[ApiController]
[Route("api/administrator")]
[Tags("Administrator")]
public class AdministratorController(
    ICreateAdministratorHandler create,
    ILoginAdministratorHandler login) : ControllerBase
{
    // Samme navn som AddExhibitionAuthentication læser tokenet fra
    private const string AccessTokenCookie = "accessToken";

    // CREATE (kun en logget ind admin kan oprette nye admins.
    // Den første admin oprettes ved opstart ud fra konfigurationen, se AdministratorSeed)
    [HttpPost]
    [Authorize] // Kun administratorer med gyldig JWT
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

    // LOGIN
    [HttpPost("login")]
    [AllowAnonymous]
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
