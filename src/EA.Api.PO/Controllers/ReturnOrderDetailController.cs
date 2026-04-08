using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnOrderDetailController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        public ReturnOrderDetailController (IMediatorHandler mediator)
        {
            _mediator = mediator;

        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult ( [FromQuery] FilterQuery request )
        {
            var query = new ReturnOrderProductPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
