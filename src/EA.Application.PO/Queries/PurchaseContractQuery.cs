using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using Humanizer;
using MassTransit.Initializers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Globalization;

namespace EA.Application.PO.Queries
{
    public class PurchaseContractQueryAll : IQuery<IEnumerable<PurchaseContractDto>>
    {
        public PurchaseContractQueryAll() { }
    }
    public class PurchaseContractQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public PurchaseContractQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status
        {
            get;
            set;
        }
    }
    public class PurchaseContractQueryById : IQuery<PurchaseContractDto>
    {
        public PurchaseContractQueryById(Guid Id, string? cultureName = null)
        {
            PurchaseContractId = Id;
            CultureName = cultureName;
        }
        public Guid PurchaseContractId
        {
            get;
            set;
        }
        public string? CultureName { get; set; }
    }
    public class GetPurchaseOrderByContractDetailId : IQuery<IEnumerable<PurchaseOrderDto>>
    {
        public GetPurchaseOrderByContractDetailId(Guid Id)
        {
            ContractDetailId = Id;
        }
        public Guid ContractDetailId
        {
            get;
            set;
        }
    }
    public class ValidateExcelPurchaseContractDetailQuery : IQuery<List<PurchaseContractDetailValidateDto>>
    {
        public ValidateExcelPurchaseContractDetailQuery(IFormFile file, string sheetId, int headerRow, Guid organizationId, List<ExcelValidateField> listField)
        {
            File = file;
            ListField = listField;
            SheetId = sheetId;
            HeaderRow = headerRow;
            OrganizationId = organizationId;
        }
         public Guid OrganizationId { get; set; }
        public string SheetId
        {
            get;
            set;
        } = null!;
        public IFormFile File
        {
            get;
            set;
        }
        public int HeaderRow
        {
            get;
            set;
        }
        public List<ExcelValidateField> ListField
        {
            get;
            set;
        }
    }
    public class PurchaseContractPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseContractDto>>>
    {
        public PurchaseContractPagingQuery(string? keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword
        {
            get;
            set;
        }
        public string? Filter
        {
            get;
            set;
        }
        public string? Order
        {
            get;
            set;
        }
        public int PageNumber
        {
            get;
            set;
        }
        public int PageSize
        {
            get;
            set;
        }
    }
    public class PurchaseContractQueryHandler : IQueryHandler<PurchaseContractQueryComboBox, IEnumerable<ComboBoxDto>>,
        IQueryHandler<PurchaseContractQueryAll, IEnumerable<PurchaseContractDto>>,
        IQueryHandler<GetPurchaseOrderByContractDetailId, IEnumerable<PurchaseOrderDto>>,
        IQueryHandler<PurchaseContractQueryById, PurchaseContractDto>,
        IQueryHandler<PurchaseContractPagingQuery, PagedResult<List<PurchaseContractDto>>>,
        IQueryHandler<ValidateExcelPurchaseContractDetailQuery, List<PurchaseContractDetailValidateDto>>
    {
        private readonly IPurchaseContractRepository _repository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly ITaxCategoryRepository _taxCategoryRepository;
        private readonly IOrderMappingContractRepository _orderMappingContractRepository;
        private readonly IContextUser _context;
        private readonly IObjectRepository _objectRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        public PurchaseContractQueryHandler(
            IPurchaseContractRepository purchaseContractRepository,
            IPurchaseProductRepository purchaseOrderDetailRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IPaymentInfomationRepository paymentInfomationRepository,
            IProductRepository productRepository,
            IUnitRepository unitRepository,
            ITaxCategoryRepository taxCategoryRepository,
            IOrderMappingContractRepository orderMappingContractRepository,
            IContextUser context,
            IObjectRepository objectRepository,
            IPurchaseRequestRepository purchaseRequestRepository)
        {
            _repository = purchaseContractRepository;
            _purchaseProductRepository = purchaseOrderDetailRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _paymentInfomationRepository = paymentInfomationRepository;
            _productRepository = productRepository;
            _unitRepository = unitRepository;
            _taxCategoryRepository = taxCategoryRepository;
            _orderMappingContractRepository = orderMappingContractRepository;
            _context = context;
            _objectRepository = objectRepository;
            _purchaseRequestRepository=purchaseRequestRepository;
        }
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            return char.ToUpper(input[0]) + input.Substring(1);
        }
        public async Task<PurchaseContractDto> Handle(PurchaseContractQueryById request, CancellationToken cancellationToken)
        {
            var a = await _repository.GetById(request.PurchaseContractId);
            if (a == null) return null;

            var details = await _purchaseProductRepository.GetByParentId(a.Id);
            //lấy liên kết
            List<RefDocumentDto> related = new List<RefDocumentDto>();
            var listOrder = await _purchaseOrderRepository.GetByContract(a.Id);
            if (listOrder.Any())
            {
                var _ = listOrder.Select(x => new RefDocumentDto()
                {
                    Id = x.Id,
                    RefId = x.Id,
                    RefCode = x.Code,
                    RefResourceCode = ResourceCodeDefine.DeNghiMuaHang,
                    DocumentCode = a.Code,
                    DocumentId= a.Id,
                    DocumentResourceCode = ResourceCodeDefine.HopDongMua
                }).ToList();
                related.AddRange(_);
            }
            var listPurRequestId = details.Where(x => x.PurchaseRequestId != null).Select(x => (Guid)x.PurchaseRequestId).ToList();
            if (listPurRequestId.Any())
            {
                var listPurRequest = await _purchaseRequestRepository.GetByIds(listPurRequestId);
                var _ = listPurRequest.Select(x => new RefDocumentDto()
                {
                    Id = x.Id,
                    RefId = x.Id,
                    RefCode = x.Code,
                    RefResourceCode = ResourceCodeDefine.DonMuaHang,
                    DocumentCode = a.Code,
                    DocumentId= a.Id,
                    DocumentResourceCode = ResourceCodeDefine.HopDongMua
                }).ToList();
                related.AddRange(_);
            }
            //
            var _details = details?.Select((x, i) =>
            {
                var r = ObjectMapper<PurchaseProduct, PurchaseProductDto>.MapToObject<PurchaseProductDto>(x);
                r.STT = i + 1;
                return r;
            }).OrderBy(x => x.DisplayOrder).ToList();
            var result = ObjectMapper<PurchaseContract, PurchaseContractDto>.MapToObject<PurchaseContractDto>(a);
            result.ListRelate = related.ToList();
            result.Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(a.File) ? "" : a.File);
            result.PurchaseContractDetail = _details;
            result.TotalAmount = _details.Sum(x => x.TotalAmount);
            result.TotalAmountText = CapitalizeFirstLetter(((long)(result.TotalAmount ?? 0)).ToWords(new CultureInfo(request.CultureName ?? "vi-VN"))) + "." ?? "";
            return result;
        }
        public async Task<IEnumerable<PurchaseContractDto>> Handle(PurchaseContractQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAll();
            var result = items.Select(a => new PurchaseContractDto() { });
            return result;
        }
        public async Task<IEnumerable<PurchaseOrderDto>> Handle(GetPurchaseOrderByContractDetailId request, CancellationToken cancellationToken)
        {
            var detail = await _purchaseProductRepository.GetById(request.ContractDetailId);
            List<Guid> listDetailId = new List<Guid>();
            listDetailId.Add(request.ContractDetailId);
            if (detail.OrderDetailId != null)
            {
                //Id chi tiết đơn mua tạo chi tiết
                listDetailId.Add((Guid)detail.OrderDetailId);
            }
            var items = await _purchaseProductRepository.GetPurchaseOrderByContractDetailId(listDetailId);
            var result = items?.Where(x => x != null).Select(item => new PurchaseOrderDto()
            {
                Id = item.Id,
                Code = item.Code,
                VendorCode = item.VendorCode,
                VendorName = item.VendorName,
                PurchaseType = item.PurchaseType,
                PurchaseTypeId = item.PurchaseTypeId,
                CurrencyCode = item.CurrencyCode,
                CurrencyName = item.CurrencyName,
                PaymentStatus = item.PaymentStatus,
                PurchaseDate = item.PurchaseDate,
                Status = item.Status,
                CreatedDate = item.CreatedDate
            }).ToList();
            return result;
        }
        public async Task<PagedResult<List<PurchaseContractDto>>> Handle(PurchaseContractPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseContractDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseContractPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            Guid? accountId = null;
            if (_context.QueryMyData())
            {
                accountId = _objectRepository.GetByAccountId(_context.GetUserId()).Result.Id;
            }
            var (datas, count) = await _repository.Filter(request.Keyword, accountId, fopRequest);
            var data = datas.Select(a => new PurchaseContractDto()
            {
                Id = a.Id,
                Code = a.Code,
                Name = a.Name,
                AbstractText = a.AbstractText,
                SignDate = a.SignDate,
                ContractTypeName = a.ContractTypeName,
                ContractTypeCode = a.ContractTypeCode,
                ContractTypeId = a.ContractTypeId,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                ValidityStatus = a.ValidityStatus,
                PaymentDate = a.PaymentDate,
                DeliveryDate = a.DeliveryDate,
                CurrencyCode = a.CurrencyCode,
                CurrencyName = a.CurrencyName,
                Calculation = a.Calculation,
                VendorId = a.VendorId,
                VendorName = a.VendorName,
                VendorCode = a.VendorCode,
                Vendor = a.Vendor,
                VendorContactName = a.VendorContactName,
                VendorContactId = a.VendorContactId,
                VendorAddress = a.VendorAddress,
                VendorAddressId = a.VendorAddressId,
                RepresentedPurchase = a.RepresentedPurchase,
                RepresentedPurchaseId = a.RepresentedPurchaseId,
                RepresentedSale = a.RepresentedSale,
                RepresentedSaleId = a.RepresentedSaleId,
                TaxCode = a.TaxCode,
                DiscountPercent = a.DiscountPercent,
                DiscountType = a.DiscountType,
                GroupEmployeeName = a.GroupEmployeeName,
                PurchaseEmployeeName = a.PurchaseEmployeeName,
                PaymentTermName = a.PaymentTermName,
                ContractTermId = a.ContractTermId,
                ContractTermName = a.ContractTermName,
                PaymentMethodId = a.PaymentMethodId,
                PaymentTermId = a.PaymentTermId,
                PaymentMethodName = a.PaymentMethodName,
                FromOrder = a.FromOrder,
                FromOrderStartDate = a.FromOrderStartDate,
                FromOrderEndDate = a.FromOrderEndDate,
                CreatedByName = a.CreatedByName,
                UpdatedByName = a.UpdatedByName,
                CreatedDate = a.CreatedDate,
                UpdatedDate = a.UpdatedDate,
                Note = a.Note,
                Status = a.Status,
                ValueLiquidation = a.ValueLiquidation,
                LiquidationDate = a.LiquidationDate,
                LiquidationReason = a.LiquidationReason,
                ValuePaid = a.ValuePaid,
                ValueImplemented = a.ValueImplemented,
                IsBeforeUsingSoftware = a.IsBeforeUsingSoftware,
                TotalAmount = a.TotalAmount
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(PurchaseContractQueryComboBox request, CancellationToken cancellationToken)
        {
            var PurchaseContracts = await _repository.GetListCbx(request.Status);
            var result = PurchaseContracts.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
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
        public async Task<List<PurchaseContractDetailValidateDto>> Handle(ValidateExcelPurchaseContractDetailQuery request, CancellationToken cancellationToken)
        {
            List<PurchaseContractDetailValidateDto> result = new List<PurchaseContractDetailValidateDto>();
            try
            {
                var filter = "deleted==false;status==1";

                if (request.OrganizationId != null)
                {
                    filter += $";organizationId=={request.OrganizationId}";
                }

                var getlistproduct = await _productRepository.GetProductPaging(
                    1, 10000, null, filter
                );
                var taxlist = await _taxCategoryRepository.GetListBox();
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
                            PurchaseContractDetailValidateDto PurchaseContractDetailValidateDto = new PurchaseContractDetailValidateDto()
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
                                                    PurchaseContractDetailValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = getlistproduct.Where(x => x.Code.ToLower().Trim().Equals(cellValue.ToLower().Trim())).FirstOrDefault();
                                                    if (getproduct != null)
                                                    {
                                                        PurchaseContractDetailValidateDto.ProductId = getproduct?.Id;
                                                        PurchaseContractDetailValidateDto.ProductName = getproduct?.Name;
                                                        PurchaseContractDetailValidateDto.UnitCode = getproduct?.UnitCode;
                                                        PurchaseContractDetailValidateDto.UnitName = getproduct?.UnitName;


                                                    }
                                                    else
                                                    {
                                                        PurchaseContractDetailValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                PurchaseContractDetailValidateDto.ProductCode = cellValue;
                                                break;
                                            case "ProductName":
                                                if (!String.IsNullOrEmpty(cellValue) && PurchaseContractDetailValidateDto.ProductName != null && !PurchaseContractDetailValidateDto.ProductName.ToLower().Trim().Equals(cellValue.ToLower().Trim()))
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("productName donotmatch");
                                                    PurchaseContractDetailValidateDto.ProductName = cellValue;
                                                }
                                                break;
                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistproduct.FirstOrDefault(a => PurchaseContractDetailValidateDto.ProductCode != null && PurchaseContractDetailValidateDto.UnitCode != null && cellValue != null &&
                                                    a.Code.ToLower() == PurchaseContractDetailValidateDto.ProductCode.ToLower() && cellValue.ToLower() == a.UnitCode.ToLower());

                                                    if (unit == null)
                                                    {
                                                        PurchaseContractDetailValidateDto.Errors.Add("unitCode incorrect");
                                                    }
                                                    else
                                                    {
                                                        PurchaseContractDetailValidateDto.UnitId = unit.UnitId;
                                                        PurchaseContractDetailValidateDto.UnitType = unit.UnitType;
                                                        PurchaseContractDetailValidateDto.UnitName = unit.UnitName;
                                                    }
                                                }
                                                PurchaseContractDetailValidateDto.UnitCode = cellValue;

                                                break;
                                            case "Quantity":
                                                try
                                                {
                                                    double quantityRequest;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out quantityRequest))
                                                        {
                                                            PurchaseContractDetailValidateDto.Errors.Add("Quantity notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (quantityRequest < 0)
                                                            {
                                                                PurchaseContractDetailValidateDto.Errors.Add("Quantity mustbegreaterorequalthan0");

                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        PurchaseContractDetailValidateDto.Errors.Add("Quantity isRequired");
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseContractDetailValidateDto.Quantity = cellValue.Replace(",", ".");
                                                break;
                                            case "UnitPrice":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseContractDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (amount < 0)
                                                            {
                                                                PurchaseContractDetailValidateDto.Errors.Add("UnitPrice mustbegreaterorequalthan0");

                                                            }
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseContractDetailValidateDto.UnitPrice = cellValue.Replace(",", ".");
                                                break;
                                            case "DiscountPercent":
                                                try
                                                {
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        double amount;
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseContractDetailValidateDto.Errors.Add("percentDiscount notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (amount < 0)
                                                            {
                                                                PurchaseContractDetailValidateDto.Errors.Add("percentDiscount mustbegreaterorequalthan0");

                                                            }
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseContractDetailValidateDto.DiscountPercent = cellValue.Replace(",", ".");
                                                break;
                                            case "DiscountAmount":
                                                try
                                                {
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        double amount;
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseContractDetailValidateDto.Errors.Add("amountDiscount notincorrectformat");
                                                        }
                                                    }

                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseContractDetailValidateDto.DiscountAmount = cellValue.Replace(",", ".");
                                                break;
                                            case "Tax":
                                                try
                                                {
                                                    if (!string.IsNullOrEmpty(cellValue))
                                                    {
                                                        var taxcheck = taxlist.Where(x => x.Name == cellValue || x.Code == cellValue).FirstOrDefault();
                                                        if (taxcheck != null)
                                                        {
                                                            PurchaseContractDetailValidateDto.TaxCategoryId = taxcheck.Id.ToString();
                                                            PurchaseContractDetailValidateDto.Tax = taxcheck.Name.ToString();
                                                            PurchaseContractDetailValidateDto.TaxRate = taxcheck.Rate.ToString();
                                                        }
                                                        else
                                                        {
                                                            PurchaseContractDetailValidateDto.Errors.Add("tax incorrect");
                                                            PurchaseContractDetailValidateDto.Tax = cellValue;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        PurchaseContractDetailValidateDto.Tax = null;
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseContractDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                break;
                                            case "Note":
                                                PurchaseContractDetailValidateDto.Note = cellValue.Replace("\r\n", ". ").Replace("\n", ". "); ;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(PurchaseContractDetailValidateDto.ProductCode))
                            {
                                result.Add(PurchaseContractDetailValidateDto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { }
            return result;
        }
    }
}