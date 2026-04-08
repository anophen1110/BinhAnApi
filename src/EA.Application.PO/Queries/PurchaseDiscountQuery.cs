using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Numerics;

namespace EA.Application.PO.Queries
{

    public class PurchaseDiscountQueryAll : IQuery<IEnumerable<PurchaseDiscountDto>>
    {
        public PurchaseDiscountQueryAll()
        {
        }
    }

    public class PurchaseDiscountQueryCheckCode : IQuery<bool>
    {

        public PurchaseDiscountQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }

    public class PurchaseDiscountQueryById : IQuery<PurchaseDiscountDto>
    {
        public PurchaseDiscountQueryById()
        {
        }

        public PurchaseDiscountQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }

    public class PurchaseDiscountPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseDiscountDto>>>
    {
        public PurchaseDiscountPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }
    public class ValidateExcelPurchaseDiscountDetailQuery : IQuery<List<PurchaseDiscountDetailValidateDto>>
    {
        public ValidateExcelPurchaseDiscountDetailQuery(IFormFile file, string sheetId, int headerRow, List<ExcelValidateField> listField)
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
    public class PurchaseDiscountQueryHandler :
                                             IQueryHandler<PurchaseDiscountQueryAll, IEnumerable<PurchaseDiscountDto>>,
                                             IQueryHandler<PurchaseDiscountQueryCheckCode, bool>,
                                             IQueryHandler<PurchaseDiscountQueryById, PurchaseDiscountDto>,
                                             IQueryHandler<PurchaseDiscountPagingQuery, PagedResult<List<PurchaseDiscountDto>>>,
                                             IQueryHandler<ValidateExcelPurchaseDiscountDetailQuery, List<PurchaseDiscountDetailValidateDto>>

    {

        private readonly IPurchaseDiscountRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IObjectAddressRepository _objectAddressRepository;
        private readonly IPurchaseDiscountProductRepository _purchaseDiscountProductRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly ITaxCategoryRepository _taxCategoryRepository;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        public PurchaseDiscountQueryHandler(
            IPurchaseDiscountRepository purchaseDiscountRepository,
            IObjectRepository objectRepository,
            IObjectAddressRepository objectAddressRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IPurchaseDiscountProductRepository purchaseDiscountProductRepository,
            IProductRepository productRepository,
            IUnitRepository unitRepository,
            ITaxCategoryRepository taxCategoryRepository,
            IPaymentInfomationRepository paymentInfomationRepository)
        {
            _repository = purchaseDiscountRepository;
            _objectRepository = objectRepository;
            _objectAddressRepository = objectAddressRepository;
            _purchaseDiscountProductRepository = purchaseDiscountProductRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _productRepository = productRepository;
            _unitRepository = unitRepository;
            _taxCategoryRepository = taxCategoryRepository;
            _paymentInfomationRepository= paymentInfomationRepository;
        }
        public async Task<bool> Handle(PurchaseDiscountQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<PurchaseDiscountDto> Handle(PurchaseDiscountQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            var employee = await _objectRepository.GetById(item.EmployeeId ?? Guid.Empty);
            var vendor = await _objectRepository.GetById(item.VendorId ?? Guid.Empty);
            var vendorAddress = await _objectAddressRepository.GetById(item.VendorAddressId ?? Guid.Empty);
            var details = await _purchaseDiscountProductRepository.GetByParentId(item.Id);

            var listPurchaseProductId = details.Select(x => x.PurchaseProductId ?? Guid.Empty).ToList();
            var discountProducts = await _purchaseDiscountProductRepository.GetByListParentId(listPurchaseProductId);
            var purchaseProducts = await _purchaseProductRepository.GetByListId(listPurchaseProductId);

            var itemExchangeRateCalc = item.ExchangeRate == null ? 1 : (item.Calculation == "/" ? 1 / item.ExchangeRate : item.ExchangeRate);

            //danh sách thanh toán
            IEnumerable<PaymentInfomation> paymentInfomations = await _paymentInfomationRepository.GetByRecordId(item.Id);
            var listPaymentOrder = paymentInfomations?.SelectMany(x => x.PaymentInfomations).ToList();
            var _PaymentInfomations = paymentInfomations?.Select(x => new PaymentInfomationDto()
            {
                AccBankReceiveId = x.AccBankReceiveId,
                AccBankReceiveName = x.AccBankReceiveName,
                AccBankReceiveNumber = x.AccBankReceiveNumber,
                BankShortName = x.BankShortName,
                BankBranch = x.BankBranch,
                BankId = x.BankId,
                BankName = x.BankName,
                BankCode = x.BankCode,
                Amount = x.Amount,
                Date = x.Date,
                EmployeeCode = x.EmployeeCode,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeName,
                Id = x.Id,
                PaymentMethodId = x.PaymentMethodId,
                PaymentMethodName = x.PaymentMethodName,
                RecordCode = x.RecordCode,
                RecordId = x.RecordId,
                Status = x.Status,
                Reason = x.Reason,
                Type = x.Type,
                Code= x.Code,
                PaymentInfomationId = x.PaymentInfomationId,
                Child = x.PaymentInfomations.Select(y => new PaymentInfomationDto()
                {
                    AccBankReceiveId = y.AccBankReceiveId,
                    AccBankReceiveName = y.AccBankReceiveName,
                    AccBankReceiveNumber = y.AccBankReceiveNumber,
                    BankShortName = y.BankShortName,
                    BankBranch = y.BankBranch,
                    BankId = y.BankId,
                    BankName = y.BankName,
                    BankCode = y.BankCode,
                    Amount = y.Amount,
                    Date = y.Date,
                    EmployeeCode = y.EmployeeCode,
                    EmployeeId = y.EmployeeId,
                    EmployeeName = y.EmployeeName,
                    Id = y.Id,
                    PaymentMethodId = y.PaymentMethodId,
                    PaymentMethodName = y.PaymentMethodName,
                    RecordCode = y.RecordCode,
                    RecordId = y.RecordId,
                    Status = y.Status,
                    Reason = y.Reason,
                    Type = y.Type,
                    Code= y.Code,
                    PaymentInfomationId = y.PaymentInfomationId,
                }).ToList()
            }).ToList();

            var _details = details.Select((x, i) =>
            {
                var purchaseProduct = purchaseProducts.Where(a => a.Id == x.PurchaseProductId).FirstOrDefault();
                //Số tiền đã giảm giá của chi tiết đơn mua (cả duyệt chưa duyệt)
                var discountedAmount = discountProducts.Where(a => a.PurchaseProductId == x.PurchaseProductId).Sum(x => x.TotalAmount);
                return new PurchaseDiscountProductDto()
                {
                    STT = i + 1,
                    Id = x.Id,
                    PurchaseDiscountId = x.PurchaseDiscountId,
                    PurchaseOrderId = x.PurchaseOrderId,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    PurchaseProductId = x.PurchaseProductId,
                    ProductName = x.ProductName,
                    ProductCode = x.ProductCode,
                    ProductId = x.ProductId,
                    ProductImage = x.ProductImage,
                    Quantity = x.Quantity,
                    QuantityOrder = purchaseProduct?.Quantity ?? 0,
                    ActualQuantityReturned = purchaseProduct?.ActualQuantityReturned ?? 0,
                    ReasonDiscount = x.ReasonDiscount,
                    CurrencyCode = item.CurrencyCode,
                    TaxCategoryId = x.TaxCategoryId,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    UnitPrice = x.UnitPrice,
                    UnitPriceExchange = x.UnitPrice * itemExchangeRateCalc,
                    UnitId = x.UnitId,
                    UnitName = x.UnitName,
                    UnitCode = x.UnitCode,
                    GroupUnitId = x.GroupUnitId,
                    UnitType = x.UnitType,
                    DisplayOrder = x.DisplayOrder,
                    AmountNoTax = x.AmountNoTax,
                    AmountTax = x.AmountTax,
                    DiscountedAmount = discountedAmount - x.TotalAmount,
                    //Tổng tiền chi tiết đơn mua
                    TotalAmountPurchaseProduct = purchaseProduct?.TotalAmount ?? 0,
                    TotalAmount = x.TotalAmount,
                    AmountNoTaxExchange = x.AmountNoTax * itemExchangeRateCalc,
                    AmountTaxExchange = x.AmountTax * itemExchangeRateCalc,
                    TotalAmountTaxExchange = x.TotalAmount * itemExchangeRateCalc,
                    TotalAmountExchange = x.TotalAmount * itemExchangeRateCalc,
                };
            }).ToList();
            var result = new PurchaseDiscountDto()
            {
                Id = item.Id,
                Code = item.Code,
                VendorId = item.VendorId,
                VendorName = item.VendorName,
                VendorCode = item.VendorCode,
                VendorImage = vendor?.Image,
                VendorAddressId = item.VendorAddressId,
                VendorAddress = vendorAddress != null
                 ? string.Join(", ", new[]
                    {
                        vendorAddress.Address,
                        vendorAddress.Ward,
                        vendorAddress.District,
                        vendorAddress.Province,
                        vendorAddress.Country
                    }.Where(addressPart => !string.IsNullOrEmpty(addressPart)))
                : null,
                EmployeeId = item.EmployeeId,
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName,
                Employee = string.Format("{0} - {1}", item.EmployeeCode, item.EmployeeName),
                EmployeeImage = employee?.Image,
                PurchaseOrderId = item.PurchaseOrderId,
                PurchaseOrderCode = item.PurchaseOrderCode,
                CurrencyCode = item.CurrencyCode,
                CurrencyName = item.CurrencyName,
                ExchangeRate = item.ExchangeRate,
                Calculation = item.Calculation,
                Note = item.Note,
                Status = item.Status,
                DiscountDate = item.DiscountDate,
                ApproveBy = item.ApproveBy,
                ApproveDate = item.ApproveDate,
                ApproveByName = item.ApproveByName,
                ApproveComment = item.ApproveComment,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                AmountTax = _details.Sum(x => x.AmountTax),
                AmountNoTax = _details.Sum(x => x.AmountNoTax),
                TotalAmount = _details.Sum(x => x.TotalAmount),
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(item.File) ? "" : item.File),
                Details = _details,
                PaymentInfomation = _PaymentInfomations
            };
            return result;
        }

        public async Task<IEnumerable<PurchaseDiscountDto>> Handle(PurchaseDiscountQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAll();
            var result = items.Select(item => new PurchaseDiscountDto()
            {
                Id = item.Id,
                Code = item.Code,
                VendorId = item.VendorId,
                VendorName = item.VendorName,
                VendorCode = item.VendorCode,
                VendorAddressId = item.VendorAddressId,
                //VendorAddress = string.Format("{0}, {1}, {2}, {3}", item.VendorAddress?.Address, item.VendorAddress?.Ward,
                //item.VendorAddress?.District, item.VendorAddress?.Province, item.VendorAddress?.Country),
                PurchaseOrderId = item.PurchaseOrderId,
                PurchaseOrderCode = item.PurchaseOrderCode,
                CurrencyCode = item.CurrencyCode,
                CurrencyName = item.CurrencyName,
                ExchangeRate = item.ExchangeRate,
                Calculation = item.Calculation,
                EmployeeId = item.EmployeeId,
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName,
                Employee = string.Format("{0} - {1}", item.EmployeeCode, item.EmployeeName),
                Note = item.Note,
                Status = item.Status,
                DiscountDate = item.DiscountDate,
                ApproveBy = item.ApproveBy,
                ApproveDate = item.ApproveDate,
                ApproveByName = item.ApproveByName,
                ApproveComment = item.ApproveComment,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
            });
            return result;
        }
        public async Task<PagedResult<List<PurchaseDiscountDto>>> Handle(PurchaseDiscountPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseDiscountDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseDiscount>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var details = await _purchaseDiscountProductRepository.GetByListParentId(datas.Select(x => x.Id).ToList());
            var data = datas.Select(item =>
            {
                var detail = details.Where(x => x.PurchaseDiscountId == item.Id);
                var amountNoTax = detail.Sum(x => x.AmountNoTax);
                var amountTax = detail.Sum(x => x.AmountTax);
                var totalAmount = detail.Sum(x => x.TotalAmount);
                return new PurchaseDiscountDto()
                {
                    Id = item.Id,
                    Code = item.Code,
                    VendorId = item.VendorId,
                    VendorName = item.VendorName,
                    VendorCode = item.VendorCode,
                    VendorAddressId = item.VendorAddressId,
                    EmployeeId = item.EmployeeId,
                    EmployeeCode = item.EmployeeCode,
                    EmployeeName = item.EmployeeName,
                    Employee = string.Format("{0} - {1}", item.EmployeeCode, item.EmployeeName),
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    CurrencyCode = item.CurrencyCode,
                    CurrencyName = item.CurrencyName,
                    ExchangeRate = item.ExchangeRate,
                    Calculation = item.Calculation,
                    Note = item.Note,
                    Status = item.Status,
                    DiscountDate = item.DiscountDate,
                    AmountTax = amountTax,
                    AmountNoTax = amountNoTax,
                    TotalAmount = totalAmount,
                };
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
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
        public async Task<List<PurchaseDiscountDetailValidateDto>> Handle(ValidateExcelPurchaseDiscountDetailQuery request, CancellationToken cancellationToken)
        {
            List<PurchaseDiscountDetailValidateDto> result = new List<PurchaseDiscountDetailValidateDto>();
            try
            {
                var getlistunti = await _unitRepository.GetUnitPaging(1, 500, null, null);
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
                            PurchaseDiscountDetailValidateDto PurchaseDiscountDetailValidateDto = new PurchaseDiscountDetailValidateDto()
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
                                                    PurchaseDiscountDetailValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = await _productRepository.GetProductByCode(cellValue);
                                                    if (getproduct != null)
                                                    {
                                                        PurchaseDiscountDetailValidateDto.ProductId = getproduct?.Id;
                                                        PurchaseDiscountDetailValidateDto.ProductName = getproduct?.Name;
                                                        PurchaseDiscountDetailValidateDto.UnitType = getproduct?.UnitType;
                                                        PurchaseDiscountDetailValidateDto.UnitCode = getproduct?.UnitCode;
                                                    }
                                                    else
                                                    {
                                                        PurchaseDiscountDetailValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                PurchaseDiscountDetailValidateDto.ProductCode = cellValue;
                                                break;

                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    PurchaseDiscountDetailValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistunti.FirstOrDefault(a => PurchaseDiscountDetailValidateDto.ProductCode != null && PurchaseDiscountDetailValidateDto.UnitType != null && cellValue != null &&
                                                        a.GroupUnitCode != null &&
                                                        a.GroupUnitCode.ToLower() == PurchaseDiscountDetailValidateDto.UnitType.ToLower() && cellValue.ToLower() == a.Code.ToLower());
                                                    if (unit == null)
                                                    {
                                                        PurchaseDiscountDetailValidateDto.Errors.Add("unitCode incorrect");
                                                    }
                                                    else
                                                    {
                                                        PurchaseDiscountDetailValidateDto.UnitId = unit.Id;
                                                        PurchaseDiscountDetailValidateDto.UnitCode = unit.Code;
                                                        PurchaseDiscountDetailValidateDto.UnitName = unit.Name;
                                                    }
                                                }
                                                break;
                                            case "Quantity":
                                                try
                                                {
                                                    double quantityRequest;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out quantityRequest))
                                                        {
                                                            PurchaseDiscountDetailValidateDto.Errors.Add("Quantity notincorrectformat");
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    PurchaseDiscountDetailValidateDto.Errors.Add("Quantity notincorrectformat");
                                                }
                                                PurchaseDiscountDetailValidateDto.Quantity = cellValue.Replace(",", ".");
                                                break;
                                            case "UnitPrice":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseDiscountDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    PurchaseDiscountDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                }
                                                PurchaseDiscountDetailValidateDto.UnitPrice = cellValue.Replace(",", ".");
                                                break;
                                            case "TaxCategoryId":
                                                if (!string.IsNullOrEmpty(cellValue))
                                                {
                                                    var taxcheck = taxlist.Where(x => x.Name == cellValue || x.Code == cellValue).FirstOrDefault();
                                                    if (taxcheck != null)
                                                    {
                                                        PurchaseDiscountDetailValidateDto.TaxCategoryId = taxcheck.Id.ToString();
                                                        PurchaseDiscountDetailValidateDto.Tax = taxcheck.Name.ToString();
                                                        PurchaseDiscountDetailValidateDto.TaxRate = taxcheck.Rate.ToString();
                                                    }
                                                }
                                                else
                                                {
                                                    PurchaseDiscountDetailValidateDto.TaxCategoryId = null;
                                                }
                                                break;

                                            case "ReasonDiscount":
                                                PurchaseDiscountDetailValidateDto.ReasonDiscount = cellValue;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(PurchaseDiscountDetailValidateDto.ProductCode))
                            {
                                result.Add(PurchaseDiscountDetailValidateDto);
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
