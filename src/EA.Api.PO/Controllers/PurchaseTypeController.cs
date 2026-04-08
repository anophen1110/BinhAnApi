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
    public class PurchaseTypeController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseTypeController> _logger;
        public PurchaseTypeController(IMediatorHandler mediator, ILogger<PurchaseTypeController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List PurchaseType</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var result = await _mediator.Send(new PurchaseTypeQueryAll());
            return Ok(result);
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxPurchaseTypeRequest request)
        {
            var result = await _mediator.Send(new PurchaseTypeQueryListBox(request.Status, request.Keyword));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Paging([FromQuery] PagingPurchaseTypeRequest request)
        {
            var pageSize = request.Top;
            var pageIndex = (request.Skip / (request.Top == 0 ? 10 : request.Top)) + 1;

            PurchaseTypePagingQuery query = new PurchaseTypePagingQuery(request.Keyword, request.Status, pageSize, pageIndex);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPurchaseTypeRequest request)
        {
            var groupCategoryAddCommand = new PurchaseTypeAddCommand(
              Guid.NewGuid(),
              request.OrganizationId,
              request.Code,
              request.Type,
              request.Name,
              request.Description,
              request.Status,
              request.DisplayOrder
          );
            var result = await _mediator.SendCommand(groupCategoryAddCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseTypeRequest request)
        {
            var groupCategoryEditCommand = new PurchaseTypeEditCommand(
               new Guid(request.Id),
               request.Code,
               request.Type,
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
        public async Task<IActionResult> Sort([FromBody] EditPurchaseTypeSortRequest request)
        {
            foreach (var item in request.ListGui)
            {
                var PurchaseType = await _mediator.Send(new PurchaseTypeQueryById(item.Id));
                if (PurchaseType == null)
                {
                    return BadRequest(new ValidationResult("PurchaseType not exists"));
                }
            }

            var datas = request.ListGui.Select(x => new PurchaseTypeSortDto
            {
                Id = x.Id,
                SortOrder = x.SortOrder
            });

            var data = new EditPurchaseTypeSortCommand(datas);

            var result = await _mediator.SendCommand(data);
            return Ok();
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _mediator.SendCommand(new PurchaseTypeDeleteCommand(new Guid(id)));

            return Ok(result);
        }
    }
}
