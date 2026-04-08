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

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupVendorController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<GroupVendorController> _logger;
        public GroupVendorController(IMediatorHandler mediator, ILogger<GroupVendorController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new GroupVendorQueryComboBox(request.Status));
            return Ok(result);
        }
        
        [HttpGet("get-all")]
        public async Task<IActionResult> Get()
        {
            var result = await _mediator.Send(new GroupVendorQueryAll());
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingFilterRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;

            GroupVendorPagingQuery query = new GroupVendorPagingQuery(request.Keyword, request.Status, pageSize, pageIndex);

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var groupVendorId = new Guid(id);
            GroupVendorQueryById queryById= new GroupVendorQueryById(groupVendorId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddGroupVendorRequest request)
        {
            var groupVendorAddCommand = new GroupVendorAddCommand(
              Guid.NewGuid(),
              request.Code,
              request.Name,
              request.Description,
              request.Status,
              request.OrganizationId
              );
            var result = await _mediator.SendCommand(groupVendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditGroupVendorRequest request)
        {
            var groupVendorId = new Guid(request.Id);
            var dataGroupVendor = await _mediator.Send(new GroupVendorQueryById(groupVendorId));

            if (dataGroupVendor == null) return BadRequest(new ValidationResult("Group vendor not exists"));

            var groupVendorEditCommand = new GroupVendorEditCommand(
               groupVendorId,
               request.Code,
               request.Name,
               request.Description,
               request.Status,
               request.OrganizationId
           );

            var result = await _mediator.SendCommand(groupVendorEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var groupVendorId = new Guid(id);
            if (await _mediator.Send(new GroupVendorQueryById(groupVendorId)) == null) return BadRequest(new ValidationResult("Group vendor not exists"));

            var result = await _mediator.SendCommand(new GroupVendorDeleteCommand(groupVendorId));

            return Ok(result);
        }
    }
}
