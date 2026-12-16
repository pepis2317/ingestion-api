using ingestion_api.Models.SalesReps;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace ingestion_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SalesRepsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesRepsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("ingest-tk-sales-reps")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> IngestTkSalesReps([FromForm] IngestTkSalesRepsRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    [HttpGet("get-sales-reps")]
    public async Task<IActionResult> GetTkSalesReps([FromQuery] GetTkSalesRepsRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }
}
