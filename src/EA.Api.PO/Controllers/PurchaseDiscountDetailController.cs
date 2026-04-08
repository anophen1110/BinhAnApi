using EA.Api.PO.ViewModels;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseDiscountDetailController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        public PurchaseDiscountDetailController ( IMediatorHandler mediator )
        {
            _mediator = mediator;
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult ( [FromQuery] FilterQuery request )
        {
            var query = new PurchaseDiscountProductPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel ( [FromForm] ValidateExcelPurchaseDiscountDetail request )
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

            var data = new ValidateExcelPurchaseDiscountDetailQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        listField);
            var result = await _mediator.Send(data);
            return Ok(result);
        }
    }


}
