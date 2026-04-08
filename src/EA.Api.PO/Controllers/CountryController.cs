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
    public class CountryController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<CountryController> _logger;
        public CountryController(IMediatorHandler mediator, IContextUser context, ILogger<CountryController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-list")]
        public async Task<IActionResult> Get()
        {
            var result = await _mediator.Send(new CountryQueryComboBox());
            return Ok(result);
        }

        [HttpGet("get-list-have-active")]
        public async Task<IActionResult> GetListHaveActive()
        {
            var result = await _mediator.Send(new CountryQueryHaveActive());
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingFilterRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;

            CountryPagingQuery query = new CountryPagingQuery(request.Keyword, request.Status, pageSize, pageIndex);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddCountryRequest request)
        {
            var countryAddCommand = new CountryAddCommand(
              Guid.NewGuid(),
              request.Code,
              request.Name,
              request.ShortName,
              request.LocalName,
              request.Note,
              request.DisplayOrder,
              1,
              _context.GetUserId(),
              DateTime.Now
          );
            var result = await _mediator.SendCommand(countryAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditCountryRequest request)
        {
            var countryId = new Guid(request.Id);
            CountryDto dataCountry = await _mediator.Send(new CountryQueryById(countryId));

            if (dataCountry == null) return BadRequest(new ValidationResult("Country not exists"));

            var countryEditCommand = new CountryEditCommand(
               countryId,
               request.Code,
               request.Name,
               request.ShortName,
               request.LocalName,
               request.Note,
               request.DisplayOrder,
               request.Status,
               dataCountry.CreatedBy,
               dataCountry.CreatedDate,
               _context.GetUserId(),
               DateTime.Now
           );

            var result = await _mediator.SendCommand(countryEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var countryId = new Guid(id);
            if (await _mediator.Send(new CountryQueryById(countryId)) == null) return BadRequest(new ValidationResult("Country not exists"));

            var result = await _mediator.SendCommand(new CountryDeleteCommand(countryId));

            return Ok(result);
        }
    }
}
