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
    public class PaymentMethodController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PaymentMethodController> _logger;
        public PaymentMethodController(IMediatorHandler mediator, ILogger<PaymentMethodController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List PaymentMethod</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _mediator.Send(new PaymentMethodQueryAll());
            return Ok(result);
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxPaymentMethodRequest request)
        {
            var result = await _mediator.Send(new PaymentMethodQueryListBox(request.OrganizationId, request.Status, request.Keyword));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingPaymentMethodRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;

            PaymentMethodPagingQuery query = new PaymentMethodPagingQuery(request.Keyword, request.Status, pageSize, pageIndex);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPaymentMethodRequest request)
        {
            var groupCategoryAddCommand = new PaymentMethodAddCommand(
              Guid.NewGuid(),
              request.OrganizationId,
              request.Code,
              request.Name,
              request.Description,
              request.Status,
              request.DisplayOrder
          );
            var result = await _mediator.SendCommand(groupCategoryAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPaymentMethodRequest request)
        {
            var groupCategoryEditCommand = new PaymentMethodEditCommand(
               new Guid(request.Id),
                 request.OrganizationId,
               request.Code,
               request.Name,
               request.Description,
               request.Status,
               request.DisplayOrder
           );

            var result = await _mediator.SendCommand(groupCategoryEditCommand);

            return Ok(result);
        }

        /// <summary>
        /// Cập nhật xắp sếp
        /// </summary>
        /// <param name="request">Thông  tin</param>
        /// <returns>notification</returns>
        [HttpPut("sort")]
        public async Task<IActionResult> Sort([FromBody] EditPaymentMethodSortRequest request)
        {
       
            var datas = request.ListGui.Select(x => new PaymentMethodSortDto
            {
                Id = x.Id,
                SortOrder = x.SortOrder
            });

            var data = new EditPaymentMethodSortCommand(datas);

            var result = await _mediator.SendCommand(data);
            return Ok();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediator.SendCommand(new PaymentMethodDeleteCommand(new Guid(id)));

            return Ok(result);
        }
    }
}
