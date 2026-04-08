using Aspose.Words;
using Aspose.Words.Reporting;
using AutoMapper.Execution;
using Consul;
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
using System.Diagnostics.Contracts;
using System.Net;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseDiscountController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseDiscountController> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        public PurchaseDiscountController(
            IMediatorHandler mediator,
            ILogger<PurchaseDiscountController> logger,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment environment)
        {
            _mediator = mediator;
            _logger = logger;
            _environment = environment;
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new PurchaseDiscountPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var Id = new Guid(id);
            PurchaseDiscountQueryById queryById = new PurchaseDiscountQueryById(Id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddPurchaseDiscountRequest request)
        {
            var PurchaseDiscountId = Guid.NewGuid();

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

            var listDetail = request.ListDetail?.Select(x => new PurchaseDiscountProductDto()
            {
                Id = Guid.NewGuid(),
                PurchaseDiscountId = PurchaseDiscountId,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                PurchaseProductId = x.PurchaseProductId,
                ProductName = x.ProductName,
                ProductCode = x.ProductCode,
                ProductId = x.ProductId,
                ProductImage = x.ProductImage,
                Quantity = x.Quantity,
                ReasonDiscount = x.ReasonDiscount,
                TaxCategoryId = x.TaxCategoryId,
                TaxRate = x.TaxRate,
                Tax = x.Tax,
                UnitPrice = x.UnitPrice,
                UnitId = x.UnitId,
                UnitName = x.UnitName,
                UnitCode = x.UnitCode,
                GroupUnitId = x.GroupUnitId,
                UnitType = x.UnitType,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            var PurchaseDiscountAddCommand = new PurchaseDiscountAddCommand(
                PurchaseDiscountId,
                Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.VendorAddressId,
                request.PurchaseOrderCode,
                request.PurchaseOrderId,
                request.CurrencyCode,
                request.CurrencyName,
                request.ExchangeRate,
                request.Calculation,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.Note,
                request.Status,
                request.DiscountDate,
                JsonConvert.SerializeObject(request.Files),
                listDetail
          );

            var result = await _mediator.SendCommand(PurchaseDiscountAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    PurchaseDiscountAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(PurchaseDiscountAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code, returnId = PurchaseDiscountId });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code, returnId = PurchaseDiscountId });
        }

        [HttpPut("process")]
        public async Task<IActionResult> Put([FromBody] ProcessPurchaseDiscountRequest request)
        {
            var _id = new Guid(request.Id);
            PurchaseDiscountDto dataPurchaseDiscount = await _mediator.Send(new PurchaseDiscountQueryById(_id));

            if (dataPurchaseDiscount == null) return BadRequest(new ValidationResult("Purchase discount not exists"));
            var PurchaseDiscountEditCommand = new PurchaseDiscountProcessCommand(
                _id,
                request.ApproveComment,
                request.Status
           );

            var result = await _mediator.SendCommand(PurchaseDiscountEditCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditPurchaseDiscountRequest request)
        {
            var Id = new Guid(request.Id);
            PurchaseDiscountDto dataPurchaseDiscount = await _mediator.Send(new PurchaseDiscountQueryById(Id));

            if (dataPurchaseDiscount == null) return BadRequest(new ValidationResult("PurchaseDiscount not exists"));
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var purchaseDiscountUploadFileCommand = new PurchaseDiscountUploadFileCommand(Id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(purchaseDiscountUploadFileCommand);
                return Ok(rs);
            }
            var listDetail = request.ListDetail?.Select(x => new PurchaseDiscountProductDto()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                PurchaseDiscountId = Id,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                PurchaseProductId = x.PurchaseProductId,
                ProductName = x.ProductName,
                ProductCode = x.ProductCode,
                ProductId = x.ProductId,
                ProductImage = x.ProductImage,
                Quantity = x.Quantity,
                ReasonDiscount = x.ReasonDiscount,
                TaxCategoryId = x.TaxCategoryId,
                TaxRate = x.TaxRate,
                Tax = x.Tax,
                UnitPrice = x.UnitPrice,
                UnitId = x.UnitId,
                UnitName = x.UnitName,
                UnitCode = x.UnitCode,
                GroupUnitId = x.GroupUnitId,
                UnitType = x.UnitType,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            var listDeleteDetail = request.ListDeleteDetail?.Select(x => new DeleteByIdDto()
            {
                Id = x.Id
            }).ToList();

            var PurchaseDiscountEditCommand = new PurchaseDiscountEditCommand(
                Id,
                request.Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.VendorAddressId,
                request.PurchaseOrderCode,
                request.PurchaseOrderId,
                request.CurrencyCode,
                request.CurrencyName,
                request.ExchangeRate,
                request.Calculation,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.Note,
                request.Status,
                request.DiscountDate,
                JsonConvert.SerializeObject(request.Files),
                listDetail,
                listDeleteDetail
           );

            var result = await _mediator.SendCommand(PurchaseDiscountEditCommand);
            return Ok(result);
        }

        [HttpPost("duplicate")]
        public async Task<IActionResult> Duplicate([FromBody] DuplicatePurchaseDiscount request)
        {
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
            var item = new PurchaseDiscountDuplicateCommand(
                Guid.NewGuid(),
                request.PurchaseDiscountId,
                Code
                );
            var result = await _mediator.SendCommand(item);

            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "requestNumber AlreadyExists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    item.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(item);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var PurchaseDiscountId = new Guid(id);
            if (await _mediator.Send(new PurchaseDiscountQueryById(PurchaseDiscountId)) == null) return BadRequest(new ValidationResult("PurchaseDiscount not exists"));

            var result = await _mediator.SendCommand(new PurchaseDiscountDeleteCommand(PurchaseDiscountId));

            return Ok(result);
        }
        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new PurchaseDiscountQueryById(id));
                item.TotalAmountText = item.TotalAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalAmount, 2), item.CurrencyCode ?? "") : "";
                item.ExportMonth = Convert.ToDateTime(DateTime.Now).ToString("MM");
                item.ExportYear = Convert.ToDateTime(DateTime.Now).ToString("yyyy");
                var doc = new Aspose.Words.Document(path + "/Template/GGHM.docx");
                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);

                return File(stream.GetBuffer(), "application/pdf", "GGHM" + item.Code + ".pdf");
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
        public async Task<IActionResult> ExportCTNK(Guid id)
        {
            try
            {
                var rp = await _mediator.Send(new PurchaseDiscountQueryById(id));
                rp.TotalAmountText = rp.TotalAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)rp.TotalAmount, 2), rp.CurrencyCode ?? "") : "";
                string path = _environment.ContentRootPath;
                string file = path + "/Template/GGHM.xlsx";
                string newfile = path + "/Print/" + rp.Code.Replace("/", "_") + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table, Merge";

                Utilities.Utilities_RenderBodyExcel_1_Table<PurchaseDiscountProductDto, PurchaseDiscountDto>.RenderBodyExcel_1_Table(rp.Details.ToList(), rp, newfile, file, CellTextTemplate);
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
