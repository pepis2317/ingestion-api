using ingestion_api.Models.Items;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace ingestion_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ItemsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("ingest-tk-items")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> IngestTkItems([FromForm] IngestTkItemsRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    [HttpGet("get-items")]
    public async Task<IActionResult> GetTkItems([FromQuery] GetTkItemsRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }
}
