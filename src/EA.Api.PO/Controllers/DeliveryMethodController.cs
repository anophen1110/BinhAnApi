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
    public class DeliveryMethodController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<DeliveryMethodController> _logger;
        public DeliveryMethodController(IMediatorHandler mediator, ILogger<DeliveryMethodController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List DeliveryMethod</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _mediator.Send(new DeliveryMethodQueryAll());
            return Ok(result);
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxDeliveryMethodRequest request)
        {
            var result = await _mediator.Send(new DeliveryMethodQueryListBox(request.Status, request.Keyword));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new DeliveryMethodPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);

            var result = await _mediator.Send(query);
            return Ok(result);
        }


        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddDeliveryMethodRequest request)
        {
            var groupVendorAddCommand = new DeliveryMethodAddCommand(
              Guid.NewGuid(),
              request.OrganizationId,
              request.Code,
              request.Name,
              request.Description,
              request.Status
          );
            var result = await _mediator.SendCommand(groupVendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditDeliveryMethodRequest request)
        {
            var groupVendorId = new Guid(request.Id);
            DeliveryMethodDto dataDeliveryMethod = await _mediator.Send(new DeliveryMethodQueryById(groupVendorId));

            if (dataDeliveryMethod == null) return BadRequest(new ValidationResult("DeliveryMethod not exists"));
            var groupVendorEditCommand = new DeliveryMethodEditCommand(
               groupVendorId,
               request.Code,
               request.Name,
               request.Description,
               request.Status
           );

            var result = await _mediator.SendCommand(groupVendorEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var groupVendorId = new Guid(id);
            if (await _mediator.Send(new DeliveryMethodQueryById(groupVendorId)) == null) return BadRequest(new ValidationResult("DeliveryMethod not exists"));

            var result = await _mediator.SendCommand(new DeliveryMethodDeleteCommand(groupVendorId));

            return Ok(result);
        }
    }
}
