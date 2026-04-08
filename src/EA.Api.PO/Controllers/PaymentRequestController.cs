using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Elasticsearch.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Cryptography;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentRequestController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PaymentRequestController> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;

        public PaymentRequestController(
            IMediatorHandler mediator, 
            IContextUser context, 
            ILogger<PaymentRequestController> logger, Microsoft.AspNetCore.Hosting.IHostingEnvironment environment

        )
        {
            _environment = environment;
            _mediator = mediator;
            _context = context;
            _logger = logger;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new PaymentRequestQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] PaymentRequestPaggingRequest request)
        {
            var query = new PaymentRequestPagingQuery(request.Keyword, request.PaymentStatus, request.VendorId, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var PaymentRequestId = new Guid(id);
            PaymentRequestQueryById queryById= new PaymentRequestQueryById(PaymentRequestId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPut("confirm-payment")]
        public async Task<IActionResult> ConfirmPayment([FromBody] IdRequest request)
        {
            if (await _mediator.Send(new PaymentRequestQueryById(request.Id)) == null) return BadRequest(new ValidationResult("PaymentRequest not exists"));
            var result = await _mediator.SendCommand(new PaymentRequestConfirmPaymentCommand(request.Id));
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPaymentRequestRequest request)
        {
            var PaymentRequestId = Guid.NewGuid();
        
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
            var listDetail = request.ListDetail?.Select(x => new PaymentRequestDetailDto()
            {
                Id = Guid.NewGuid(),
                PaymentRequestId = PaymentRequestId,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                PurchaseDate = x.PurchaseDate,
                TotalAmount = x.TotalAmount,
                RequestAmount = x.RequestAmount,
                AmountPaid = x.AmountPaid,
                ExchangeRate = x.ExchangeRate,
                Calculation = x.Calculation,
                CurrencyCode = x.CurrencyCode,
                RequestType = x.RequestType,
                RequestPercent = x.RequestPercent,
                DisplayOrder = x.DisplayOrder,
                Note = x.Note,
            }).ToList();


            var PaymentRequestAddCommand = new PaymentRequestAddCommand(
              PaymentRequestId,
              Code,
              request.VendorId,
              request.VendorCode,
              request.VendorName,
              request.VendorBankId,
              request.VendorAddressId,
              request.EmployeeId,
              request.EmployeeCode,
              request.EmployeeName,
              request.RequestDate,
              request.ExpectedPaymentDate,
              request.CurrencyCode,
              request.CurrencyName,
              request.ExchangeRate,
              request.Calculation,
              request.PaymentMethodId,
              request.PaymentMethodName,
              request.Payer,
              request.Status,
              request.Content,
              request.Note,
              request.TotalAmountRequest,
              JsonConvert.SerializeObject(request.Files),
              listDetail
          );
            var result = await _mediator.SendCommand(PaymentRequestAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    PaymentRequestAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(PaymentRequestAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code, returnId = PaymentRequestId });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code, returnId = PaymentRequestId });
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPaymentRequestRequest request)
        {
            var _id = new Guid(request.Id);
            PaymentRequestDto dataPaymentRequest = await _mediator.Send(new PaymentRequestQueryById(_id));

            if (dataPaymentRequest == null) return BadRequest(new ValidationResult("PaymentRequest not exists"));
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var paymentRequestUploadFileCommand = new PaymentRequestUploadFileCommand(_id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(paymentRequestUploadFileCommand);
                return Ok(rs);
            }

            var listDetail = request.ListDetail?.Select(x => new PaymentRequestDetailDto()
            {
                Id =  (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                PaymentRequestId = _id,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                PurchaseDate = x.PurchaseDate,
                TotalAmount = x.TotalAmount,
                RequestAmount = x.RequestAmount,
                AmountPaid = x.AmountPaid,
                ExchangeRate = x.ExchangeRate,
                Calculation = x.Calculation,
                CurrencyCode = x.CurrencyCode,
                RequestType = x.RequestType,
                RequestPercent = x.RequestPercent,
                DisplayOrder = x.DisplayOrder,
                Note = x.Note,
            }).ToList();
            

            var listDeleteDetail = request.ListDeleteDetail?.Select(x => new DeletePaymentRequestDetailDto()
            {
                Id = x.Id
            }).ToList();

            var PaymentRequestEditCommand = new PaymentRequestEditCommand(
                _id,
               request.Code,
              request.VendorId,
              request.VendorCode,
              request.VendorName,
              request.VendorBankId,
              request.VendorAddressId,
              request.EmployeeId,
              request.EmployeeCode,
              request.EmployeeName,
              request.RequestDate,
              request.ExpectedPaymentDate,
              request.CurrencyCode,
              request.CurrencyName,
              request.ExchangeRate,
              request.Calculation,
              request.PaymentMethodId,
              request.PaymentMethodName,
              request.Payer,
              request.Status,
              request.Content,
              request.Note,
              request.ApproveBy,
              request.ApproveDate,
              request.ApproveByName,
              request.ApproveComment,
              request.TotalAmountRequest,
              JsonConvert.SerializeObject(request.Files),
              listDetail,
              listDeleteDetail
           );

            var result = await _mediator.SendCommand(PaymentRequestEditCommand);

            return Ok(result);
        }
        [HttpPut("process")]
        public async Task<IActionResult> Put([FromBody] ProcessPaymentRequestRequest request)
        {
            var _id = new Guid(request.Id);
            PaymentRequestDto dataPaymentRequest = await _mediator.Send(new PaymentRequestQueryById(_id));
            var create = _context.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _context.UserClaims.FullName;
            if (dataPaymentRequest == null) return BadRequest(new ValidationResult("PaymentRequest not exists"));
            var PaymentRequestEditCommand = new PaymentRequestProcessCommand(
                _id,
                createdDate,
                create,
                createName,
                request.ApproveComment,
                request.Status
           );

            var result = await _mediator.SendCommand(PaymentRequestEditCommand);
            return Ok(result);
        }
        
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var _id = new Guid(id);
            if (await _mediator.Send(new PaymentRequestQueryById(_id)) == null) return BadRequest(new ValidationResult("PaymentRequest not exists"));

            var result = await _mediator.SendCommand(new PaymentRequestDeleteCommand(_id));
            return Ok(result);
        }
        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new PaymentRequestQueryById(id));
                item.TotalRequestAmountText = item.TotalRequestAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalRequestAmount, 2), item.CurrencyCode ?? "") : "";


                var doc = new Aspose.Words.Document(path + "/Template/DNTT.docx");
                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);
                return File(stream.GetBuffer(), "application/pdf", "DNTT" + item.Code + ".pdf");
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
        [HttpGet("export-excel/{id}")]
        public async Task<IActionResult> ExportCTDNTU(Guid id)
        {
            try
            {
                var rp = await _mediator.Send(new PaymentRequestQueryById(id));
                rp.TotalRequestAmountText = rp.TotalRequestAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)rp.TotalRequestAmount, 2), rp.CurrencyCode ?? "") : "";
                string path = _environment.ContentRootPath;
                string file = path + "/Template/DNTT.xlsx";
                string newfile = path + "/Print/" + rp.Code + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table, Merge";

                Utilities.Utilities_RenderBodyExcel_1_Table<PaymentRequestDetailDto, PaymentRequestDto>.RenderBodyExcel_1_Table(rp.PaymentRequestDetail.ToList(), rp, newfile, file, CellTextTemplate);
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }
    }
}
