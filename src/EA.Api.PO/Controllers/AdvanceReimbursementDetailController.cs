using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using EA.Application.PO.Queries;
using DocumentFormat.OpenXml.Office2010.Excel;
using EA.Application.PO.Commands;
using EA.NetDevPack.Context;
using EA.Api.PO.ViewModels;
using EA.Application.PO.DTOs;
using System.ComponentModel.DataAnnotations;
using ResValidationResult = FluentValidation.Results.ValidationResult;

namespace EA.Api.PO.Controllers
{
    /// <summary>
    /// Khai báo CRUD cho các danh mục trạng thái dùng cho hệ thống PO
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AdvanceReimbursementDetailController : Controller
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<AdvanceReimbursementDetailController> _logger;
        public AdvanceReimbursementDetailController(IMediatorHandler mediator, IContextUser context, ILogger<AdvanceReimbursementDetailController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [ProducesResponseType(typeof(AdvanceReimbursementDetailDto), 200)]
        [ProducesResponseType(500)]
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            var _result = await _mediator.Send(new AdvanceReimbursementDetailQueryAll());
            return Ok(_result);
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] AddAdvanceReimbursementDetailRequest request)
        {
            var _createName = _context.UserClaims.FullName;
            var _addCommand = new AdvanceReimbursementDetailAddCommand(
                Guid.NewGuid(),
                request.AdvanceRequestId,
                request.AdvanceRequestCode,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.AccountNumber,
                request.AccountName,
                request.PaymentMethodId,
                request.PurchaseOrderCode,
                request.InvoiceNumber,
                request.InvoiceDate,
                request.Description,
                request.AmountAdvance,
                request.Amount,
                request.AmountVariance,
                request.Note,
                _context.GetUserId(),
                DateTime.Now,
                _createName,
                _context.GetUserId(),
                DateTime.Now,
                _createName,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                request.TextField6,
                request.TextField7,
                request.TextField8,
                request.TextField9,
                request.TextField10,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.IntField1,
                request.IntField2,
                request.IntField3
          );
            var _result = await _mediator.SendCommand(_addCommand);
            return Ok(_result);
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPut("update")]
        public async Task<IActionResult> Put([FromBody] EditAdvanceReimbursementDetailRequest request)
        {
            var _id = (Guid)request.Id;
            AdvanceReimbursementDetailDto dataAdvanceReimbursementDetail = await _mediator.Send(new AdvanceReimbursementDetailQueryById(_id));

            if (dataAdvanceReimbursementDetail == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _createName = _context.UserClaims.FullName;
            var _editCommand = new AdvanceReimbursementDetailEditCommand(
                _id,
                request.AdvanceRequestId,
                request.AdvanceRequestCode,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.BankId,
                request.BankCode,
                request.BankName,
                request.AccountNumber,
                request.AccountName,
                request.PaymentMethodId,
                request.PurchaseOrderCode,
                request.InvoiceNumber,
                request.InvoiceDate,
                request.Description,
                request.AmountAdvance,
                request.Amount,
                request.AmountVariance,
                request.Note,
                dataAdvanceReimbursementDetail.CreatedBy,
                dataAdvanceReimbursementDetail.CreatedDate,
                dataAdvanceReimbursementDetail.CreatedByName,
                _context.GetUserId(),
                DateTime.Now,
                _createName,
                request.TextField1,
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                request.TextField6,
                request.TextField7,
                request.TextField8,
                request.TextField9,
                request.TextField10,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.IntField1,
                request.IntField2,
                request.IntField3
           );

            var _result = await _mediator.SendCommand(_editCommand);

            return Ok(_result);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(string id)
        {
            var _id = new Guid(id);
            if (await _mediator.Send(new AdvanceReimbursementDetailQueryById(_id)) == null) return BadRequest(new ValidationResult("Contract Term not exists"));

            var _result = await _mediator.SendCommand(new AdvanceReimbursementDetailDeleteCommand(_id));

            return Ok(_result);
        }
    }
}
