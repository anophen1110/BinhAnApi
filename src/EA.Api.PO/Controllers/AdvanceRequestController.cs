using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;
using EA.NetDevPack.Utilities;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdvanceRequestController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<AdvanceRequestController> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;

        public AdvanceRequestController(IMediatorHandler mediator, ILogger<AdvanceRequestController> logger, Microsoft.AspNetCore.Hosting.IHostingEnvironment environment)
        {
            _mediator = mediator;
            _logger = logger;
            _environment = environment;
        }

        [HttpGet("po-get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            try
            {
                var result = await _mediator.Send(new AdvanceRequestQueryComboBox(request.Status));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpGet("po-paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] AdvanceRequestPaggingRequest request)
        {
            var query = new AdvanceRequestPagingQuery(request.Keyword, request.PaymentStatus, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("po-get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            try
            {
                var advanceRequestId = new Guid(id);
                AdvanceRequestQueryById queryById = new AdvanceRequestQueryById(advanceRequestId);
                var result = await _mediator.Send(queryById);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpPost("po-add")]
        public async Task<IActionResult> Add([FromBody] AddAdvanceRequestRequest request)
        {
            try
            {
                var id = Guid.NewGuid();
                int UsedStatus = 1;
                var Code = request.Code;
                if ((bool)request.IsAuto)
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
                if (request.RequestDate is not null)
                {
                    request.RequestDate = Convert.ToDateTime(request.RequestDate).ToLocalTime();
                }
                if (request.AdvanceDate is not null)
                {
                    request.AdvanceDate = Convert.ToDateTime(request.AdvanceDate).ToLocalTime();
                }


                var addDetail = request.ListDetail?.Select((d, i) =>
                {
                    d.SortOrder = i;
                    d.Id = Guid.NewGuid();
                    d.AdvanceRequestId = id;
                    d.AdvanceRequestCode = Code;
                    return d;
                }).ToList();

                var addAttach = ObjectMapper<AdvanceRequestAttachRequest, AdvanceRequestAttachDto>.MapToList<AdvanceRequestAttachDto>(request.ListAttach)
                    .Select(x =>
                    {
                        x.Id = Guid.NewGuid();
                        x.AdvanceRequestId = id;
                        x.AdvanceRequestCode = Code;
                        return x;
                    }).ToList();

                var addDeduction = request.ListDeduction?.Select(x =>
                {
                    x.Id = Guid.NewGuid();
                    x.AdvanceRequestId = id;
                    x.AdvanceRequestCode = Code;
                    return x;
                }).ToList();
                var addInvoice = request.ListInvoice?.Select(x =>
                {
                    x.Id = Guid.NewGuid();
                    x.AdvanceRequestId = id;
                    x.AdvanceRequestCode = Code;
                    return x;
                }).ToList();
                request.TotalAmountRequest =request.Type==3? request.ListDetail?.Sum(x => x.Amount): request.ListDetail?.Sum(x => x.RequestAmount)+ request.ListDetail?.Sum(x => x.DecimalField1);
                var data = new AdvanceRequestAddCommand(
                  id,
                  request.OrganizationId,
                  Code,
                  request.Type,
                  request.TypeAdvanceRequest,
                  request.PurchaseForm,
                  request.RequestDate,
                  request.AdvanceDate,
                  request.VendorId,
                  request.VendorCode,
                  request.VendorName,
                  request.VendorBankId,
                  request.VendorBankName,
                  request.VendorBankNumber,
                  request.VendorBankOwner,
                  request.DeclarationNumber,
                  request.EmployeeId,
                  request.EmployeeCode,
                  request.EmployeeName,
                  request.CurrencyCode,
                  request.ExchangeRate,
                  request.Calculation,
                  request.PaymentMethodId,
                  request.PaymentMethodCode,
                  request.PaymentMethodName,
                  request.Status,
                  request.Reason,
                  request.Note,
                  request.ObjectDeclareTax,
                  request.ObjectDeclareTaxName,
                  request.IsWarehouse,
                  request.TotalAmountRequest,
                  request.TotalAmountRequestQd,
                  request.TotalAmountAdvance,
                  request.TotalAmountAdvanceQd,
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
                  JsonConvert.SerializeObject(request.Files),
                  request.PositionId,
                  request.PositionName,
                  request.DepartmentId,
                  request.DepartmentName,
                  request.Voucher,
                  request.AdvanceType,
                  request.Form,
                  request.TypeVoucher,
                  request.PayStatus,
                  request.IsAuto,
                  request.DeliveryDate,
                  addDetail,
                  addAttach,
                  addDeduction,
                  addInvoice,
                  request.DataOption1,
request.DataOption2,
request.DataOption3,
request.DataOption4,
request.DataOption5,
request.DataOption6,
request.DataOption7,
request.DataOption8,
request.DataOption9,
request.DataOption10,
request.DataOption11,
request.DataOption12,
request.DataOption13,
request.DataOption14,
request.DataOption15,
request.DataOption16,
request.DataOption17,
request.DataOption18,
request.DataOption19,
request.DataOption20,
request.DataOption21,
request.DataOption22,
request.DataOption23,
request.DataOption24,
request.DataOption25,
request.DataOption26,
request.DataOption27,
request.DataOption28,
request.DataOption29,
request.DataOption30,
request.DataOption31,
request.DataOption32,
request.DataOption33,
request.DataOption34,
request.DataOption35,
request.DataOption36,
request.DataOption37,
request.DataOption38,
request.DataOption39,
request.DataOption40,
request.DataOption41,
request.DataOption42,
request.DataOption43,
request.DataOption44,
request.DataOption45,
request.DataOption46,
request.DataOption47,
request.DataOption48,
request.DataOption49,
request.DataOption50,
request.DataOption51,
request.DataOption52,
request.DataOption53,
request.DataOption54,
request.DataOption55,
request.DataOption56,
request.DataOption57,
request.DataOption58,
request.DataOption59,
request.DataOption60,
request.DataOption61,
request.DataOption62,
request.DataOption63,
request.DataOption64,
request.DataOption65,
request.DataOption66,
request.DataOption67,
request.DataOption68,
request.DataOption69,
request.DataOption70,
request.DataOption71,
request.DataOption72,
request.DataOption73,
request.DataOption74,
request.DataOption75,
request.DataOption76,
request.DataOption77,
request.DataOption78,
request.DataOption79,
request.DataOption80,
request.DataOption81,
request.DataOption82,
request.DataOption83,
request.DataOption84,
request.DataOption85,
request.DataOption86,
request.DataOption87,
request.DataOption88,
request.DataOption89,
request.DataOption90,
request.DataOption91,
request.DataOption92,
request.DataOption93,
request.DataOption94,
request.DataOption95,
request.DataOption96,
request.DataOption97,
request.DataOption98,
request.DataOption99,
request.DataOption100
              );
                var result = await _mediator.SendCommand(data);
                if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
                {
                    int loopTime = 5;
                    for (int j = 0; j < loopTime; j++)
                    {
                        data.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                        var res = await _mediator.SendCommand(data);
                        if (res.IsValid == true)
                        {
                            return Ok(res);
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpPut("po-edit")]
        public async Task<IActionResult> Put([FromBody] EditAdvanceRequestRequest request)
        {
            try
            {
                var id = (Guid)request.Id;
                var code = request.Code;
                var advanceRequest = await _mediator.Send(new AdvanceRequestQueryById(request.Id));
                if (advanceRequest == null) return BadRequest(new ValidationResult("AdvanceRequest not exists"));
                if (request.IsUploadFile != null && request.IsUploadFile == true)
                {
                    var advanceRequestUploadFileCommand = new AdvanceRequestUploadFileCommand(id, JsonConvert.SerializeObject(request.Files));
                    var rs = await _mediator.SendCommand(advanceRequestUploadFileCommand);
                    return Ok(rs);
                }
                if (request.RequestDate is not null)
                {
                    request.RequestDate = Convert.ToDateTime(request.RequestDate).ToLocalTime();
                }
                if (request.AdvanceDate is not null)
                {
                    request.AdvanceDate = Convert.ToDateTime(request.AdvanceDate).ToLocalTime();
                }
                var i = 1;
                foreach (var item in request.ListDetail)
                {
                    item.SortOrder = i;
                    i++;
                }

                var listEdit = request.ListDetail?.Where(x => x.Id != null && x.Id != Guid.Empty).Select(x => 
                {
                    x.Id = x.Id;
                    x.AdvanceRequestId = id;
                    x.AdvanceRequestCode = code;
                    return x;
                }).ToList();

                var listAdd = request.ListDetail?.Where(x => x.Id == null || x.Id == Guid.Empty).Select(x => 
                {
                    x.Id = Guid.NewGuid();
                    x.AdvanceRequestId = id;
                    x.AdvanceRequestCode = code;
                    return x;
                }).ToList();

                var addAttach = ObjectMapper<AdvanceRequestAttachRequest, AdvanceRequestAttachDto>.MapToList<AdvanceRequestAttachDto>(request.ListAttach)
                   .Select(x =>
                   {
                       x.Id = x.Id;
                       x.AdvanceRequestId = id;
                       x.AdvanceRequestCode = code;
                       return x;
                   }).ToList();


                var addDeduction = request.ListDeduction?.Select(x => new AdvanceRequestDeductionDto()
                {
                    Id = x.Id,
                    AdvanceRequestId = id,
                    AdvanceRequestCode = request.Code,
                    VoucherTypeId = x.VoucherTypeId,
                    VoucherTypeCode = x.VoucherTypeCode,
                    VoucherTypeName = x.VoucherTypeName,
                    VoucherNumber = x.VoucherNumber,
                    VoucherDate = x.VoucherDate,
                    Amount = x.Amount,
                    Note = x.Note,
                    SortOrder = x.SortOrder,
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
                    TextField11 = x.TextField11,
                    TextField12 = x.TextField12,
                    TextField13 = x.TextField13,
                    TextField14 = x.TextField14,
                    TextField15 = x.TextField15,
                    DecimalField1 = x.DecimalField1,
                    DecimalField2 = x.DecimalField2,
                    DecimalField3 = x.DecimalField3,
                    DecimalField4 = x.DecimalField4,
                    DecimalField5 = x.DecimalField5,
                    DecimalField6 = x.DecimalField6,
                    DecimalField7 = x.DecimalField7,
                    DecimalField8 = x.DecimalField8,
                    DecimalField9 = x.DecimalField9,
                    DecimalField10 = x.DecimalField10,
                    IntField1 = x.IntField1,
                    IntField2 = x.IntField2,
                    IntField3 = x.IntField3,
                    IntField4 = x.IntField4,
                    IntField5 = x.IntField5,
                    DateField1 = x.DateField1,
                    DateField2 = x.DateField2,
                    DateField3 = x.DateField3,
                    DateField4 = x.DateField4,
                    DateField5 = x.DateField5,
                    BitField1 = x.BitField1,
                    BitField2 = x.BitField2,
                    BitField3 = x.BitField3,
                    BitField4 = x.BitField4,
                    BitField5 = x.BitField5
                }).ToList();
                var addInvoice = request.ListInvoice?.Select(x => new AdvanceRequestInvoiceDto()
                {
                    Id = x.Id,
                    AdvanceRequestId = id,
                    AdvanceRequestCode = request.Code,
                    VoucherTypeId = x.VoucherTypeId,
                    VoucherTypeCode = x.VoucherTypeCode,
                    VoucherTypeName = x.VoucherTypeName,
                    InvoiceNumber = x.InvoiceNumber,
                    InvoiceDate = x.InvoiceDate,
                    TotalValueImport = x.TotalValueImport,
                    TotalAmountInvoice = x.TotalAmountInvoice,
                    CurrencyCode = x.CurrencyCode,
                    CurrencyName = x.CurrencyName,
                    TotalValueRequest = x.TotalValueRequest,
                    TotalAmountRequest = x.TotalAmountRequest,
                    Note = x.Note,
                    SortOrder = x.SortOrder,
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
                    TextField11 = x.TextField11,
                    TextField12 = x.TextField12,
                    TextField13 = x.TextField13,
                    TextField14 = x.TextField14,
                    TextField15 = x.TextField15,
                    DecimalField1 = x.DecimalField1,
                    DecimalField2 = x.DecimalField2,
                    DecimalField3 = x.DecimalField3,
                    DecimalField4 = x.DecimalField4,
                    DecimalField5 = x.DecimalField5,
                    DecimalField6 = x.DecimalField6,
                    DecimalField7 = x.DecimalField7,
                    DecimalField8 = x.DecimalField8,
                    DecimalField9 = x.DecimalField9,
                    DecimalField10 = x.DecimalField10,
                    IntField1 = x.IntField1,
                    IntField2 = x.IntField2,
                    IntField3 = x.IntField3,
                    IntField4 = x.IntField4,
                    IntField5 = x.IntField5,
                    DateField1 = x.DateField1,
                    DateField2 = x.DateField2,
                    DateField3 = x.DateField3,
                    DateField4 = x.DateField4,
                    DateField5 = x.DateField5,
                    BitField1 = x.BitField1,
                    BitField2 = x.BitField2,
                    BitField3 = x.BitField3,
                    BitField4 = x.BitField4,
                    BitField5 = x.BitField5
                }).ToList();
                request.TotalAmountRequest = request.Type == 3 ? request.ListDetail.Sum(x => x.Amount) : request.ListDetail.Sum(x => x.RequestAmount) + request.ListDetail.Sum(x => x.DecimalField1);
                var data = new AdvanceRequestEditCommand(
                    id,
                    request.OrganizationId,
                    request.Code,
                    request.Type,
                    request.TypeAdvanceRequest,
                    request.PurchaseForm,
                    request.RequestDate,
                    request.AdvanceDate,
                    request.VendorId,
                    request.VendorCode,
                    request.VendorName,
                    request.VendorBankId,
                    request.VendorBankName,
                    request.VendorBankNumber,
                    request.VendorBankOwner,
                    request.DeclarationNumber,
                    request.EmployeeId,
                    request.EmployeeCode,
                    request.EmployeeName,
                    request.CurrencyCode,
                    request.ExchangeRate,
                    request.Calculation,
                    request.PaymentMethodId,
                    request.PaymentMethodCode,
                    request.PaymentMethodName,
                    request.Status,
                    request.Reason,
                    request.Note,
                    request.ObjectDeclareTax,
                    request.ObjectDeclareTaxName,
                    request.IsWarehouse,
                    request.TotalAmountRequest,
                    request.TotalAmountRequestQd,
                    request.TotalAmountAdvance,
                    request.TotalAmountAdvanceQd,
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
                    JsonConvert.SerializeObject(request.Files),
                    request.PositionId,
                    request.PositionName,
                    request.DepartmentId,
                    request.DepartmentName,
                    request.Voucher,
                    request.AdvanceType,
                    request.Form,
                    request.TypeVoucher,
                    request.PayStatus,
                    request.DeliveryDate,
                    listAdd,
                    listEdit,
                    addAttach,
                    addDeduction,
                    addInvoice,
                    request.DataOption1,
request.DataOption2,
request.DataOption3,
request.DataOption4,
request.DataOption5,
request.DataOption6,
request.DataOption7,
request.DataOption8,
request.DataOption9,
request.DataOption10,
request.DataOption11,
request.DataOption12,
request.DataOption13,
request.DataOption14,
request.DataOption15,
request.DataOption16,
request.DataOption17,
request.DataOption18,
request.DataOption19,
request.DataOption20,
request.DataOption21,
request.DataOption22,
request.DataOption23,
request.DataOption24,
request.DataOption25,
request.DataOption26,
request.DataOption27,
request.DataOption28,
request.DataOption29,
request.DataOption30,
request.DataOption31,
request.DataOption32,
request.DataOption33,
request.DataOption34,
request.DataOption35,
request.DataOption36,
request.DataOption37,
request.DataOption38,
request.DataOption39,
request.DataOption40,
request.DataOption41,
request.DataOption42,
request.DataOption43,
request.DataOption44,
request.DataOption45,
request.DataOption46,
request.DataOption47,
request.DataOption48,
request.DataOption49,
request.DataOption50,
request.DataOption51,
request.DataOption52,
request.DataOption53,
request.DataOption54,
request.DataOption55,
request.DataOption56,
request.DataOption57,
request.DataOption58,
request.DataOption59,
request.DataOption60,
request.DataOption61,
request.DataOption62,
request.DataOption63,
request.DataOption64,
request.DataOption65,
request.DataOption66,
request.DataOption67,
request.DataOption68,
request.DataOption69,
request.DataOption70,
request.DataOption71,
request.DataOption72,
request.DataOption73,
request.DataOption74,
request.DataOption75,
request.DataOption76,
request.DataOption77,
request.DataOption78,
request.DataOption79,
request.DataOption80,
request.DataOption81,
request.DataOption82,
request.DataOption83,
request.DataOption84,
request.DataOption85,
request.DataOption86,
request.DataOption87,
request.DataOption88,
request.DataOption89,
request.DataOption90,
request.DataOption91,
request.DataOption92,
request.DataOption93,
request.DataOption94,
request.DataOption95,
request.DataOption96,
request.DataOption97,
request.DataOption98,
request.DataOption99,
request.DataOption100
                );

                var result = await _mediator.SendCommand(data);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpPut("po-approval")]
        public async Task<IActionResult> Put([FromBody] ProcessPurchaseOrderRequest request)
        {
            try
            {
                AdvanceRequestDto item = await _mediator.Send(new AdvanceRequestQueryById(request.Id));
                if (item == null) return BadRequest(new ValidationResult("AdvanceRequest notExists"));
                var cmd = new AdvanceRequestApproveCommand(
                    request.Id,
                    request.Status,
                    request.ApproveComment
               );

                var result = await _mediator.SendCommand(cmd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpDelete("po-delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _mediator.SendCommand(new AdvanceRequestDeleteCommand(id));
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpPut("po-update-status")]
        public async Task<IActionResult> Put([FromBody] UpdateAdvanceRequestRequest request)
        {
            try
            {
                AdvanceRequestDto item = await _mediator.Send(new AdvanceRequestQueryById(request.Id));
                if (item == null) return BadRequest(new ValidationResult("AdvanceRequest not exists"));
                var cmd = new AdvanceRequestStatusCommand(
                    request.Id,
                    request.Status,
                    request.PaymentStatus
               );

                var result = await _mediator.SendCommand(cmd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }


        [HttpPut("po-update-amount-payment")]
        public async Task<IActionResult> Put([FromBody] UpdatePaymentAmountRequest request)
        {
            try
            {
                AdvanceRequestDto item = await _mediator.Send(new AdvanceRequestQueryById(request.Id));
                if (item == null) return BadRequest(new ValidationResult("AdvanceRequest not exists"));
                var cmd = new AdvanceRequestUpdateAmountPaymentCommand(
                    request.Id,
                    request.AmountPaid,
                    request.AmountPaidQd,
                    request.PaymentDate,
                    request.PaymentStatus
               );

                var result = await _mediator.SendCommand(cmd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new FluentValidation.Results.ValidationResult(new List<FluentValidation.Results.ValidationFailure>() { new FluentValidation.Results.ValidationFailure("Error", ex.Message) }) { });
            }
        }

        [HttpGet("po-print/{id}")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new AdvanceRequestQueryById(id));
                item.TotalRequestAmountText = item.TotalRequestAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalRequestAmount, 2), item.CurrencyCode ?? "") : "";


                var doc = new Aspose.Words.Document(item.Type == 0 ? path + "/Template/DNTT.docx" : path + "/Template/DNTU.docx");
                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);
                return File(stream.GetBuffer(), "application/pdf", (item.Type == 0 ? "DNTT" : "DNTU") + item.Code + ".pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        private void ApplyLicense()
        {
            string licenseFile = _environment.ContentRootPath + "/Data/Aspose.lic";
            if (System.IO.File.Exists(licenseFile))
            {
                License license = new License();
                license.SetLicense(licenseFile);
            }
        }
        [HttpGet("po-export-excel/{id}")]
        public async Task<IActionResult> ExportCTDNTU(Guid id)
        {
            try
            {
                var rp = await _mediator.Send(new AdvanceRequestQueryById(id));
                rp.TotalRequestAmountText = rp.TotalRequestAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)rp.TotalRequestAmount, 2), rp.CurrencyCode ?? "") : "";
                string path = _environment.ContentRootPath;
                string file = rp.Type == 0 ? path + "/Template/DNTT.xlsx" : path + "/Template/DNTU.xlsx";
                string newfile = path + "/Print/" + rp.Code + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table, Merge";

                using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(newfile, true))
                {
                    SharedStringTablePart shareStringPart;
                    if (spreadSheet.WorkbookPart.GetPartsOfType<SharedStringTablePart>().Count() > 0)
                    {
                        shareStringPart = spreadSheet.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First();
                    }
                    else
                    {
                        shareStringPart = spreadSheet.WorkbookPart.AddNewPart<SharedStringTablePart>();
                    }
                    WorksheetPart worksheetPart = spreadSheet.WorkbookPart.WorksheetParts.First();

                    Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                    Worksheet worksheet = worksheetPart.Worksheet;
                    SheetData sheetData = worksheet.GetFirstChild<SheetData>();
                    List<CellReference> cellTemplate = Utilities.Utilities.FindCellByText(file, CellTextTemplate).Where(x => x.Name != "").ToList();
                    List<CellReference> cellExistText = Utilities.Utilities.FindCellExistText(file);
                    if (cellExistText.Count() > 0)
                    {
                        var copycellExistText = cellExistText.Select(x => new CellReference()
                        {
                            RowIndex = x.RowIndex,
                            Text = x.Text,
                            PropertyName = x.PropertyName,
                            ColumnCharacter = x.ColumnCharacter,
                            Name = x.Name,
                            StyleIndex = x.StyleIndex,
                            TextCopy = x.TextCopy
                        }).ToList();

                        Utilities.Utilities_Anything.RemoveText(cellExistText, shareStringPart, worksheetPart);

                        CellReference cellTable = cellTemplate.First(x => x.Name == "Table");
                        CellReference _cellTable = Utilities.Utilities.FindOneCellByReference(file, cellTable.PropertyName, true);
                        List<CellReference> cellBeforeTable = copycellExistText.Where(x => x.RowIndex < _cellTable.RowIndex).ToList();
                        List<CellReference> cellAfterTable = copycellExistText.Where(x => x.RowIndex > _cellTable.RowIndex).ToList();

                        Utilities.Utilities_RenderOutsideTalbe<AdvanceRequestDto>.RenderOutsideTalbe(cellBeforeTable, 0, rp, shareStringPart, worksheetPart);
                        Utilities.Utilities_RenderTalbe<AdvanceRequestDetailDto>.RenderTalbe(_cellTable, file, rp.AdvanceRequestDetails.ToList(), shareStringPart, worksheetPart);
                        Utilities.Utilities_RenderOutsideTalbe<AdvanceRequestDto>.RenderOutsideTalbe(cellAfterTable, rp.AdvanceRequestDetails.Count(), rp, shareStringPart, worksheetPart);

                        List<CellReference> cellMerges = cellTemplate.Where(x => x.Name == "Merge").ToList();
                        Utilities.Utilities_Anything.RenderMerge(cellMerges, file, rp.AdvanceRequestDetails.Count(), worksheet, shareStringPart, worksheetPart);
                        Utilities.Utilities_Anything.RemoveText(cellTemplate, shareStringPart, worksheetPart);
                    }

                    worksheetPart.Worksheet.Save();
                }
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpGet("po-get-list-combobox")]
        public async Task<IActionResult> GetListBox([FromQuery] AdvanceRequestComboBox request)
        {
            var result = await _mediator.Send(new AdvanceRequestQueryListComboBox(request.OrganizationId, request.Status, request.Type, request.EmployeeId, request.Currency));
            return Ok(result);
        }

        // update quy trình HRM
        [HttpPut("po-update-range")]
        public async Task<IActionResult> UpdateRange([FromBody] UpdateRangeRequest request)
        {

            var data = new UpdateAdvancePayCommand(request.ListId, request.Status);

            var result = await _mediator.SendCommand(data);

            return Ok(result);
        }

        [HttpPut("po-update-pay-status")]
        public async Task<IActionResult> UpdatePayStatus(UpdateAdvancePayStatusRequest request)
        {

            var data = new UpdateAdvancePayStatusCommand(request.ListId);

            var result = await _mediator.SendCommand(data);

            return Ok(result);
        }
    }
}
