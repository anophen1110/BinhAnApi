using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Cryptography;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractTypeController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ContractTypeController> _logger;
        public ContractTypeController(IMediatorHandler mediator, ILogger<ContractTypeController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] PagingFilterRequest request)
        {
            var result = await _mediator.Send(new ContractTypeQueryComboBox(request.Status));
            return Ok(result);
        }
        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingFilterRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;

            ContractTypePagingQuery query = new ContractTypePagingQuery(request.Keyword, request.Status, pageSize, pageIndex);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var groupVendorId = new Guid(id);
            ContractTypeQueryById queryById = new ContractTypeQueryById(groupVendorId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddContractTypeRequest request)
        {
            var groupVendorAddCommand = new ContractTypeAddCommand(
              Guid.NewGuid(),
              request.Code,
              request.Name,
              request.Description,
              request.CheckBoxA,
              request.CheckBoxB,
              request.Status,
              request.OrganizationId
          );
            var result = await _mediator.SendCommand(groupVendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditContractTypeRequest request)
        {
            var groupVendorId = new Guid(request.Id);
            ContractTypeDto dataContractType = await _mediator.Send(new ContractTypeQueryById(groupVendorId));

            if (dataContractType == null) return BadRequest(new ValidationResult("Contract Type not exists"));
            var groupVendorEditCommand = new ContractTypeEditCommand(
               groupVendorId,
               request.Code,
               request.Name,
               request.Description,
              request.CheckBoxA,
              request.CheckBoxB,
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
            if (await _mediator.Send(new ContractTypeQueryById(groupVendorId)) == null) return BadRequest(new ValidationResult("Contract Type not exists"));

            var result = await _mediator.SendCommand(new ContractTypeDeleteCommand(groupVendorId));

            return Ok(result);
        }
    }
}
