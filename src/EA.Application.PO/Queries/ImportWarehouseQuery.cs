using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Numerics;

namespace EA.Application.PO.Queries
{

    public class ImportWarehouseQueryAll : IQuery<IEnumerable<ImportWarehouseDto>>
    {
        public ImportWarehouseQueryAll()
        {
        }
    }

    public class ImportWarehouseQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ImportWarehouseQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class ImportWarehouseQueryCheckCode : IQuery<bool>
    {

        public ImportWarehouseQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class ImportWarehouseQueryById : IQuery<ImportWarehouseDto>
    {
        public ImportWarehouseQueryById()
        {
        }

        public ImportWarehouseQueryById(Guid Id)
        {
            ImportWarehouseId = Id;
        }

        public Guid ImportWarehouseId { get; set; }
    }

    public class ImportWarehousePagingQuery : FopQuery, IQuery<PagedResult<List<ImportWarehouseDto>>>
    {
        public ImportWarehousePagingQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            Keyword = keyword;
        }
        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
    public class ValidateExcelImportWarehouseDetailQuery : IQuery<List<ImportWarehouseDetailValidateDto>>
    {
        public ValidateExcelImportWarehouseDetailQuery(IFormFile file, string sheetId, int headerRow, List<ExcelValidateField> listField)
        {
            File = file;
            ListField = listField;
            SheetId = sheetId;
            HeaderRow = headerRow;
        }

        public string SheetId { get; set; } = null!;
        public IFormFile File { get; set; }
        public int HeaderRow { get; set; }
        public List<ExcelValidateField> ListField { get; set; }
    }

    public class ImportWarehouseQueryHandler : IQueryHandler<ImportWarehouseQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<ImportWarehouseQueryAll, IEnumerable<ImportWarehouseDto>>,
                                             IQueryHandler<ImportWarehouseQueryCheckCode, bool>,
                                             IQueryHandler<ImportWarehouseQueryById, ImportWarehouseDto>,
                                             IQueryHandler<ImportWarehousePagingQuery, PagedResult<List<ImportWarehouseDto>>>,
                                                        IQueryHandler<ValidateExcelImportWarehouseDetailQuery, List<ImportWarehouseDetailValidateDto>>

    {
        private readonly IImportWarehouseRepository _repository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IImportWarehouseProductRepository _importWarehouseProductRepository;
        private readonly IObjectRepository _objectRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly IContextUser _context;
        public ImportWarehouseQueryHandler(
            IImportWarehouseRepository importWarehouseRepository,
             IPurchaseProductRepository purchaseOrderDetailRepository,
            IImportWarehouseProductRepository importWarehouseProductRepository,
            IObjectRepository objectRepository,
            IProductRepository productRepository,
            IUnitRepository unitRepository,
            IContextUser context
            )
        {
            _repository = importWarehouseRepository;
            _purchaseProductRepository = purchaseOrderDetailRepository;
            _importWarehouseProductRepository = importWarehouseProductRepository;
            _objectRepository = objectRepository;
            _productRepository = productRepository;
            _unitRepository = unitRepository;
            _context = context;
        }

        public async Task<bool> Handle(ImportWarehouseQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<ImportWarehouseDto> Handle(ImportWarehouseQueryById request, CancellationToken cancellationToken)
        {
            var a = await _repository.GetById(request.ImportWarehouseId);
            var importWarehouseProducts = await _importWarehouseProductRepository.GetByParentId(request.ImportWarehouseId);
            var employee = await _objectRepository.GetById(a.EmployeeId ?? Guid.Empty);
            var vendor = await _objectRepository.GetById(a.VendorId ?? Guid.Empty);
            //Sản phẩm đơn mua
            var detailsPP = await _purchaseProductRepository.GetByListId(importWarehouseProducts.Select(x => x.PurchaseProductId ?? Guid.Empty).ToList());
            var details = importWarehouseProducts.Select((iw, i) =>
            {
                if (importWarehouseProducts.All(x => x.PurchaseProductId == null))
                {
                    var r = ObjectMapper<ImportWarehouseProduct, ImportWarehousePurchaseProductDto>.MapToObject<ImportWarehousePurchaseProductDto>(iw);
                    r.STT = i + 1;
                    return r;
                }
                else
                {
                    var x = detailsPP.Where(item => item.Id == iw.PurchaseProductId).FirstOrDefault();
                    var r = ObjectMapper<ImportWarehouseProduct, ImportWarehousePurchaseProductDto>.MapToObject<ImportWarehousePurchaseProductDto>(iw);
                    r.STT = i + 1;
                    r.Quantity = x.Quantity;
                    r.QuantityOrder = x.Quantity;
                    r.QuantityImportRequestPP = x.QuantityImported;
                    r.UnitPrice = x.UnitPrice;
                    r.DiscountType = x.DiscountType;
                    r.DiscountPercent = x.DiscountPercent;
                    r.DiscountAmount = x.DiscountAmount;
                    r.TaxRate = x.TaxRate;
                    r.Tax = x.Tax;
                    r.WarehouseCode = x.WarehouseCode;
                    r.WarehouseName = x.WarehouseName;
                    r.QuantityOrderString = FormatNumber.AddPeriod((decimal?)x.Quantity, 2);
                    return r;
                }

            }).ToList();

            var result = ObjectMapper<ImportWarehouse, ImportWarehouseDto>.MapToObject<ImportWarehouseDto>(a);
            result.Employee = string.Format("{0} - {1}", employee?.Code, employee?.Name);
            result.EmployeeName = employee?.Name;
            result.EmployeeImage = employee?.Image;
            result.VendorImage = vendor?.Image;
            result.TotalQuantityOrder = (decimal?)details.Sum(x => x.QuantityOrder);
            result.TotalQuantityRequest = (decimal?)details.Sum(x => x.QuantityRequest);
            result.Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(a.File) ? "" : a.File);
            result.ListDetail = details;
            return result;
        }

        public async Task<IEnumerable<ImportWarehouseDto>> Handle(ImportWarehouseQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAll();

            var result = items.Select(a => new ImportWarehouseDto()
            {

            });
            return result;
        }
        public static int? GetColumnIndex(string cellRef)
        {
            if (string.IsNullOrEmpty(cellRef))
                return null;

            cellRef = cellRef.ToUpper();

            int columnIndex = -1;
            int mulitplier = 1;

            foreach (char c in cellRef.ToCharArray().Reverse())
            {
                if (char.IsLetter(c))
                {
                    columnIndex += mulitplier * ((int)c - 64);
                    mulitplier = mulitplier * 26;
                }
            }

            return columnIndex;
        }
        public async Task<List<ImportWarehouseDetailValidateDto>> Handle(ValidateExcelImportWarehouseDetailQuery request, CancellationToken cancellationToken)
        {
            List<ImportWarehouseDetailValidateDto> result = new List<ImportWarehouseDetailValidateDto>();
            try
            {
                var getlistunti = await _unitRepository.GetUnitPaging(1, 500, null, null);
                var getlistproduct = await _productRepository.GetProductPaging(1, 10000, null, "deleted==false;status==1");

                using (MemoryStream stream = new MemoryStream())
                {
                    request.File.CopyTo(stream);
                    using (SpreadsheetDocument doc = SpreadsheetDocument.Open(stream, false))
                    {
                        WorkbookPart workbookPart = doc.WorkbookPart;
                        Worksheet theWorksheet = ((WorksheetPart)workbookPart.GetPartById(request.SheetId)).Worksheet;
                        SheetData? thesheetdata = (SheetData?)theWorksheet?.GetFirstChild<SheetData>();
                        for (int i = (request.HeaderRow); thesheetdata is not null && i < thesheetdata.ChildElements.Count; i++)
                        {
                            Row thecurrentRow = (Row)thesheetdata.ChildElements[i];
                            ImportWarehouseDetailValidateDto ImportWarehouseDetailValidateDto = new ImportWarehouseDetailValidateDto()
                            {
                                Row = thecurrentRow.RowIndex
                            };
                            foreach (ExcelValidateField field in request.ListField)
                            {
                                if (field.IndexColumn >= 0 && field.IndexColumn < thecurrentRow.ChildElements.Count)
                                {
                                    Cell thecurrentCell = thecurrentRow.Elements<Cell>().FirstOrDefault(cell => GetColumnIndex(cell.CellReference) == field.IndexColumn);
                                    if (thecurrentCell != null)
                                    {
                                        string cellValue = "";
                                        if (thecurrentCell.DataType != null && thecurrentCell.DataType == CellValues.SharedString)
                                        {
                                            int id;
                                            if (Int32.TryParse(thecurrentCell.InnerText, out id))
                                            {
                                                SharedStringItem item = workbookPart.SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>().ElementAt(id);
                                                if (item != null && item.Text != null)
                                                {
                                                    cellValue = item.Text.Text;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            cellValue = (thecurrentCell.CellValue == null) ? thecurrentCell.InnerText : thecurrentCell.CellValue.Text;
                                        }
                                        switch (field.Field)
                                        {
                                            case "ProductCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    ImportWarehouseDetailValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = getlistproduct.Where(x => x.Code.ToLower().Trim().Equals(cellValue.ToLower().Trim())).FirstOrDefault();
                                                    if (getproduct != null)
                                                    {
                                                        ImportWarehouseDetailValidateDto.ProductId = getproduct?.Id;
                                                        ImportWarehouseDetailValidateDto.ProductName = getproduct?.Name;
                                                        ImportWarehouseDetailValidateDto.UnitType = getproduct?.UnitType;
                                                        ImportWarehouseDetailValidateDto.UnitCode = getproduct?.UnitCode;
                                                    }
                                                    else
                                                    {
                                                        ImportWarehouseDetailValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                ImportWarehouseDetailValidateDto.ProductCode = cellValue;
                                                break;
                                            case "ProductName":
                                                if (ImportWarehouseDetailValidateDto.ProductName != null && !ImportWarehouseDetailValidateDto.ProductName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    ImportWarehouseDetailValidateDto.Errors.Add("productName donotmatch");
                                                    ImportWarehouseDetailValidateDto.ProductName = cellValue;
                                                }
                                                break;
                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    ImportWarehouseDetailValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistunti.FirstOrDefault(a => ImportWarehouseDetailValidateDto.ProductCode != null && ImportWarehouseDetailValidateDto.UnitType != null && cellValue != null &&
                                                        a.GroupUnitCode != null &&
                                                        a.GroupUnitCode.ToLower() == ImportWarehouseDetailValidateDto.UnitType.ToLower() && cellValue.ToLower() == a.Code.ToLower());
                                                    if (unit == null)
                                                    {
                                                        ImportWarehouseDetailValidateDto.Errors.Add("unitCode incorrect");
                                                    }
                                                    else
                                                    {
                                                        ImportWarehouseDetailValidateDto.UnitId = unit.Id;
                                                        ImportWarehouseDetailValidateDto.UnitCode = unit.Code;
                                                        ImportWarehouseDetailValidateDto.UnitName = unit.Name;
                                                    }
                                                }
                                                break;
                                            case "UnitName":
                                                if (ImportWarehouseDetailValidateDto.UnitName != null && !ImportWarehouseDetailValidateDto.UnitName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    ImportWarehouseDetailValidateDto.Errors.Add("UnitName donotmatch");
                                                    ImportWarehouseDetailValidateDto.UnitName = cellValue;
                                                }
                                                break;
                                            case "QuantityRequest":
                                                try
                                                {
                                                    double quantityRequest;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out quantityRequest))
                                                        {
                                                            ImportWarehouseDetailValidateDto.Errors.Add("quantityRequest notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (quantityRequest <= 0)
                                                            {
                                                                ImportWarehouseDetailValidateDto.Errors.Add("quantityRequest mustbegreaterthan0");

                                                            }
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    ImportWarehouseDetailValidateDto.Errors.Add("quantityRequest notincorrectformat");
                                                }
                                                ImportWarehouseDetailValidateDto.QuantityRequest = cellValue.Replace(",", ".");
                                                break;
                                            case "ExpectedDate":
                                                if (!string.IsNullOrEmpty(cellValue))
                                                {
                                                    double excelDateValue;
                                                    if (double.TryParse(cellValue, out excelDateValue))
                                                    {
                                                        ImportWarehouseDetailValidateDto.ExpectedDate = DateTime.FromOADate(excelDateValue).ToString("yyyy/MM/dd");
                                                    }
                                                    else
                                                    {
                                                        ImportWarehouseDetailValidateDto.ExpectedDate = cellValue;
                                                        ImportWarehouseDetailValidateDto.Errors.Add("DateNeed notincorrectformat");
                                                    }
                                                }
                                                else
                                                {
                                                    ImportWarehouseDetailValidateDto.ExpectedDate = cellValue;
                                                }
                                                break;
                                            case "Note":
                                                ImportWarehouseDetailValidateDto.Note = cellValue.Replace("\r\n", ". ").Replace("\n", ". "); ;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(ImportWarehouseDetailValidateDto.ProductCode))
                            {
                                result.Add(ImportWarehouseDetailValidateDto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { }
            return result;
        }
        public async Task<PagedResult<List<ImportWarehouseDto>>> Handle(ImportWarehousePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ImportWarehouseDto>>();
            var fopRequest = FopExpressionBuilder<ImportWarehouse>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            Guid? accountId = null;
            if (_context.QueryMyData())
            {
                accountId = _objectRepository.GetByAccountId(_context.GetUserId()).Result.Id;
            }
            var (datas, count) = await _repository.Filter(request.Keyword, accountId, fopRequest);

            var data = datas.Select(a => new ImportWarehouseDto()
            {
                Id = a.Id,
                Code = a.Code,
                VendorName = a.VendorName,
                VendorCode = a.VendorCode,
                OrderCode = a.OrderCode,
                Reason = a.Reason,
                ReasonId = a.ReasonId,
                EmployeeId = a.EmployeeId,
                EmployeeCode = a.EmployeeCode,
                EmployeeName = a.EmployeeName,
                WarehouseName = a.WarehouseName,
                DeliveryMethodName = a.DeliveryMethodName,
                ExpectedDate = a.ExpectedDate,
                RequestDate = a.RequestDate,
                ReceiptStatus = a.ReceiptStatus,
                ShippingMethodName = a.ShippingMethodName,
                Note = a.Note,
                Status = a.Status,
                AsnCode = a.AsnCode
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(ImportWarehouseQueryComboBox request, CancellationToken cancellationToken)
        {
            var ImportWarehouses = await _repository.GetListCbx(request.Status);
            var result = ImportWarehouses.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code
            });
            return result;
        }
    }
}
