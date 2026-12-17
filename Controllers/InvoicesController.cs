using ingestion_api.Models.Invoices;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace ingestion_api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvoicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("ingest-tk-invoices")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> IngestTkCustomers(
            [FromForm] IngestTkInvoicesRequest request
        )
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("get-invoices")]
        public async Task<IActionResult> GetTkInvoices([FromQuery] GetTkInvoicesRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
    }
}
