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
    public class StateProvinceController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<StateProvinceController> _logger;
        public StateProvinceController(IMediatorHandler mediator, IContextUser context, ILogger<StateProvinceController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> Get(string? countryId)
        {
            var result = await _mediator.Send(new StateProvinceQueryCombobox(countryId));
            return Ok(result);
        }

        [HttpGet("get-list-have-active")]
        public async Task<IActionResult> GetListHaveActive()
        {
            var result = await _mediator.Send(new StateProvinceQueryHaveActive());
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingFilterRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / request.Top) + 1;

            StateProvincePagingQuery query = new StateProvincePagingQuery(request.Keyword, request.Status, pageSize, pageIndex, request.ParentId);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddStateProvinceRequest request)
        {
            var stateProvinceAddCommand = new StateProvinceAddCommand(
              Guid.NewGuid(),
              request.Code,
              request.Name,
              request.ShortName,
              new Guid(request.CountryId),
              request.Note,
              1,
              _context.GetUserId(),
              DateTime.Now
          );
            var result = await _mediator.SendCommand(stateProvinceAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditStateProvinceRequest request)
        {
            var stateProvinceId = new Guid(request.Id);
            if (await _mediator.Send(new StateProvinceQueryById(stateProvinceId)) == null) return BadRequest(new ValidationResult("StateProvince not exists"));

            StateProvinceDto dataStateProvince = await _mediator.Send(new StateProvinceQueryById(stateProvinceId));

            if (dataStateProvince == null) return BadRequest(new ValidationResult("StateProvince not exists"));

            var stateProvinceEditCommand = new StateProvinceEditCommand(
               stateProvinceId,
             request.Code,
              request.Name,
              request.ShortName,
              new Guid(request.CountryId),
              request.Note,
               request.Status,
               dataStateProvince.CreatedBy,
               dataStateProvince.CreatedDate,
               _context.GetUserId(),
               DateTime.Now
           );

            var result = await _mediator.SendCommand(stateProvinceEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var stateProvinceId = new Guid(id);
            if (await _mediator.Send(new StateProvinceQueryById(stateProvinceId)) == null) return BadRequest(new ValidationResult("StateProvince not exists"));

            var result = await _mediator.SendCommand(new StateProvinceDeleteCommand(stateProvinceId));

            return Ok(result);
        }
    }
}
