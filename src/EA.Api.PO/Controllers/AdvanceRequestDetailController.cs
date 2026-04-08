using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdvanceRequestDetailController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<AdvanceRequestDetailController> _logger;

        public AdvanceRequestDetailController(IMediatorHandler mediator, ILogger<AdvanceRequestDetailController> logger)
        {
            _mediator = mediator;
            _logger = logger;

        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new AdvanceRequestDetailPagingQuery(request.Keyword, request.Status, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

    }
}
