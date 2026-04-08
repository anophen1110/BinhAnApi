using DocumentFormat.OpenXml.Office2010.Excel;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestAquoteController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<RequestAquoteController> _logger;
        public RequestAquoteController(IMediatorHandler mediator, IContextUser context, ILogger<RequestAquoteController> logger)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] FilterQuery request)
        {
            var query = new RequestAquotePagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] RequestAquoteRequest request)
        {
            int UsedStatus = 1;
            var code = request.Code;
            var moduleCode = ResourceCodeDefine.YeuCauBaoGia;
            if (request.IsAuto == 1)
            {
                code = await _mediator.Send(new GetCodeQuery(moduleCode, UsedStatus));
            }
            else
            {
                var useCodeCommand = new UseCodeCommand(
                    moduleCode,
                    code
                    );
                _mediator.SendCommand(useCodeCommand);
            }

            var id = Guid.NewGuid();
            var details = request.Details.Select((x, i) =>
            {
                x.Id = Guid.NewGuid();
                x.RequestAquoteId = id;
                x.DisplayOrder = i;
                return x;
            }).ToList();
            var RequestAquoteAddCommand = new RequestAquoteAddCommand(
                id,
                code,
                request.Phone,
                request.Email,
                request.DepartmentName,
                request.Note,
                request.Status,
                request.Priority,
                request.CompletionConfirmationDate,
                request.ActualCompletionDate,
                request.RequestDate,
                request.RequestDeadlineDate,
                details,
                JsonConvert.SerializeObject(request.Files)
            );
            var result = await _mediator.SendCommand(RequestAquoteAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] RequestAquoteRequest request)
        {
            Guid id = (Guid)request.Id;
            RequestAquoteDto dataRequestAquote = await _mediator.Send(new RequestAquoteQueryById(id));

            if (dataRequestAquote == null) return BadRequest(new ValidationResult("RequestAquote not exists"));
            var details = request.Details.Select((x, i) =>
            {
                x.Id = (x.Id != null && x.Id != Guid.Empty) ? x.Id : Guid.NewGuid();
                x.RequestAquoteId = id;
                x.DisplayOrder = i;
                return x;
            }).ToList();
            var RequestAquoteEditCommand = new RequestAquoteEditCommand(
               id,
                request.Code,
                request.Phone,
                request.Email,
                request.DepartmentName,
                request.Note,
                request.Status,
                request.Priority,
                request.CompletionConfirmationDate,
                request.ActualCompletionDate,
                request.RequestDate,
                request.RequestDeadlineDate,
                details,
                JsonConvert.SerializeObject(request.Files)
           );

            var result = await _mediator.SendCommand(RequestAquoteEditCommand);

            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var RequestAquoteId = new Guid(id);
            if (await _mediator.Send(new RequestAquoteQueryById(RequestAquoteId)) == null) return BadRequest(new ValidationResult("RequestAquote not exists"));

            var result = await _mediator.SendCommand(new RequestAquoteDeleteCommand(RequestAquoteId));

            return Ok(result);
        }
    }
}
