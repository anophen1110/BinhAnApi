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
    public class DistrictController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<DistrictController> _logger;
        public DistrictController(IMediatorHandler mediator, IContextUser context, ILogger<DistrictController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> Get(string? stateProvinceId)
        {
            var result = await _mediator.Send(new DistrictQueryCombobox(stateProvinceId));
            return Ok(result);
        }

        [HttpGet("get-list-have-active")]
        public async Task<IActionResult> GetListHaveActive()
        {
            var result = await _mediator.Send(new DistrictQueryHaveActive());
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingFilterRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;
            DistrictPagingQuery query = new DistrictPagingQuery(request.Keyword, request.Status, pageSize, pageIndex, request.ParentId);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddDistrictRequest request)
        {
            var districtAddCommand = new DistrictAddCommand(
              Guid.NewGuid(),
              request.Code,
              request.Name,
              request.ShortName,
              new Guid(request.StateProvinceId),
              request.Note,
              1,
              _context.GetUserId(),
              DateTime.Now
          );
            var result = await _mediator.SendCommand(districtAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditDistrictRequest request)
        {
            var districtId = new Guid(request.Id);
            DistrictDto dataDistrict = await _mediator.Send(new DistrictQueryById(districtId));

            if (dataDistrict == null) return BadRequest(new ValidationResult("District not exists"));

            var districtEditCommand = new DistrictEditCommand(
               districtId,
               request.Code,
               request.Name,
               request.ShortName,
               new Guid(request.StateProvinceId),
               request.Note,
               request.Status,
               dataDistrict.CreatedBy,
               dataDistrict.CreatedDate,
               _context.GetUserId(),
               DateTime.Now
           );

            var result = await _mediator.SendCommand(districtEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var districtId = new Guid(id);
            if (await _mediator.Send(new DistrictQueryById(districtId)) == null) return BadRequest(new ValidationResult("District not exists"));

            var result = await _mediator.SendCommand(new DistrictDeleteCommand(districtId));

            return Ok(result);
        }
    }
}
