using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Models;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnOrderController : ControllerBase
    {
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ReturnOrderController> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        public ReturnOrderController (
            IMediatorHandler mediator,
            ILogger<ReturnOrderController> logger,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment environment
            )
        {
            _mediator = mediator;
            _logger = logger;
            _environment = environment;

        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get ( [FromQuery] ComboBoxRequest request )
        {
            var result = await _mediator.Send(new ReturnOrderQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult ( [FromQuery] FilterQuery request )
        {
            var query = new ReturnOrderPagingQuery(request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get ( string id )
        {
            var Id = new Guid(id);
            ReturnOrderQueryById queryById = new ReturnOrderQueryById(Id);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add ( [FromBody] AddReturnOrderRequest request )
        {
            var ReturnOrderId = Guid.NewGuid();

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

            var listDetail = request.ListDetail?.Select(x => new ReturnOrderProduct()
            {
                Id = Guid.NewGuid(),
                ReturnOrderId = ReturnOrderId,
                PurchaseProductId = x.PurchaseProductId,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                ProductName = x.ProductName,
                ProductCode = x.ProductCode,
                ProductId = x.ProductId,
                ProductImage = x.ProductImage,
                QuantityReturn = x.QuantityReturn,
                ReasonReturnId = x.ReasonReturnId,
                ReasonReturnName = x.ReasonReturnName,
                TaxCategoryId = x.TaxCategoryId,
                TaxRate = x.TaxRate,
                Tax = x.Tax,
                UnitPrice = x.UnitPrice,
                UnitId = x.UnitId,
                UnitName = x.UnitName,
                UnitCode = x.UnitCode,
                UnitRate = x.UnitRate,
                UnitRatePo = x.UnitRatePo,
                GroupUnitId = x.GroupUnitId,
                UnitType = x.UnitType,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            var ReturnOrderAddCommand = new ReturnOrderAddCommand(
                ReturnOrderId,
                Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.VendorAddressId,
                request.OrderCode,
                request.OrderId,
                request.CurrencyCode,
                request.CurrencyName,
                request.ExchangeRate,
                request.Calculation,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.Note,
                request.Status,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.ReturnDate,
                JsonConvert.SerializeObject(request.Files),
                listDetail
          );

            var result = await _mediator.SendCommand(ReturnOrderAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    ReturnOrderAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(ReturnOrderAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(new { errors = res.Errors, isValid = res.IsValid, ruleSetsExecuted = res.RuleSetsExecuted, returnCode = Code, returnId = ReturnOrderId });
                    }
                }
            }
            return Ok(new { errors = result.Errors, isValid = result.IsValid, ruleSetsExecuted = result.RuleSetsExecuted, returnCode = Code, returnId = ReturnOrderId });
        }

        [HttpPut("process")]
        public async Task<IActionResult> Put ( [FromBody] ProcessReturnOrderRequest request )
        {
            var _id = new Guid(request.Id);
            ReturnOrderDto dataReturnOrder = await _mediator.Send(new ReturnOrderQueryById(_id));

            if (dataReturnOrder == null) return BadRequest(new ValidationResult("Return order not exists"));
            var ReturnOrderEditCommand = new ReturnOrderProcessCommand(
                _id,
                request.ApproveComment,
                request.Status
           );

            var result = await _mediator.SendCommand(ReturnOrderEditCommand);
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put ( [FromBody] EditReturnOrderRequest request )
        {
            var Id = new Guid(request.Id);
            ReturnOrderDto dataReturnOrder = await _mediator.Send(new ReturnOrderQueryById(Id));

            if (dataReturnOrder == null) return BadRequest(new ValidationResult("ReturnOrder not exists"));

            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var returnOrderUploadFileCommand = new ReturnOrderUploadFileCommand(Id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(returnOrderUploadFileCommand);
                return Ok(rs);
            }
            var listDetail = request.ListDetail?.Select(x => new ReturnOrderProduct()
            {
                Id = (Guid)(x.Id == null ? Guid.NewGuid() : x.Id),
                ReturnOrderId = Id,
                PurchaseProductId = x.PurchaseProductId,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrderCode,
                ProductName = x.ProductName,
                ProductCode = x.ProductCode,
                ProductId = x.ProductId,
                ProductImage = x.ProductImage,
                QuantityReturn = x.QuantityReturn,
                ReasonReturnId = x.ReasonReturnId,
                ReasonReturnName = x.ReasonReturnName,
                TaxCategoryId = x.TaxCategoryId,
                TaxRate = x.TaxRate,
                Tax = x.Tax,
                UnitPrice = x.UnitPrice,
                UnitId = x.UnitId,
                UnitName = x.UnitName,
                UnitCode = x.UnitCode,
                UnitRate = x.UnitRate,
                UnitRatePo = x.UnitRatePo,
                GroupUnitId = x.GroupUnitId,
                UnitType = x.UnitType,
                DisplayOrder = x.DisplayOrder
            }).ToList();

            var listDeleteDetail = request.ListDeleteDetail?.Select(x => new DeleteByIdDto()
            {
                Id = x.Id
            }).ToList();

            var ReturnOrderEditCommand = new ReturnOrderEditCommand(
                Id,
                request.Code,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.VendorAddressId,
                request.OrderCode,
                request.OrderId,
                request.CurrencyCode,
                request.CurrencyName,
                request.ExchangeRate,
                request.Calculation,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.Note,
                request.Status,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.ReturnDate,
                JsonConvert.SerializeObject(request.Files),
                listDetail,
                listDeleteDetail
           );

            var result = await _mediator.SendCommand(ReturnOrderEditCommand);
            return Ok(result);
        }

        [HttpPost("duplicate")]
        public async Task<IActionResult> Duplicate ( [FromBody] DuplicateReturnOrder request )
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
            var item = new ReturnOrderDuplicateCommand(
                Guid.NewGuid(),
                request.ReturnOrderId,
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
        public async Task<IActionResult> Delete ( string id )
        {
            var ReturnOrderId = new Guid(id);
            if (await _mediator.Send(new ReturnOrderQueryById(ReturnOrderId)) == null) return BadRequest(new ValidationResult("ReturnOrder not exists"));

            var result = await _mediator.SendCommand(new ReturnOrderDeleteCommand(ReturnOrderId));

            return Ok(result);
        }
        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print ( Guid id )
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new ReturnOrderQueryById(id));
                item.TotalAmountText = item.TotalAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalAmount, 2), item.CurrencyCode ?? "") : "";
                item.ExportDay = Convert.ToDateTime(DateTime.Now).ToString("dd");
                item.ExportMonth = Convert.ToDateTime(DateTime.Now).ToString("MM");
                item.ExportYear = Convert.ToDateTime(DateTime.Now).ToString("yyyy");

                var doc = new Aspose.Words.Document(path + "/Template/TLHM.docx");
                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);
                return File(stream.GetBuffer(), "application/pdf", "TLHM" + item.Code + ".pdf");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        private void ApplyLicense ( )
        {
            string licenseFile = _environment.ContentRootPath + "/Data/Aspose.lic";
            if (System.IO.File.Exists(licenseFile))
            {
                License license = new License();
                license.SetLicense(licenseFile);
            }
        }
        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel ( [FromForm] ValidateExcelReturnOrderDetail request )
        {
            List<ExcelValidateField> listField = new List<ExcelValidateField>();

            var stringProps = request
               .GetType()
               .GetProperties()
               .Where(p => p.Name != "HeaderRow" && (Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType) == typeof(int));
            foreach (var item in stringProps)
            {
                listField.Add(new ExcelValidateField() { Field = item.Name, IndexColumn = (int?)item.GetValue(request) });
            };

            var data = new ValidateExcelReturnOrderDetailQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        listField);
            var result = await _mediator.Send(data);
            return Ok(result);
        }
        [HttpGet("export-excel/{id}")]
        public async Task<IActionResult> ExportCTNK ( Guid id )
        {
            try
            {
                var rp = await _mediator.Send(new ReturnOrderQueryById(id));
                rp.TotalAmountText = rp.TotalAmount != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)rp.TotalAmount, 2), rp.CurrencyCode ?? "") : "";
                string path = _environment.ContentRootPath;
                string file = path + "/Template/TLHM.xlsx";
                string newfile = path + "/Print/" + rp.Code + ".xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Table, Merge";

                Utilities.Utilities_RenderBodyExcel_1_Table<ReturnOrderProductDto, ReturnOrderDto>.RenderBodyExcel_1_Table(rp.Details.ToList(), rp, newfile, file, CellTextTemplate);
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
