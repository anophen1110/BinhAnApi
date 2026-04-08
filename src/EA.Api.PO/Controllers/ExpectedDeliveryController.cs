using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Queries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpectedDeliveryController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ExpectedDeliveryController> _logger;
        public ExpectedDeliveryController(IMediatorHandler mediator, IContextUser context, ILogger<ExpectedDeliveryController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new ExpectedDeliveryPagingQuery(request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-purchase-products")]
        public async Task<IActionResult> GetByOrderId([FromQuery] StringRequest rq)
        {
            var query = new ExpectedDeliveryGetByListPurchaseProduct(rq.ListGuid ?? "");
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add-range")]
        public async Task<IActionResult> Add([FromBody] AddRangeExpectedDeliveryRequest request)
        {
            var data = new ExpectedDeliveryAddRangeCommand(request.ListGuidPurchaseProduct ,request.List);
            var result = await _mediator.SendCommand(data);
            return Ok(result);
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddRange([FromBody] AddExpectedDeliveryRequest request)
        {
            
            var data = new ExpectedDeliveryAddCommand(
              Guid.NewGuid(),
              request.PurchaseProductId,
              request.QuantityExpected,
              request.ExpectedDate,
              request.Note
            );
            var result = await _mediator.SendCommand(data);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditExpectedDeliveryRequest request)
        {
            var data = new ExpectedDeliveryEditCommand(
              request.Id,
              request.PurchaseProductId,
              request.QuantityExpected,
              request.ExpectedDate,
              request.Note
            );
            var result = await _mediator.SendCommand(data);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new ExpectedDeliveryDeleteCommand(id));

            return Ok(result);
        }
    }
}
