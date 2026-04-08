using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderInvoiceController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<OrderInvoiceController> _logger;
        public OrderInvoiceController(IMediatorHandler mediator, ILogger<OrderInvoiceController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-by-order/{id}")]
        public async Task<IActionResult> Paging(Guid id)
        {
            var result = await _mediator.Send(new OrderInvoiceQueryByOrder(id));
            return Ok(result);
        }
        
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] EditOrderInvoiceRequest request)
        {
            var groupVendorAddCommand = new OrderInvoiceAddCommand(
              Guid.NewGuid(),
              request.OrderId,
              request.OrderCode,
              request.FormNo,
              request.Serial,
              request.Number,
              request.Note,
              request.Date,
              request.Value
          );
            var result = await _mediator.SendCommand(groupVendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditOrderInvoiceRequest request)
        {
            var groupVendorEditCommand = new OrderInvoiceEditCommand(
              request.Id,
              request.OrderId,
              request.OrderCode,
              request.FormNo,
              request.Serial,
              request.Number,
              request.Note,
              request.Date,
              request.Value
           );

            var result = await _mediator.SendCommand(groupVendorEditCommand);

            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.SendCommand(new OrderInvoiceDeleteCommand(id));

            return Ok(result);
        }
    }
}
