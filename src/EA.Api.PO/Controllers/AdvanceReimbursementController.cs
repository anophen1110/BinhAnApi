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
using EA.Domain.PO.Models;
using Newtonsoft.Json;

namespace EA.Api.PO.Controllers
{
    /// <summary>
    /// Khai báo CRUD cho các danh mục trạng thái dùng cho hệ thống PO
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AdvanceReimbursementController : Controller
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<AdvanceReimbursementController> _logger;
        public AdvanceReimbursementController(IMediatorHandler mediator, IContextUser context, ILogger<AdvanceReimbursementController> logger)
        {
            _mediator = mediator;
            _logger = logger;
            _context = context;
        }
        /// <summary>
        /// Lấy thông tin 
        /// </summary>
        /// <param name="id">Thông tin</param>
        /// <returns>Asset</returns>
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var rs = await _mediator.Send(new AdvanceReimbursementQueryById(id));
                return Ok(rs);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <returns>List ShippingMethod</returns>
        [ProducesResponseType(typeof(AdvanceReimbursementDto), 200)]
        [ProducesResponseType(500)]
        [HttpGet("get-list")]
        public async Task<IActionResult> GetList()
        {
            try
            {
                var _result = await _mediator.Send(new AdvanceReimbursementQueryAll());
                return Ok(_result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
        [HttpGet("get-listbox")]
        public async Task<IActionResult> Get([FromQuery] ListBoxAdvanceReimbursementRequest request)
        {
            var result = await _mediator.Send(new AdvanceReimbursementQueryListBox(request.Status, request.Keyword));
            return Ok(result);
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] AddAdvanceReimbursementRequest request)
        {
            try
            {
                var _id = Guid.NewGuid();
                int UsedStatus = 1;
                var Code = request.Code;
                if (request.IsAuto == true)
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
                if (request.Date is not null)
                {
                    request.Date = Convert.ToDateTime(request.Date).ToLocalTime();
                }
                var _createName = _context.UserClaims.FullName;
                var detail = request.Detail?.Select(x => new AdvanceReimbursementDetailDto()
                {
                    Id = Guid.NewGuid(),
                    AdvanceReimbursementId = _id,
                    AdvanceRequestId = x.AdvanceRequestId,
                    AdvanceRequestCode = x.AdvanceRequestCode,
                    AdvanceRequestDetailId = x.AdvanceRequestDetailId,
                    VendorId = x.VendorId,
                    VendorCode = x.VendorCode,
                    VendorName = x.VendorName,
                    BankId = x.BankId,
                    BankCode = x.BankCode,
                    BankName = x.BankName,
                    AccountNumber = x.AccountNumber,
                    AccountName = x.AccountName,
                    PaymentMethodId = x.PaymentMethodId,
                    PaymentMethodName = x.PaymentMethodName,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    InvoiceNumber = x.InvoiceNumber,
                    InvoiceDate = x.InvoiceDate,
                    Description = x.Description,
                    AmountAdvance = x.AmountAdvance,
                    Amount = x.Amount,
                    AmountVariance = x.AmountVariance,
                    Note = x.Note,
                    TextField1 = x.TextField1,
                    TextField2 = x.TextField2,
                    TextField3 = x.TextField3,
                    TextField4 = x.TextField4,
                    TextField5 = x.TextField5,
                    TextField6 = x.TextField6,
                    TextField7 = x.TextField7,
                    TextField8 = x.TextField8,
                    TextField9 = x.TextField9,
                    TextField10 = x.TextField10,
                    DecimalField1 = x.DecimalField1,
                    DecimalField2 = x.DecimalField2,
                    DecimalField3 = x.DecimalField3,
                    DecimalField4 = x.DecimalField4,
                    DecimalField5 = x.DecimalField5,
                    IntField1 = x.IntField1,
                    IntField2 = x.IntField2,
                    IntField3 = x.IntField3
                }).ToList();
                var _addCommand = new AdvanceReimbursementAddCommand(
                    _id,
                    request.Code,
                    request.EmployeeId,
                    request.EmployeeCode,
                    request.EmployeeName,
                    request.CurrencyCode,
                    request.ExchangeRate,
                    request.Calculation,
                    request.AmountAdvance,
                    request.Date,
                    request.Amount,
                    request.Description,
                    request.Note,
                    request.Status,
                    _context.GetUserId(),
                    DateTime.Now,
                    _createName,
                    _context.GetUserId(),
                    DateTime.Now,
                    _createName,
                    JsonConvert.SerializeObject(request.Files),
                    request.CurrentProcessCode,
                    request.CurrentProcessName,
                    request.Approver,
                    request.ApproverId,
                    request.WatcherId,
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
                    request.IntField3,
                    request.BitField1,
                    request.BitField2,
                    request.BitField3,
                    request.IsTransferProcess,
                    request.HasWorkflow,
                    detail
              );
                var _result = await _mediator.SendCommand(_addCommand);
                return Ok(_result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditAdvanceReimbursementRequest request)
        {
            try
            {
                AdvanceReimbursementDto dataAdvanceReimbursement = await _mediator.Send(new AdvanceReimbursementQueryById(request.Id));

                if (dataAdvanceReimbursement == null) return BadRequest(new ValidationResult("Contract Term not exists"));
                if (request.Date is not null)
                {
                    request.Date = Convert.ToDateTime(request.Date).ToLocalTime();
                }
                var detail = request.Detail?.Select(x => new AdvanceReimbursementDetailDto()
                {
                    Id = x.Id ?? Guid.NewGuid(),
                    AdvanceReimbursementId = request.Id,
                    AdvanceRequestId = x.AdvanceRequestId,
                    AdvanceRequestCode = x.AdvanceRequestCode,
                    AdvanceRequestDetailId = x.AdvanceRequestDetailId,
                    VendorId = x.VendorId,
                    VendorCode = x.VendorCode,
                    VendorName = x.VendorName,
                    BankId = x.BankId,
                    BankCode = x.BankCode,
                    BankName = x.BankName,
                    AccountNumber = x.AccountNumber,
                    AccountName = x.AccountName,
                    PaymentMethodId = x.PaymentMethodId,
                    PaymentMethodName = x.PaymentMethodName,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    InvoiceNumber = x.InvoiceNumber,
                    InvoiceDate = x.InvoiceDate,
                    Description = x.Description,
                    AmountAdvance = x.AmountAdvance,
                    Amount = x.Amount,
                    AmountVariance = x.AmountVariance,
                    Note = x.Note,
                    TextField1 = x.TextField1,
                    TextField2 = x.TextField2,
                    TextField3 = x.TextField3,
                    TextField4 = x.TextField4,
                    TextField5 = x.TextField5,
                    TextField6 = x.TextField6,
                    TextField7 = x.TextField7,
                    TextField8 = x.TextField8,
                    TextField9 = x.TextField9,
                    TextField10 = x.TextField10,
                    DecimalField1 = x.DecimalField1,
                    DecimalField2 = x.DecimalField2,
                    DecimalField3 = x.DecimalField3,
                    DecimalField4 = x.DecimalField4,
                    DecimalField5 = x.DecimalField5,
                    IntField1 = x.IntField1,
                    IntField2 = x.IntField2,
                    IntField3 = x.IntField3
                }).ToList();
                var _createName = _context.UserClaims.FullName;
                var _editCommand = new AdvanceReimbursementEditCommand(
                    request.Id,
                    request.Code,
                    request.EmployeeId,
                    request.EmployeeCode,
                    request.EmployeeName,
                    request.CurrencyCode,
                    request.ExchangeRate,
                    request.Calculation,
                    request.AmountAdvance,
                    request.Date,
                    request.Amount,
                    request.Description,
                    request.Note,
                    request.Status,
                    dataAdvanceReimbursement.CreatedBy,
                    dataAdvanceReimbursement.CreatedDate,
                    dataAdvanceReimbursement.CreatedByName,
                    _context.GetUserId(),
                    DateTime.Now,
                    _createName,
                    JsonConvert.SerializeObject(request.Files),
                    request.CurrentProcessCode,
                    request.CurrentProcessName,
                    request.Approver,
                    request.ApproverId,
                    request.WatcherId,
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
                    request.IntField3,
                    request.BitField1,
                    request.BitField2,
                    request.BitField3,
                    request.IsTransferProcess,
                    request.HasWorkflow,
                    detail
               );

                var _result = await _mediator.SendCommand(_editCommand);

                return Ok(_result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(ResValidationResult), 200)]
        [ProducesResponseType(500)]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var _id = new Guid(id);
                if (await _mediator.Send(new AdvanceReimbursementQueryById(_id)) == null) return BadRequest(new ValidationResult("Contract Term not exists"));

                var _result = await _mediator.SendCommand(new AdvanceReimbursementDeleteCommand(_id));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
        [HttpPut("update-status")]
        public async Task<IActionResult> Put([FromBody] UpdateAdvanceReimbursementStatusRequest request)
        {
            try
            {
                AdvanceReimbursementDto item = await _mediator.Send(new AdvanceReimbursementQueryById(request.Id));
                if (item == null) return BadRequest(new ValidationResult("AdvanceReimbursement not exists"));
                var cmd = new AdvanceReimbursementStatusCommand(
                    request.Id,
                    request.Status
               );

                var result = await _mediator.SendCommand(cmd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }
    }
}
