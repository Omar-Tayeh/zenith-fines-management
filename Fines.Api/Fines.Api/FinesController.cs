using Fines.Core.Dtos;
using Fines.Core.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Fines.Api;

[Route("api/[controller]")]
[ApiController]
public class FinesController : ControllerBase
{
    private readonly IFinesService _finesService;

    public FinesController(IFinesService finesService)
    {
        _finesService = finesService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedFinesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedFinesResponse>> GetFines([FromQuery] FinesFilter filter)
    {
        if (filter.FromDate > filter.ToDate)
        {
            ModelState.AddModelError("FromDate", "FromDate must be on or before ToDate.");
            return ValidationProblem(ModelState);
        }

        var fines = await _finesService.GetFinesAsync(filter);
        return Ok(fines);
    }
}
