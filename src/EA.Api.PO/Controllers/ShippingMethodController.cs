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
    public class ShippingMethodController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ShippingMethodController> _logger;
        public ShippingMethodController(IMediatorHandler mediator, ILogger<ShippingMethodController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _mediator.Send(new ShippingMethodQueryAll());
            return Ok(result);
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxShippingMethodRequest request)
        {
            var result = await _mediator.Send(new ShippingMethodQueryListBox(request.Status, request.Keyword));
            return Ok(result);
        }


        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new ShippingMethodPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var groupVendorId = new Guid(id);
            ShippingMethodQueryById queryById = new ShippingMethodQueryById(groupVendorId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddShippingMethodRequest request)
        {
            var groupVendorAddCommand = new ShippingMethodAddCommand(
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
        public async Task<IActionResult> Put([FromBody] EditShippingMethodRequest request)
        {
            var groupVendorId = new Guid(request.Id);
            ShippingMethodDto dataShippingMethod = await _mediator.Send(new ShippingMethodQueryById(groupVendorId));

            if (dataShippingMethod == null) return BadRequest(new ValidationResult("Shipping method not exists"));
            var groupVendorEditCommand = new ShippingMethodEditCommand(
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
            if (await _mediator.Send(new ShippingMethodQueryById(groupVendorId)) == null) return BadRequest(new ValidationResult("Shipping method not exists"));

            var result = await _mediator.SendCommand(new ShippingMethodDeleteCommand(groupVendorId));

            return Ok(result);
        }
    }
}
