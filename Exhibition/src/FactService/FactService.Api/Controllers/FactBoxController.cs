using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FactService.Api.Controllers;

[ApiController]
[Route("api/fact-box")]
public class FactBoxController(
    ICreateFactBoxHandler create,
        IUpdateFactBoxHandler update,
        IDeleteFactBoxHandler delete) : ControllerBase
{
}
