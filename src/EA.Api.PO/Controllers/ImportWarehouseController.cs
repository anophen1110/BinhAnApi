using Aspose.Words;
using Aspose.Words.Reporting;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Syncfusion.EJ2.Linq;
using System.ComponentModel.DataAnnotations;
using EA.NetDevPack.Domain;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportWarehouseController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IObjectRepository _objectRepository;
        private readonly IImportWarehouseRepository _repository;
        private readonly IImportWarehouseProductRepository _productrepository;
        private readonly IWmsRepository _wmsRepository;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<ImportWarehouseController> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        private readonly IPOContextProcedures _pOContextProcedures;

        public ImportWarehouseController(
            IMediatorHandler mediator,
            IContextUser context,
            ILogger<ImportWarehouseController> logger,
            Microsoft.AspNetCore.Hosting.IHostingEnvironment environment,
            IImportWarehouseRepository repository,
            IImportWarehouseProductRepository productrepository,
            IWmsRepository wmsRepository,
            IObjectRepository objectRepository,
            IPOContextProcedures pOContextProcedures
        )
        {
            _mediator = mediator;
            _environment = environment;
            _context = context;
            _logger = logger;
            _wmsRepository = wmsRepository;
            _productrepository = productrepository;
            _repository = repository;
            _objectRepository = objectRepository;
            _pOContextProcedures = pOContextProcedures;
        }

        [HttpGet("get-list-cbx")]
        public async Task<IActionResult> Get([FromQuery] ComboBoxRequest request)
        {
            var result = await _mediator.Send(new ImportWarehouseQueryComboBox(request.Status));
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] FilterQuery request)
        {
            var query = new ImportWarehousePagingQuery(request.Keyword, request.Filter ?? "", request.Order ?? "", request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var ImportWarehouseId = new Guid(id);
            ImportWarehouseQueryById queryById = new ImportWarehouseQueryById(ImportWarehouseId);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddImportWarehouseRequest request)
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

            var listAdd = ObjectMapper<AddImportWarehouseProductRequest, ImportWarehouseProductDto>.MapToList<ImportWarehouseProductDto>(request.ListDetail.Where(x => x.Id == null).ToList())
                .Select(x =>
                {
                    x.Id = Guid.NewGuid();
                    x.ImportWarehouseId = id;
                    return x;
                }).ToList();
            request.CreatedBy = _context.UserId;
            request.CreatedByName = _context.UserClaims.FullName;
            request.CreatedDate = DateTime.Now;
            
            if (request.IsStore == true)
            {
                OutputParameter<string> output = new OutputParameter<string>();
                List<AddImportWarehouseProductRequest> details = new List<AddImportWarehouseProductRequest>();
                details.AddRange(request.ListDetail);
                List<AddImportWarehouseRequest> rq = new List<AddImportWarehouseRequest>();
                request.ListDetail = null;
                rq.Add(request);
                await _pOContextProcedures.ImportWarehouseAction(
                    request.Action, 
                    JsonConvert.SerializeObject(rq), 
                    JsonConvert.SerializeObject(details), 
                    output
                    );
                var _err = (output.Value ?? "").Split(";");
                var _errText = _err.Length == 2 ? _err[1] : _err[0];
                var _errKey = _err.Length == 2 ? _err[0] : "";
                var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };
                return Ok(_return);
            }
            
            var ImportWarehouseAddCommand = new ImportWarehouseAddCommand(
                id,
                request.OrganizationId,
                Code,
                request.OrderCode,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.Description,
                request.Reason,
                request.ReasonId,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.DeliveryMethodId,
                request.DeliveryMethodName,
                request.ShippingMethodId,
                request.ShippingMethodName,
                request.Address,
                request.Country,
                request.Province,
                request.District,
                request.Ward,
                request.ExpectedDate,
                request.RequestDate,
                request.ReceiptStatus,
                request.Status,
                request.Note,
                JsonConvert.SerializeObject(request.Files),
                request.Socode,
                request.ProjectId,
                request.ProjectName,
                request.ProjectCode,
                request.DepartmentId,
                request.DepartmentCode,
                request.DepartmentName,
                request.TextField1, //Người giao hàng
                request.TextField2,
                request.TextField3,
                request.TextField4,
                request.TextField5,
                request.TextField6,
                request.TextField7,
                request.TextField8,
                request.TextField9,
                request.TextField10,
                request.TextField11,
                request.TextField12,
                request.TextField13,
                request.TextField14,
                request.TextField15,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.DecimalField6,
                request.DecimalField7,
                request.DecimalField8,
                request.DecimalField9,
                request.DecimalField10,
                request.IntField1, //Loại
                request.IntField2,
                request.IntField3,
                request.IntField4,
                request.IntField5,
                request.BoolField1,
                request.BoolField2,
                request.BoolField3,
                request.BoolField4,
                request.BoolField5,
                listAdd,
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
            var result = await _mediator.SendCommand(ImportWarehouseAddCommand);
            if (result.IsValid == false && request.IsAuto == true && result.Errors[0].ToString() == "Code already exists")
            {
                int loopTime = 5;
                for (int i = 0; i < loopTime; i++)
                {
                    ImportWarehouseAddCommand.Code = await _mediator.Send(new GetCodeQuery(request.ModuleCode, UsedStatus));
                    var res = await _mediator.SendCommand(ImportWarehouseAddCommand);
                    if (res.IsValid == true)
                    {
                        return Ok(res);
                    }
                }
            }
            return Ok(result);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> Put([FromBody] EditImportWarehouseRequest request)
        {
            var Id = new Guid(request.Id);
            ImportWarehouseDto dataImportWarehouse = await _mediator.Send(new ImportWarehouseQueryById(Id));

            if (dataImportWarehouse == null) return BadRequest(new ValidationResult("ImportWarehouse not exists"));
            if (request.IsUploadFile != null && request.IsUploadFile == true)
            {
                var importWarehouseUploadFileCommand = new ImportWarehouseUploadFileCommand(Id, JsonConvert.SerializeObject(request.Files));
                var rs = await _mediator.SendCommand(importWarehouseUploadFileCommand);
                return Ok(rs);
            }

            var listEdit = ObjectMapper<EditImportWarehouseProductRequest, ImportWarehouseProductDto>.MapToList<ImportWarehouseProductDto>(request.ListDetail.Where(x => x.Id != null).ToList())
                .Select(x =>
                {   
                    x.Id = (Guid)x.Id;
                    return x;
                }).ToList();

            var listAdd = ObjectMapper<EditImportWarehouseProductRequest, ImportWarehouseProductDto>.MapToList<ImportWarehouseProductDto>(request.ListDetail.Where(x => x.Id == null).ToList())
                .Select(x =>
                {   
                    x.Id = Guid.NewGuid();
                    return x;
                }).ToList();
            var item = new ImportWarehouseEditCommand(
                Id,
                request.Code,
                request.OrderCode,
                request.VendorId,
                request.VendorCode,
                request.VendorName,
                request.Description,
                request.Reason,
                request.ReasonId,
                request.WarehouseId,
                request.WarehouseCode,
                request.WarehouseName,
                request.EmployeeId,
                request.EmployeeCode,
                request.EmployeeName,
                request.DeliveryMethodId,
                request.DeliveryMethodName,
                request.ShippingMethodId,
                request.ShippingMethodName,
                request.Address,
                request.Country,
                request.Province,
                request.District,
                request.Ward,
                request.ExpectedDate,
                request.RequestDate,
                request.ReceiptStatus,
                request.Status,
                request.Note,
                JsonConvert.SerializeObject(request.Files),
                request.Socode,
                request.ProjectId,
                request.ProjectName,
                request.ProjectCode,
                request.DepartmentId,
                request.DepartmentCode,
                request.DepartmentName,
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
                request.TextField11,
                request.TextField12,
                request.TextField13,
                request.TextField14,
                request.TextField15,
                request.DecimalField1,
                request.DecimalField2,
                request.DecimalField3,
                request.DecimalField4,
                request.DecimalField5,
                request.DecimalField6,
                request.DecimalField7,
                request.DecimalField8,
                request.DecimalField9,
                request.DecimalField10,
                request.IntField1,
                request.IntField2,
                request.IntField3,
                request.IntField4,
                request.IntField5,
                request.BoolField1,
                request.BoolField2,
                request.BoolField3,
                request.BoolField4,
                request.BoolField5,
                listAdd,
                listEdit,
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

            var result = await _mediator.SendCommand(item);

            return Ok(result);
        }

        [HttpPut("process")]
        public async Task<IActionResult> Put([FromBody] ProcessImportWarehouseRequest request)
        {
            var _id = new Guid(request.Id);
            var iw = await _repository.GetById(_id);
            if (iw == null) return BadRequest(new ValidationResult("ImportWarehouse not exists"));          
            var item = new ImportWarehouseProcessCommand(
                _id,
                request.ApproveComment,
                request.Status
            );

            var result = await _mediator.SendCommand(item);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var ImportWarehouseId = new Guid(id);
            if (await _mediator.Send(new ImportWarehouseQueryById(ImportWarehouseId)) == null) return BadRequest(new ValidationResult("ImportWarehouse not exists"));

            var result = await _mediator.SendCommand(new ImportWarehouseDeleteCommand(ImportWarehouseId));

            return Ok(result);
        }
        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print(Guid id)
        {
            try
            {
                ApplyLicense();
                var path = _environment.ContentRootPath;
                var item = await _mediator.Send(new ImportWarehouseQueryById(id));
                var doc = new Aspose.Words.Document(path + "/Template/DNNK.docx");
                ReportingEngine engine = new ReportingEngine();
                engine.BuildReport(doc, item, "data");
                MemoryStream stream = new MemoryStream();
                doc.Save(stream, SaveFormat.Pdf);
                return File(stream.GetBuffer(), "application/pdf", "DNNK" + item.Code + ".pdf");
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
        public async Task<IActionResult> ExportCTDNNK(Guid id)
        {
            try
            {
                var rp = await _mediator.Send(new ImportWarehouseQueryById(id));
                string path = _environment.ContentRootPath;
                string file = path + "/Template/DNNK.xlsx";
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

                        Utilities.Utilities_RenderOutsideTalbe<ImportWarehouseDto>.RenderOutsideTalbe(cellBeforeTable, 0, rp, shareStringPart, worksheetPart);
                        Utilities.Utilities_RenderTalbe<ImportWarehousePurchaseProductDto>.RenderTalbe(_cellTable, file, rp.ListDetail.ToList(), shareStringPart, worksheetPart);
                        Utilities.Utilities_RenderOutsideTalbe<ImportWarehouseDto>.RenderOutsideTalbe(cellAfterTable, rp.ListDetail.Count(), rp, shareStringPart, worksheetPart);

                        List<CellReference> cellMerges = cellTemplate.Where(x => x.Name == "Merge").ToList();
                        Utilities.Utilities_Anything.RenderMerge(cellMerges, file, rp.ListDetail.Count(), worksheet, shareStringPart, worksheetPart);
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
        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel([FromForm] ValidateImportWarehouseDetail request)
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

            var data = new ValidateExcelImportWarehouseDetailQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        listField);
            var result = await _mediator.Send(data);
            return Ok(result);
        }
    }
}
