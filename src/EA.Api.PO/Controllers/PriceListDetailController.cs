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
    public class PriceListDetailController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PriceListDetailController> _logger;
        public PriceListDetailController(IMediatorHandler mediator, IContextUser context, ILogger<PriceListDetailController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }
        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel([FromForm] ValidateExcelPLDetail request)
        {
            List<ExcelValidateField> listField = new List<ExcelValidateField>();

            var stringProps = request
               .GetType()
               .GetProperties()
               .Where(p => p.Name != "HeaderRow" && (Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType) == typeof(int));
            foreach (var item in stringProps)
            {
                listField.Add(new ExcelValidateField() { Field = item.Name, IndexColumn = (int?)item.GetValue(request) });
            };

            var data = new ValidateExcelPLDetailQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        listField);
            var result = await _mediator.Send(data);
            return Ok(result);
        }

        [HttpGet("get-by-itemid/{id}")]
        public async Task<IActionResult> GetDetail(string id)
        {
            var Id = new Guid(id);
            PriceListDetailQueryByItemId queryById = new PriceListDetailQueryByItemId(Id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

    }
}
