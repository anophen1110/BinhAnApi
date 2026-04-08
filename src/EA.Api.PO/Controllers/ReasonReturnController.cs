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
    public class ReasonReturnController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ReasonReturnController> _logger;
        public ReasonReturnController(IMediatorHandler mediator, ILogger<ReasonReturnController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ReasonReturn</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _mediator.Send(new ReasonReturnQueryAll());
            return Ok(result);
        }
        [HttpGet("get-list-cbx")]

        public async Task<IActionResult> Get([FromQuery] ListBoxReasonReturnRequest request)
        {
            var result = await _mediator.Send(new ReasonReturnQueryComboBox(request.Status));
            return Ok(result);
        }

   
        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new ReasonReturnPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var groupVendorId = new Guid(id);
            ReasonReturnQueryById queryById = new ReasonReturnQueryById(groupVendorId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddReasonReturnRequest request)
        {
            var groupVendorAddCommand = new ReasonReturnAddCommand(
              Guid.NewGuid(),
              request.Name,
              request.Description,
              request.Status
          );
            var result = await _mediator.SendCommand(groupVendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditReasonReturnRequest request)
        {
            var groupVendorId = new Guid(request.Id);
            ReasonReturnDto dataReasonReturn = await _mediator.Send(new ReasonReturnQueryById(groupVendorId));

            if (dataReasonReturn == null) return BadRequest(new ValidationResult("Reason return not exists"));
            var groupVendorEditCommand = new ReasonReturnEditCommand(
               groupVendorId,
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
            if (await _mediator.Send(new ReasonReturnQueryById(groupVendorId)) == null) return BadRequest(new ValidationResult("Reason return not exists"));

            var result = await _mediator.SendCommand(new ReasonReturnDeleteCommand(groupVendorId));

            return Ok(result);
        }
    }
}
