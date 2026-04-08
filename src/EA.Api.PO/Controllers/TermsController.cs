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
    public class TermsController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<TermsController> _logger;
        public TermsController(IMediatorHandler mediator, ILogger<TermsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List Terms</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList([FromQuery] PagingFilterRequest request)
        {
            var result = await _mediator.Send(new TermsQueryListBox(request.Status, request.Keyword));
            return Ok(result);
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxTermsRequest request)
        {
            var result = await _mediator.Send(new TermsQueryListBox(request.Status, request.Keyword));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var result = await _mediator.Send(new TermsPagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize));
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            TermsQueryById queryById = new TermsQueryById(id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddTermsRequest request)
        {
            var groupVendorAddCommand = new TermsAddCommand(
              Guid.NewGuid(),
              request.OrganizationId,
              request.Code,
              request.Name,
              request.Description,
              request.Status,
              request.Type
          );
            var result = await _mediator.SendCommand(groupVendorAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditTermsRequest request)
        {
            var groupVendorId = new Guid(request.Id);
            TermsDto dataTerms = await _mediator.Send(new TermsQueryById(groupVendorId));

            if (dataTerms == null) return BadRequest(new ValidationResult("Terms not exists"));
            var groupVendorEditCommand = new TermsEditCommand(
               groupVendorId,
               request.Code,
               request.Name,
               request.Description,
               request.Status,
              request.Type
           );

            var result = await _mediator.SendCommand(groupVendorEditCommand);

            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var groupVendorId = new Guid(id);
            if (await _mediator.Send(new TermsQueryById(groupVendorId)) == null) return BadRequest(new ValidationResult("Terms not exists"));

            var result = await _mediator.SendCommand(new TermsDeleteCommand(groupVendorId));

            return Ok(result);
        }
    }
}
