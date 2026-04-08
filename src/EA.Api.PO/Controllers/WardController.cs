using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WardController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<WardController> _logger;
        public WardController(IMediatorHandler mediator, IContextUser context, ILogger<WardController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> Get(string? districtId)
        {
            var result = await _mediator.Send(new WardQueryCombobox(districtId));
            return Ok(result);
        }

        [HttpGet("get-list-have-active")]
        public async Task<IActionResult> GetListHaveActive()
        {
            var result = await _mediator.Send(new WardQueryHaveActive());
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingFilterRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / request.Top) + 1;
            WardPagingQuery query = new WardPagingQuery(request.Keyword, request.Status, pageSize, pageIndex, request.ParentId);

            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddWardRequest request)
        {
            var wardAddCommand = new WardAddCommand(
              Guid.NewGuid(),
              request.Code,
               request.Name,
               request.ShortName,
               new Guid(request.DistrictId),
               request.Note,
              1,
              _context.GetUserId(),
              DateTime.Now
          );
            var result = await _mediator.SendCommand(wardAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditWardRequest request)
        {
            var wardId = new Guid(request.Id);
            WardDto dataWard = await _mediator.Send(new WardQueryById(wardId));

            if (dataWard == null) return BadRequest(new ValidationResult("Ward not exists"));

            var wardEditCommand = new WardEditCommand(
               wardId,
               request.Code,
               request.Name,
               request.ShortName,
               new Guid(request.DistrictId),
               request.Note,
               request.Status,
               dataWard.CreatedBy,
               dataWard.CreatedDate,
               _context.GetUserId(),
               DateTime.Now
           );

            var result = await _mediator.SendCommand(wardEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var wardId = new Guid(id);
            if (await _mediator.Send(new WardQueryById(wardId)) == null) return BadRequest(new ValidationResult("Ward not exists"));

            var result = await _mediator.SendCommand(new WardDeleteCommand(wardId));

            return Ok(result);
        }
    }
}
