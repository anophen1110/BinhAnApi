using EA.Api.PO.ViewModels;
using EA.Application.PO.Queries;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ExcelController> _logger;
        public ExcelController(IMediatorHandler mediator, IContextUser context, ILogger<ExcelController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }
        [HttpPost("get-info-sheet")]
        public async Task<IActionResult> GetInforSheet([FromForm] ExcelLoadInfoSheetRequest request)
        {

            var data = new ExcelQueryGetInfoSheet(request.File);
            var result = await _mediator.Send(data);

            return Ok(result);
        }
        [HttpPost("get-info-column")]
        public async Task<IActionResult> GetInforColumn([FromForm] ExcelLoadInfoColumnRequest request)
        {

            var data = new ExcelQueryGetInfoColumn(request.File, request.SheetId, request.HeaderRow);
            var result = await _mediator.Send(data);

            return Ok(result);
        }
    }
}
