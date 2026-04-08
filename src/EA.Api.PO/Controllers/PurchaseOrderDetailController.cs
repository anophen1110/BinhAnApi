using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Api.PO.ViewModels;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Linq;

namespace EA.Api.PO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderDetailController : ControllerBase
    {
        private readonly IContextUser _context;
        private readonly IMediatorHandler _mediator;
        private readonly ILogger<PurchaseOrderDetailController> _logger;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;


        public PurchaseOrderDetailController(IMediatorHandler mediator, IContextUser context, ILogger<PurchaseOrderDetailController> logger, Microsoft.AspNetCore.Hosting.IHostingEnvironment environment)
        {
            _mediator = mediator;
            _context = context;
            _logger = logger;
            _environment = environment;
        }

        [HttpGet("get-by-itemid")]
        public async Task<IActionResult> GetDetail([FromQuery] PurchaseOrderDetailGetByItemRequest request)
        {
            PurchaseOrderDetailQueryByItemId queryById = new PurchaseOrderDetailQueryByItemId(request.Id, request.PageSize, request.Status, request.VendorId, request.CurrencyCode);
            var result = await _mediator.Send(queryById);
            return Ok(result);
        }

        [HttpGet("paging")]
        public async Task<IActionResult> Pagedresult([FromQuery] PurchaseProductPagingRequest request)
        {
            if (request.Type == "C")
            {
                var query = new ContractDetailPagingQuery(request.ContractId, request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else if (request.Type == "P")
            {
                var query = new OrderDetailPagingQuery(request.ContractId, request.Keyword, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var result = await _mediator.Send(query);
                return Ok(result);
            }
            else
            {
                return Ok();
            }
        }

        [HttpPost("paging")]
        public async Task<IActionResult> PostPaging([FromBody] PurchaseProductPagingRequest request)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            if (request.Keyword is not null)
            {
                parameters.Add("keyword", request.Keyword);
            }
            if (request.Status != null)
            {
                parameters.Add("status", request.Status.ToString());
            }
            if (request.VendorId != null)
            {
                parameters.Add("vendorId", request.VendorId);
            }
            if (request.CurrencyCode != null)
            {
                parameters.Add("currencyCode", request.CurrencyCode);
            }
            if (request.WarehouseId != null)
            {
                parameters.Add("warehouseId", request.WarehouseId);
            }
            if (request.StartDate != null)
            {
                parameters.Add("startDate", request.StartDate.ToString());
            }
            if (request.EndDate != null)
            {
                parameters.Add("endDate", request.EndDate.ToString());
            }
            if (request.IsReturned != null)
            {
                parameters.Add("isReturned", request.IsReturned.ToString());
            }
            if (request.IsImported != null)
            {
                parameters.Add("isImported", request.IsImported.ToString());
            }
            if (request.PurchaseOrderId != null)
            {
                parameters.Add("purchaseOrderId", request.PurchaseOrderId.ToString());
            }
            var query = new PurchaseProductPagingQuery(parameters, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("progress-purchase")]
        public async Task<IActionResult> GetDetail([FromQuery] ProgressPurchaseFilterPagingRequest request)
        {
            var query = new ProgressPurchaseQuery(request.Keyword, request.PurchaseTypeId, request.StartPurchaseDate, request.EndPurchaseDate, request.StartExpectedDate, request.EndExpectedDate, request.Filter, request.Order, request.PageNumber, request.PageSize);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("validate-excel")]
        public async Task<IActionResult> ValidateExcel([FromForm] ValidateExcelPurchaseOrderDetail request)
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

            var data = new ValidateExcelPurchaseOrderDetailQuery(request.File,
                                                        request.SheetId,
                                                        request.HeaderRow,
                                                        listField);
            var result = await _mediator.Send(data);
            return Ok(result);
        }
        [HttpPost("export-excel")]
        public async Task<IActionResult> Export([FromBody] ProgressPurchaseExportRequest request)
        {
            try
            {
                var query = new ProgressPurchaseQuery(request.Keyword, request.PurchaseTypeId, request.StartPurchaseDate, request.EndPurchaseDate, request.StartExpectedDate, request.EndExpectedDate, request.Filter, request.Order, request.PageNumber, request.PageSize);
                var data = await _mediator.Send(query);
                string path = _environment.ContentRootPath;
                string file = path + "/Template/ProgressPurchase.xlsx";
                string newfile = path + "/Print/ProgressPurchase.xlsx";

                string[] deleteFiles = Directory.GetFiles(path + "/Print/");
                foreach (string deleteFile in deleteFiles)
                {
                    System.IO.File.Delete(deleteFile);
                }
                System.IO.File.Copy(file, newfile);

                string[] CellReferenceArray = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

                string CellTextTemplate = "Header, Table";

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
                            ColumnCharacter = x.ColumnCharacter,
                            Name = x.Name,
                            StyleIndex = x.StyleIndex,
                            TextCopy = x.TextCopy
                        }).ToList();

                        foreach (var cell in cellExistText)
                        {
                            UInt32 rowindex = cell.RowIndex;
                            var c = cell;
                            c.Text = "";
                            Utilities.Utilities.SetDataCell(c, "", rowindex, shareStringPart, worksheetPart);
                        }

                        CellReference cellTable = cellTemplate.First(x => x.Name == "Table");
                        List<CellReference> cellBeforeTable = copycellExistText.Where(x => x.RowIndex < cellTable.RowIndex).ToList();
                        List<CellReference> cellAfterTable = copycellExistText.Where(x => x.RowIndex > cellTable.RowIndex).ToList();

                        if (cellBeforeTable.Count() > 0)
                        {
                            foreach (CellReference cell in cellBeforeTable)
                            {
                                if (!cell.Text.Contains("^"))
                                {
                                    Utilities.Utilities.SetDataCell(cell.Text, cell.ColumnCharacter, cell.RowIndex, cell.StyleIndex, shareStringPart, worksheetPart);
                                }
                                else
                                {
                                    var text = cell.Text.Split("^")[0];
                                    var property = cell.Text.Split("^")[1];

                                    if (property == "PurchaseType" && request.PurchaseTypeId != null)
                                    {
                                        PurchaseTypeDto type = await _mediator.Send(new PurchaseTypeQueryById((Guid)request.PurchaseTypeId));
                                        text = text + type?.Name ?? "";
                                    }
                                    if (property == "PurchaseDate" && request.StartPurchaseDate != null && request.EndPurchaseDate != null)
                                    {
                                        text = text + Convert.ToDateTime(request.StartPurchaseDate).ToString("dd/MM/yyyy HH:mm") + " - " + Convert.ToDateTime(request.EndPurchaseDate).ToString("dd/MM/yyyy HH:mm");
                                    }
                                    if (property == "ExpectedDate" && request.StartExpectedDate != null && request.EndExpectedDate != null)
                                    {
                                        text = text + Convert.ToDateTime(request.StartExpectedDate).ToString("dd/MM/yyyy HH:mm") + " - " + Convert.ToDateTime(request.EndExpectedDate).ToString("dd/MM/yyyy HH:mm");
                                    }
                                    Utilities.Utilities.SetDataCell(text, cell.ColumnCharacter, cell.RowIndex, cell.StyleIndex, shareStringPart, worksheetPart);
                                }
                            }
                        }

                        CellReference cellHeader = cellTemplate.First(x => x.Name == "Header");
                        if (cellHeader != null)
                        {
                            UInt32 indexHeader = cellHeader.RowIndex;
                            int indexCharHeader = CellReferenceArray.IndexOf(cellHeader.ColumnCharacter);
                            for (int i = 0; i < request.Header.Count; i++)
                            {
                                Utilities.Utilities.SetDataCell(request.Header[i].Text, CellReferenceArray[i + indexCharHeader], indexHeader, cellHeader.StyleIndex, shareStringPart, worksheetPart);
                            }
                        }
                        if (cellTable != null)
                        {
                            UInt32 indexTable = cellTable.RowIndex;
                            int indexCharTable = CellReferenceArray.IndexOf(cellTable.ColumnCharacter);
                            foreach (var item in data?.Items)
                            {
                                for (int i = 0; i < request.Header.Count; i++)
                                {
                                    var text = Utilities.Utilities<ProgressPurchasePagingDto>.GetValueByKey(item, request.Header[i].Field);
                                    Utilities.Utilities.SetDataCell(text, CellReferenceArray[i + indexCharTable], indexTable, cellTable.StyleIndex, shareStringPart, worksheetPart);
                                }
                                indexTable += 1;
                            }
                            worksheet.Save();
                        }
                    }

                    worksheetPart.Worksheet.Save();
                }
                var filepath = Path.Combine(path, "Print", newfile);
                return File(System.IO.File.ReadAllBytes(filepath), "application/xlsx", System.IO.Path.GetFileName(filepath));
            }
            catch (Exception ex) { return Ok(ex.Message); }
        }
    }
}
