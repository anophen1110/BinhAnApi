using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{

    public class ReturnOrderQueryAll : IQuery<IEnumerable<ReturnOrderDto>>
    {
        public ReturnOrderQueryAll()
        {
        }
    }

    public class ReturnOrderQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ReturnOrderQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class ReturnOrderQueryCheckCode : IQuery<bool>
    {

        public ReturnOrderQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class ReturnOrderQueryById : IQuery<ReturnOrderDto>
    {
        public ReturnOrderQueryById()
        {
        }

        public ReturnOrderQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }

    public class ReturnOrderPagingQuery : FopQuery, IQuery<PagedResult<List<ReturnOrderDto>>>
    {
        public ReturnOrderPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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
    public class ValidateExcelReturnOrderDetailQuery : IQuery<List<ReturnOrderDetailValidateDto>>
    {
        public ValidateExcelReturnOrderDetailQuery(IFormFile file, string sheetId, int headerRow, List<ExcelValidateField> listField)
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
    public class ReturnOrderQueryHandler : IQueryHandler<ReturnOrderQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<ReturnOrderQueryAll, IEnumerable<ReturnOrderDto>>,
                                             IQueryHandler<ReturnOrderQueryCheckCode, bool>,
                                             IQueryHandler<ReturnOrderQueryById, ReturnOrderDto>,
                                             IQueryHandler<ReturnOrderPagingQuery, PagedResult<List<ReturnOrderDto>>>,
                                             IQueryHandler<ValidateExcelReturnOrderDetailQuery, List<ReturnOrderDetailValidateDto>>
    {

        private readonly IReturnOrderRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IObjectAddressRepository _objectAddressRepository;
        private readonly IReturnOrderProductRepository _returnOrderProductRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IProductRepository _IProductRepository;
        private readonly IUnitRepository _IUnitRepository;
        private readonly ITaxCategoryRepository _ITaxCategoryRepository;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IContextUser _context;
        public ReturnOrderQueryHandler(
            IReturnOrderRepository returnOrderRepository,
            IObjectRepository objectRepository,
            IObjectAddressRepository objectAddressRepository,
            IReturnOrderProductRepository returnOrderProductRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IProductRepository productRepository, IUnitRepository iUnitRepository,
            ITaxCategoryRepository iTaxCategoryRepository,
            IContextUser context,
            IPaymentInfomationRepository paymentInfomationRepository)
        {
            _repository = returnOrderRepository;
            _objectRepository = objectRepository;
            _objectAddressRepository = objectAddressRepository;
            _returnOrderProductRepository = returnOrderProductRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _IProductRepository = productRepository;
            _IUnitRepository = iUnitRepository;
            _ITaxCategoryRepository = iTaxCategoryRepository;
            _context = context;
            _paymentInfomationRepository= paymentInfomationRepository;
        }
        public async Task<bool> Handle(ReturnOrderQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<ReturnOrderDto> Handle(ReturnOrderQueryById request, CancellationToken cancellationToken)
        {
            var returnOrder = await _repository.GetById(request.Id);
            var employee = await _objectRepository.GetById(returnOrder.EmployeeId ?? Guid.Empty);
            var vendor = await _objectRepository.GetById(returnOrder.VendorId ?? Guid.Empty);
            var vendorAddress = await _objectAddressRepository.GetById(returnOrder.VendorAddressId ?? Guid.Empty);
            var details = await _returnOrderProductRepository.GetByParentId(returnOrder.Id);

            var purchaseProducts = await _purchaseProductRepository.GetByListId(details.Select(x => x.PurchaseProductId ?? Guid.Empty).ToList());
            var itemExchangeRateCalc = returnOrder.ExchangeRate == null ? 1 : (returnOrder.Calculation == "/" ? 1 / returnOrder.ExchangeRate : returnOrder.ExchangeRate);

            //danh sách thanh toán
            IEnumerable<PaymentInfomation> paymentInfomations = await _paymentInfomationRepository.GetByRecordId(returnOrder.Id);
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

            var _details = details.OrderBy(x => x.DisplayOrder).Select((x, i) =>
           {
               var purchaseProduct = purchaseProducts.Where(a => a.Id == x.PurchaseProductId).FirstOrDefault();
               return new ReturnOrderProductDto()
               {
                   STT = i + 1,
                   Id = x.Id,
                   ReturnOrderId = x.ReturnOrderId,
                   PurchaseProductId = x.PurchaseProductId,
                   PurchaseOrderId = x.PurchaseOrderId,
                   PurchaseOrderCode = x.PurchaseOrderCode,
                   ProductName = x.ProductName,
                   ProductCode = x.ProductCode,
                   ProductId = x.ProductId,
                   ProductImage = x.ProductImage,
                   Quantity = purchaseProduct?.Quantity ?? 0,
                   QuantityReturned = purchaseProduct?.QuantityReturned ?? 0,
                   QuantityReturn = x.QuantityReturn,
                   ReasonReturnId = x.ReasonReturnId,
                   ReasonReturnName = x.ReasonReturnName,
                   CurrencyCode = returnOrder.CurrencyCode,
                   TaxCategoryId = x.TaxCategoryId,
                   TaxRate = x.TaxRate,
                   Tax = x.Tax,
                   UnitPrice = x.UnitPrice,
                   UnitPriceExchange = x.UnitPrice * itemExchangeRateCalc,
                   UnitPricePo = (purchaseProduct?.UnitPrice ?? 0) - ((purchaseProduct?.DiscountAmount ?? 0) / (decimal)(purchaseProduct?.Quantity ?? 1)),
                   UnitId = x.UnitId,
                   UnitName = x.UnitName,
                   UnitCode = x.UnitCode,
                   UnitIdPo = purchaseProduct?.UnitId ?? null,
                   UnitCodePo = purchaseProduct?.UnitCode ?? "",
                   GroupUnitId = x.GroupUnitId,
                   UnitType = x.UnitType,
                   DisplayOrder = x.DisplayOrder,
                   AmountNoTax = x.AmountNoTax,
                   AmountTax = x.AmountTax,
                   TotalAmount = x.TotalAmount,
                   AmountNoTaxExchange = x.AmountNoTax * itemExchangeRateCalc,
                   AmountTaxExchange = x.AmountTax * itemExchangeRateCalc,
                   TotalAmountTaxExchange = x.TotalAmount * itemExchangeRateCalc,
                   TotalAmountExchange = x.TotalAmount * itemExchangeRateCalc,
               };
           }).ToList();
            var result = new ReturnOrderDto()
            {
                Id = returnOrder.Id,
                Code = returnOrder.Code,
                VendorId = returnOrder.VendorId,
                VendorName = returnOrder.VendorName,
                VendorCode = returnOrder.VendorCode,
                VendorImage = vendor?.Image,
                VendorAddressId = returnOrder.VendorAddressId,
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
                EmployeeId = returnOrder.EmployeeId,
                EmployeeCode = returnOrder.EmployeeCode,
                EmployeeName = returnOrder.EmployeeName,
                Employee = string.Format("{0} - {1}", returnOrder.EmployeeCode, returnOrder.EmployeeName),
                EmployeePhone = employee?.Phone,
                EmployeeImage = employee?.Image,
                OrderCode = returnOrder.OrderCode,
                CurrencyCode = returnOrder.CurrencyCode,
                CurrencyName = returnOrder.CurrencyName,
                ExchangeRate = returnOrder.ExchangeRate,
                Calculation = returnOrder.Calculation,
                Note = returnOrder.Note,
                Status = returnOrder.Status,
                WarehouseId = returnOrder.WarehouseId,
                WarehouseCode = returnOrder.WarehouseCode,
                WarehouseName = returnOrder.WarehouseName,
                ReturnDate = returnOrder.ReturnDate,
                ApproveBy = returnOrder.ApproveBy,
                ApproveDate = returnOrder.ApproveDate,
                ApproveByName = returnOrder.ApproveByName,
                ApproveComment = returnOrder.ApproveComment,
                CreatedByName = returnOrder.CreatedByName,
                UpdatedByName = returnOrder.UpdatedByName,
                CreatedBy = returnOrder.CreatedBy,
                CreatedDate = returnOrder.CreatedDate,
                UpdatedBy = returnOrder.UpdatedBy,
                UpdatedDate = returnOrder.UpdatedDate,
                AmountTax = _details.Sum(x => x.AmountTax),
                AmountNoTax = _details.Sum(x => x.AmountNoTax),
                TotalAmount = _details.Sum(x => x.TotalAmount),
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(returnOrder.File) ? "" : returnOrder.File),
                Details = _details,
                PaymentInfomation = _PaymentInfomations
            };
            return result;
        }

        public async Task<IEnumerable<ReturnOrderDto>> Handle(ReturnOrderQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAll();
            var result = items.Select(returnOrder => new ReturnOrderDto()
            {
                Id = returnOrder.Id,
                Code = returnOrder.Code,
                VendorId = returnOrder.VendorId,
                VendorName = returnOrder.VendorName,
                VendorCode = returnOrder.VendorCode,
                CurrencyCode = returnOrder.CurrencyCode,
                CurrencyName = returnOrder.CurrencyName,
                Note = returnOrder.Note,
                Status = returnOrder.Status,
                WarehouseCode = returnOrder.WarehouseCode,
                WarehouseName = returnOrder.WarehouseName,
                WarehouseId = returnOrder.WarehouseId,
                ReturnDate = returnOrder.ReturnDate,
                ApproveBy = returnOrder.ApproveBy,
                ApproveDate = returnOrder.ApproveDate,
                ApproveByName = returnOrder.ApproveByName,
                ApproveComment = returnOrder.ApproveComment,
                CreatedByName = returnOrder.CreatedByName,
                UpdatedByName = returnOrder.UpdatedByName,
                CreatedBy = returnOrder.CreatedBy,
                CreatedDate = returnOrder.CreatedDate,
                UpdatedBy = returnOrder.UpdatedBy,
                UpdatedDate = returnOrder.UpdatedDate,
            });
            return result;
        }
        public async Task<PagedResult<List<ReturnOrderDto>>> Handle(ReturnOrderPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ReturnOrderDto>>();
            var fopRequest = FopExpressionBuilder<ReturnOrder>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            Guid? accountId = null;
            if (_context.QueryMyData())
            {
                accountId = _objectRepository.GetByAccountId(_context.GetUserId()).Result.Id;
            }
            var (datas, count) = await _repository.Filter(request.Keyword, accountId, fopRequest);
            var details = await _returnOrderProductRepository.GetByListParentId(datas.Select(x => x.Id).ToList());
            var data = datas.Select(returnOrder =>
            {
                var detail = details.Where(x => x.ReturnOrderId == returnOrder.Id);
                var amountNoTax = detail.Sum(x => x.AmountNoTax);
                var amountTax = detail.Sum(x => x.AmountTax);
                var totalAmount = detail.Sum(x => x.TotalAmount);
                return new ReturnOrderDto()
                {
                    Id = returnOrder.Id,
                    Code = returnOrder.Code,
                    VendorId = returnOrder.VendorId,
                    VendorName = returnOrder.VendorName,
                    VendorCode = returnOrder.VendorCode,
                    EmployeeName = returnOrder.EmployeeName,
                    Employee = string.Format("{0} - {1}", returnOrder.EmployeeCode, returnOrder.EmployeeName),
                    OrderCode = returnOrder.OrderCode,
                    CurrencyCode = returnOrder.CurrencyCode,
                    CurrencyName = returnOrder.CurrencyName,
                    ExchangeRate = returnOrder.ExchangeRate,
                    Calculation = returnOrder.Calculation,
                    Note = returnOrder.Note,
                    Status = returnOrder.Status,
                    WarehouseCode = returnOrder.WarehouseCode,
                    WarehouseName = returnOrder.WarehouseName,
                    WarehouseId = returnOrder.WarehouseId,
                    ReturnDate = returnOrder.ReturnDate,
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
        public async Task<IEnumerable<ComboBoxDto>> Handle(ReturnOrderQueryComboBox request, CancellationToken cancellationToken)
        {

            var ReturnOrders = await _repository.GetListCbx(request.Status);
            var result = ReturnOrders.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code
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
        public async Task<List<ReturnOrderDetailValidateDto>> Handle(ValidateExcelReturnOrderDetailQuery request, CancellationToken cancellationToken)
        {
            List<ReturnOrderDetailValidateDto> result = new List<ReturnOrderDetailValidateDto>();
            try
            {
                var getlistunti = await _IUnitRepository.GetUnitPaging(1, 500, null, null);
                var taxlist = await _ITaxCategoryRepository.GetListBox();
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
                            ReturnOrderDetailValidateDto ReturnOrderDetailValidateDto = new ReturnOrderDetailValidateDto()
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
                                                    ReturnOrderDetailValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = await _IProductRepository.GetProductByCode(cellValue);
                                                    if (getproduct != null)
                                                    {
                                                        ReturnOrderDetailValidateDto.ProductId = getproduct?.Id;
                                                        ReturnOrderDetailValidateDto.ProductName = getproduct?.Name;
                                                        ReturnOrderDetailValidateDto.UnitType = getproduct?.UnitType;
                                                        ReturnOrderDetailValidateDto.UnitCode = getproduct?.UnitCode;
                                                    }
                                                    else
                                                    {
                                                        ReturnOrderDetailValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                ReturnOrderDetailValidateDto.ProductCode = cellValue;
                                                break;

                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    ReturnOrderDetailValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistunti.FirstOrDefault(a => ReturnOrderDetailValidateDto.ProductCode != null && ReturnOrderDetailValidateDto.UnitType != null && cellValue != null &&
                                                        a.GroupUnitCode != null &&
                                                        a.GroupUnitCode.ToLower() == ReturnOrderDetailValidateDto.UnitType.ToLower() && cellValue.ToLower() == a.Code.ToLower());
                                                    if (unit == null)
                                                    {
                                                        ReturnOrderDetailValidateDto.Errors.Add("unitCode incorrect");
                                                    }
                                                    else
                                                    {
                                                        ReturnOrderDetailValidateDto.UnitId = unit.Id;
                                                        ReturnOrderDetailValidateDto.UnitCode = unit.Code;
                                                        ReturnOrderDetailValidateDto.UnitName = unit.Name;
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
                                                            ReturnOrderDetailValidateDto.Errors.Add("quantityReturn notincorrectformat");
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    ReturnOrderDetailValidateDto.Errors.Add("quantityReturn notincorrectformat");
                                                }
                                                ReturnOrderDetailValidateDto.QuantityReturn = cellValue.Replace(",", ".");
                                                break;
                                            case "UnitPrice":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            ReturnOrderDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    ReturnOrderDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                }
                                                ReturnOrderDetailValidateDto.UnitPrice = cellValue.Replace(",", ".");
                                                break;
                                            case "TaxCategoryId":
                                                if (!string.IsNullOrEmpty(cellValue))
                                                {
                                                    var taxcheck = taxlist.Where(x => x.Name == cellValue || x.Code == cellValue).FirstOrDefault();
                                                    if (taxcheck != null)
                                                    {
                                                        ReturnOrderDetailValidateDto.TaxCategoryId = taxcheck.Id.ToString();
                                                        ReturnOrderDetailValidateDto.Tax = taxcheck.Name.ToString();
                                                        ReturnOrderDetailValidateDto.TaxRate = taxcheck.Rate.ToString();
                                                    }
                                                }
                                                else
                                                {
                                                    ReturnOrderDetailValidateDto.TaxCategoryId = null;
                                                }
                                                break;

                                            case "ReasonReturnName":
                                                ReturnOrderDetailValidateDto.ReasonReturnName = cellValue;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(ReturnOrderDetailValidateDto.ProductCode))
                            {
                                result.Add(ReturnOrderDetailValidateDto);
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
