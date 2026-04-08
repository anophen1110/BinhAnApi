using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

   
    public class PriceListDetailQueryByPriceListId : IQuery<PriceListDetailDto>
    {
        public PriceListDetailQueryByPriceListId()
        {
        }

        public PriceListDetailQueryByPriceListId(Guid Id)
        {
            PriceListlId = Id;
        }

        public Guid PriceListlId { get; set; }
    }
     
    public class PriceListDetailQueryByItemId : IQuery<IEnumerable<PriceListDetailDto>>
    {
        public PriceListDetailQueryByItemId()
        {
        }

        public PriceListDetailQueryByItemId(Guid Id)
        {
            ItemId = Id;
        }

        public Guid ItemId { get; set; }
    }

    public class ValidateExcelPLDetailQuery : IQuery<List<PLDetailValidateDto>>
    {
        public ValidateExcelPLDetailQuery(IFormFile file, string sheetId, int headerRow, List<ExcelValidateField> listField)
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

    public class PriceListDetailQueryHandler : IQueryHandler<PriceListDetailQueryByItemId, IEnumerable<PriceListDetailDto>>,
        IQueryHandler<ValidateExcelPLDetailQuery, List<PLDetailValidateDto>>

    {
        private readonly IPriceListDetailRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IPriceListRepository _PriceListRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitRepository _unitRepository;
        public PriceListDetailQueryHandler(IPriceListDetailRepository PriceListDetailRespository, IPriceListRepository PriceListRespository, IObjectRepository vendorRepository, IProductRepository productRepository, IUnitRepository unitRepository)
        {
            _repository = PriceListDetailRespository;
            _PriceListRepository = PriceListRespository;
            _productRepository = productRepository;
            _unitRepository = unitRepository;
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
        public async Task<List<PLDetailValidateDto>> Handle(ValidateExcelPLDetailQuery request, CancellationToken cancellationToken)
        {
            List<PLDetailValidateDto> result = new List<PLDetailValidateDto>();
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
                            PLDetailValidateDto PLDetailValidateDto = new PLDetailValidateDto()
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
                                                    PLDetailValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = getlistproduct.Where(x => x.Code.ToLower().Trim().Equals(cellValue.ToLower().Trim())).FirstOrDefault();
                                                    if (getproduct != null)
                                                    {
                                                        PLDetailValidateDto.ProductId = getproduct?.Id;
                                                        PLDetailValidateDto.ProductName = getproduct?.Name;
                                                        PLDetailValidateDto.UnitCode = getproduct?.UnitCode;
                                                        PLDetailValidateDto.UnitName = getproduct?.UnitName;
                                                    }
                                                    else
                                                    {
                                                        PLDetailValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                PLDetailValidateDto.ProductCode = cellValue;
                                                break;
                                            case "ProductName":
                                                if (!String.IsNullOrEmpty(cellValue) & PLDetailValidateDto.ProductName != null && !PLDetailValidateDto.ProductName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    PLDetailValidateDto.Errors.Add("productName donotmatch");
                                                    PLDetailValidateDto.ProductName = cellValue;
                                                }
                                                break;
                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    PLDetailValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistunti.FirstOrDefault(a => PLDetailValidateDto.ProductCode != null && PLDetailValidateDto.UnitCode != null && cellValue != null &&
                                                        a.Code.ToLower() == PLDetailValidateDto.UnitCode.ToLower() && cellValue.ToLower() == a.Code.ToLower());
                                                    if (unit == null)
                                                    {
                                                        PLDetailValidateDto.Errors.Add("unitCode incorrect");
                                                    }
                                                    else
                                                    {
                                                        PLDetailValidateDto.UnitId = unit.Id;
                                                        PLDetailValidateDto.UnitName = unit.Name;
                                                    }
                                                }
                                                PLDetailValidateDto.UnitCode = cellValue;
                                                break;
                                            case "UnitName":
                                                if (!String.IsNullOrEmpty(cellValue) & PLDetailValidateDto.UnitName != null && !PLDetailValidateDto.UnitName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    PLDetailValidateDto.Errors.Add("UnitName donotmatch");
                                                    PLDetailValidateDto.UnitName = cellValue;

                                                }
                                                break;
                                            case "QuantityMin":
                                                try
                                                {
                                                    double QuantityMin;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out QuantityMin))
                                                        {
                                                            PLDetailValidateDto.Errors.Add("minQuantity notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (QuantityMin < 0)
                                                            {
                                                                PLDetailValidateDto.Errors.Add("minQuantity mustbegreaterorequalthan0");
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        PLDetailValidateDto.Errors.Add("minQuantity isRequired");
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PLDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PLDetailValidateDto.QuantityMin = cellValue.Replace(",", ".");
                                                break;
                                            case "UnitPrice":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PLDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (amount < 0)
                                                            {
                                                                PLDetailValidateDto.Errors.Add("UnitPrice mustbegreaterorequalthan0");

                                                            }
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PLDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PLDetailValidateDto.UnitPriceBuy = cellValue.Replace(",", ".");
                                                break;               
                                            case "Note":
                                                PLDetailValidateDto.Note = cellValue.Replace("\r\n", ". ").Replace("\n", ". "); ;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(PLDetailValidateDto.ProductCode))
                            {
                                result.Add(PLDetailValidateDto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { }
            return result;
        }

        public async Task<IEnumerable<PriceListDetailDto>> Handle(PriceListDetailQueryByItemId request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetByItemId(request.ItemId);
            var result = items.Select(x => new PriceListDetailDto() 
            {
                Id = x.Id,
                PriceListId = x.PriceListId,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                QuantityMin = x.QuantityMin,
                FixPrice = x.FixPrice,
                UnitType= x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                CreatedBy = x.PriceList.CreatedBy,
                CreatedByName = x.PriceList.CreatedByName,
                CreatedDate = x.PriceList.CreatedDate,
                UpdatedBy = x.PriceList.UpdatedBy,
                UpdatedByName = x.PriceList.UpdatedByName,
                UpdatedDate = x.PriceList.UpdatedDate,
            });
            return result;
        }
    }
}
