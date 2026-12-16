using ingestion_api.Models.Customers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace ingestion_api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("ingest-tk-customers")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> IngestTkCustomers([FromForm] IngestTkCustomersRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    [HttpGet("get-customers")]
    public async Task<IActionResult> GetTkCustomers([FromQuery] GetTkCustomersRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }
}
