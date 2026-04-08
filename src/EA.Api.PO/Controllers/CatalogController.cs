using Aspose.Words;
using Aspose.Words.Reporting;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using System.Xml;


namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<CatalogController> _logger;

        public CatalogController(IMediatorHandler mediator,
            ILogger<CatalogController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }


        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] PagingFilterRequest request)
        {
            var result = await _mediator.Send(new CatalogQueryComboBox(request.Status, request.Type));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new CatalogPagingFilterQuery(request.Keyword, request.TypeRecord, request.Status, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var rs = await _mediator.Send(new CatalogQueryById(id));
            return Ok(rs);
        }
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddCatalogRequest request)
        {
            var item = new CatalogAddCommand(
                Guid.NewGuid(),
                request.OrganizationId,
                request.Code,
                request.Name,
                request.Status,
                request.Description,
                request.Type,
              request.CheckBoxA,
              request.CheckBoxB
            );
            var result = await _mediator.SendCommand(item);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditCatalogRequest request)
        {
            var item = new CatalogEditCommand(
                request.Id,
                request.OrganizationId,
                request.Code,
                request.Name,
                request.Status,
                request.Description,
                request.Type,
              request.CheckBoxA,
              request.CheckBoxB
            );
            var result = await _mediator.SendCommand(item);
            return Ok(result);
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _mediator.Send(new CatalogQueryById(id));
            if (item == null) return BadRequest(new ValidationResult("Code not exists"));
            var result = await _mediator.SendCommand(new CatalogDeleteCommand(id));
            return Ok(result);
        }
    }
}
