using Microsoft.AspNetCore.Mvc;

namespace Core.Api.Controllers;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Core.FacadeLib.Queries.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Shared.Exhibition.ContractsLib.Requests;

[ApiController]
[Route("api/exhibition")]
public class ExhibitionController(ICreateExhibitionHandler create) : ControllerBase
{
    [HttpGet("{exhibitionId:Guid}")]
    public ActionResult<ExhibitionResponse> GetExhibition(Guid exhibitionId)
    {
        ExhibitionResponse response = new ExhibitionResponse();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<ExhibitionCreateRequest>> CreateExhibition(ExhibitionCreateRequest request)
    {
        try
        {
            await create.HandleAsync(new ExhibitionCreateCommand(request.title, request.description));

            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}