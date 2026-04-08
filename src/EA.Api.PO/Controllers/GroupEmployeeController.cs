using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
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
    public class GroupEmployeeController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<GroupEmployeeController> _logger;
        private readonly IGroupEmployeeRepository _groupEmployeeRepository;
        public GroupEmployeeController(IMediatorHandler mediator, ILogger<GroupEmployeeController> logger, IGroupEmployeeRepository groupEmployeeRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _groupEmployeeRepository = groupEmployeeRepository;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new GroupEmployeeQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpPost("get-by-list-id")]
        public async Task<IActionResult> Get([FromBody] ListIdRequest request)
        {
            var result = await _mediator.Send(new GroupEmployeeQueryByListId(request.ListId));
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var rs = await _mediator.Send(new GroupEmployeeQueryById(id));
            return Ok(rs);
        }


        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] GroupEmployeeRequest request)
        {
            var query = new GroupEmployeePagingQuery(request.Keyword, request.Status, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddGroupEmployeeRequest request)
        {
            var GroupEmployeeAddCommand = new GroupEmployeeAddCommand(
              Guid.NewGuid(),
              request.Code,
              request.Name,
              request.Description,
              request.Status
          );
            var result = await _mediator.SendCommand(GroupEmployeeAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditGroupEmployeeRequest request)
        {
            var item = await _groupEmployeeRepository.GetById(request.Id);
            if (item.Id == null) return BadRequest(new ValidationResult("GroupEmployee not exists"));

            var GroupEmployeeEditCommand = new GroupEmployeeEditCommand(
               request.Id,
               request.Code,
               request.Name,
               request.Description,
               request.Status
           );

            var result = await _mediator.SendCommand(GroupEmployeeEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _groupEmployeeRepository.GetById(id);
            if (item.Id == null) return BadRequest(new ValidationResult("GroupEmployee not exists"));

            var result = await _mediator.SendCommand(new GroupEmployeeDeleteCommand(id));

            return Ok(result);
        }
    }
}
