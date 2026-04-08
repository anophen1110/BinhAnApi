using EA.Domain.po.Interfaces;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using EA.Application.po.Queries;
using DocumentFormat.OpenXml.Office2010.Excel;
using EA.Application.po.Commands;
using EA.NetDevPack.Context;
using EA.Api.PO.ViewModels;
using EA.Application.po.DTOs;
using System.ComponentModel.DataAnnotations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using EA.Domain.po.Models;
using Microsoft.IdentityModel.Tokens;
using EA.Application.PO.Queries;
using EA.Application.PO.Commands;
using Newtonsoft.Json;

namespace EA.Api.po.Controllers
{
    /// <summary>
    /// Khai báo CRUD cho các danh mục trạng thái dùng cho hệ thống po
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseRecommendController : Controller
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseRecommendController> _logger;
        public PurchaseRecommendController(IMediatorHandler mediator, IContextUser context, ILogger<PurchaseRecommendController> logger)
        {
            _context = context;
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var _result = await _mediator.Send(new PurchaseRecommendQuery());
            return Ok(_result);
        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var PurchaseRecommendId = new Guid(id);
            PurchaseRecommendQueryById queryById = new PurchaseRecommendQueryById(PurchaseRecommendId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] AddPurchaseRecommendRequest request)
        {
            int UsedStatus = 1;
            var Code = request.Code;
            if (request.IsAuto)
            {
                Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
            }
            else
            {
                var useCodeCommand = new UseCodeCommand(
                    request.ModuleCode,
                    Code
                    );
                _mediator.SendCommand(useCodeCommand);
            }
            var _createName = _context.UserClaims.FullName;
            var purchaseRecommendId = Guid.NewGuid();
            var Id = Guid.NewGuid();
            var addDetail = request.details?.Select(x => new PurchaseRecommendDetailDto()
            {
              Id = Id,
              PurchaseRecommendId = purchaseRecommendId,
              PurchaseRequestDetailId = x.PurchaseRequestDetailId,
              QuantityRecommende = x.QuantityRecommende,
              Note = x.Note,
              VendorId1 = x.VendorId1,
              VendorName1 = x.VendorName1,
              UnitPrice1 = x.UnitPrice1,
              Note1 = x.Note1,
              VendorId2 = x.VendorId2,
              VendorName2 = x.VendorName2,
              UnitPrice2 = x.UnitPrice2,
              Note2 = x.Note2,
              VendorId3 = x.VendorId3,
              VendorName3 = x.VendorName3,
              UnitPrice3 = x.UnitPrice3,
              Note3 = x.Note3,
              Checkbox1 = x.Checkbox1,
              Checkbox2 = x.Checkbox2,
              Checkbox3 = x.Checkbox3,
              CreatedBy = x.CreatedBy,
              CreatedDate = x.CreatedDate,
              UpdatedBy = x.UpdatedBy,
              UpdatedDate = x.UpdatedDate,
              CreatedByName = x.CreatedByName,
              UpdatedByName = x.UpdatedByName,
              DisplayOrder = x.DisplayOrder
            }).ToList();
            var _addCommand = new PurchaseRecommendAddCommand(
              purchaseRecommendId,
              request.Code,
              request.Date,
              request.CurrencyCode,
              request.CurrencyName,
              request.TypeWorkflow,
              request.Status,
              request.Note,
              request.OrganizationId,
              JsonConvert.SerializeObject(request.Files),
              _context.GetUserId(),
              request.CreatedDate,
              _createName,
              request.IsTransferProcess,
              request.HasWorkflow,
              addDetail
          );
            var _result = await _mediator.SendCommand(_addCommand);
            return Ok(_result);
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseRecommendRequest request)
        {
            var _id = new Guid(request.Id);
            PurchaseRecommendDto dataPurchaseRecommend = await _mediator.Send(new PurchaseRecommendQueryById(_id));

            if (dataPurchaseRecommend == null) return BadRequest(new ValidationResult("Contract Term not exists"));
            var addDetail = request.details?.Select(x => new PurchaseRecommendDetailDto()
            {
                Id = !string.IsNullOrEmpty(x.Id) ? new Guid(x.Id) : Guid.Empty,
                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                QuantityRecommende = x.QuantityRecommende,
                Note = x.Note,
                VendorId1 = x.VendorId1,
                VendorName1 = x.VendorName1,
                UnitPrice1 = x.UnitPrice1,
                Note1 = x.Note1,
                VendorId2 = x.VendorId2,
                VendorName2 = x.VendorName2,
                UnitPrice2 = x.UnitPrice2,
                Note2 = x.Note2,
                VendorId3 = x.VendorId3,
                VendorName3 = x.VendorName3,
                UnitPrice3 = x.UnitPrice3,
                Note3 = x.Note3,
                Checkbox1 = x.Checkbox1,
                Checkbox2 = x.Checkbox2,
                Checkbox3 = x.Checkbox3,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                CreatedByName = x.CreatedByName,
                UpdatedByName = x.UpdatedByName,
            }).ToList();
            var detailIds = request.details?.Where(f => !string.IsNullOrEmpty(f.Id))
                               .Select(f => f.Id)
                               .ToList() ?? new List<string>();

            var deleteDetail = dataPurchaseRecommend.Details
    .Where(x => !detailIds.Contains(x.Id.ToString()))
    .Select(x => new DeleteByIdDto { Id = x.Id })
    .ToList();
            var _createName = _context.UserClaims.FullName;
            var _editCommand = new PurchaseRecommendEditCommand(
                _id,
                request.Code,
                request.Date,
                request.CurrencyCode,
                request.CurrencyName,
                request.TypeWorkflow,
                request.Status,
                request.Note,
                request.OrganizationId,
                JsonConvert.SerializeObject(request.Files),
                dataPurchaseRecommend.CreatedBy,
                dataPurchaseRecommend.CreatedDate,
               _context.GetUserId(),
               DateTime.Now,
                dataPurchaseRecommend.CreatedByName,
               _createName,
                    request.IsTransferProcess,
                    request.HasWorkflow,
              addDetail,
              deleteDetail
           );

            var _result = await _mediator.SendCommand(_editCommand);

            return Ok(_result);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var _id = new Guid(id);
            if (await _mediator.Send(new PurchaseRecommendQueryById(_id)) == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _result = await _mediator.SendCommand(new PurchaseRecommendDeleteCommand(_id));

            return Ok(_result);
        }
    }
}
