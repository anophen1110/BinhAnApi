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
using System.Xml.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentTermController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PaymentTermController> _logger;
        public PaymentTermController(IMediatorHandler mediator, ILogger<PaymentTermController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy thông tin 
        /// </summary>
        /// <param name="id">Thông tin</param>
        /// <returns>PaymentTerm</returns>
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var rs = await _mediator.Send(new PaymentTermQueryById(id));
            return Ok(rs);
        }

        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List PaymentTerm</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _mediator.Send(new PaymentTermQueryAll());
            return Ok(result);
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxPaymentTermRequest request)
        {
            var result = await _mediator.Send(new PaymentTermQueryListBox(request.Status, request.Keyword, request.OrganizationId));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PaymentTermRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;

            var query = new PaymentTermPagingQuery(request.Keyword, request.Status, pageSize, pageIndex);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] AddPaymentTermRequest request)
        {
            var data = new AddPaymentTermCommand(
                Guid.NewGuid(),
              request.OrganizationId,
                request.Code,
                request.Name,
                request.Description,
                request.Day,
                request.Value,
                request.Percent,
                request.Status
            );

            var result = await _mediator.SendCommand(data);
            return Ok(result);
        }

        /// <summary>
        /// Cập nhật thông tin
        /// </summary>
        /// <param name="request">Thông  tin</param>
        /// <returns>PaymentTerm</returns>
        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPaymentTermRequest request)
        {
            var PaymentTerm = await _mediator.Send(new PaymentTermQueryById(request.Id));
            if (PaymentTerm == null)
            {
                return BadRequest(new ValidationResult("Payment Term not exists"));
            }

            var data = new EditPaymentTermCommand(
                request.Id,
              request.OrganizationId,
                request.Code,
                request.Name,
                request.Description,
                request.Day,
                request.Value,
                request.Percent,
                request.Status
           );

            var result = await _mediator.SendCommand(data);
            return Ok(result);
        }

        /// <summary>
        /// xoá
        /// </summary>
        /// <param name="id">Mã</param>
        /// <returns>PaymentTerm</returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var PaymentTerm = await _mediator.Send(new PaymentTermQueryById(id));

            if (PaymentTerm == null)
            {
                return BadRequest(new ValidationResult("Payment Term not exists"));
            }

            var data = new DeletePaymentTermCommand(id);

            var result = await _mediator.SendCommand(data);

            return Ok(result);
        }
    }
}
