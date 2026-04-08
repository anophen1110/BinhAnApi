using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{


    public class PurchaseOrderDetailQueryByPriceListId : IQuery<PurchaseProductDto>
    {
        public PurchaseOrderDetailQueryByPriceListId()
        {
        }

        public PurchaseOrderDetailQueryByPriceListId(Guid Id)
        {
            PriceListlId = Id;
        }

        public Guid PriceListlId { get; set; }
    }

    public class PurchaseOrderDetailQueryByItemId : IQuery<IEnumerable<PurchaseOrderDetailCustomDto>>
    {
        public PurchaseOrderDetailQueryByItemId(Guid Id, int take, int status, Guid? vendorId, string? currencyCode)
        {
            ItemId = Id;
            Take = take;
            Status = status;
            VendorId = vendorId;
            CurrencyCode = currencyCode;
        }

        public Guid ItemId { get; set; }
        public int Take { get; set; }
        public int Status { get; set; }
        public string? CurrencyCode { get; set; }
        public Guid? VendorId { get; set; }
    }

    public class ProgressPurchaseQuery : FopQuery, IQuery<PagedResult<List<ProgressPurchasePagingDto>>>
    {
        public ProgressPurchaseQuery(string? keyword, Guid? purchaseTypeId, DateTime? startPurchaseDate, DateTime? endPurchaseDate, DateTime? startExpectedDate, DateTime? endExpectedDate, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            PurchaseTypeId = purchaseTypeId;
            StartExpectedDate = startExpectedDate;
            EndExpectedDate = endExpectedDate;
            StartPurchaseDate = startPurchaseDate;
            EndPurchaseDate = endPurchaseDate;
        }

        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public DateTime? StartExpectedDate { get; set; }
        public DateTime? EndExpectedDate { get; set; }
        public DateTime? StartPurchaseDate { get; set; }
        public DateTime? EndPurchaseDate { get; set; }
    }

    public class OrderDetailPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseProductDto>>>
    {
        public OrderDetailPagingQuery(Guid? orderId, string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            OrderId = orderId;
        }
        public string? Keyword { get; set; }
        public Guid? OrderId { get; set; }
    }
    public class ContractDetailPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseProductDto>>>
    {
        public ContractDetailPagingQuery(Guid? contractId, string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            ContractId = contractId;
        }
        public string? Keyword { get; set; }
        public Guid? ContractId { get; set; }
    }
    public class PurchaseProductPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseProductDto>>>
    {
        public PurchaseProductPagingQuery(Dictionary<string, object> parameters, string? filter, string? order, int pageNumber, int pageSize)
        {
            Parameters = parameters;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public Dictionary<string, object> Parameters { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }
    public class ValidateExcelPurchaseOrderDetailQuery : IQuery<List<PurchaseOrderDetailValidateDto>>
    {
        public ValidateExcelPurchaseOrderDetailQuery(IFormFile file, string sheetId, int headerRow, List<ExcelValidateField> listField)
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
    public class PurchaseOrderDetailQueryHandler :
        IQueryHandler<PurchaseOrderDetailQueryByItemId, IEnumerable<PurchaseOrderDetailCustomDto>>,
        IQueryHandler<ProgressPurchaseQuery, PagedResult<List<ProgressPurchasePagingDto>>>,
        IQueryHandler<ContractDetailPagingQuery, PagedResult<List<PurchaseProductDto>>>,
        IQueryHandler<OrderDetailPagingQuery, PagedResult<List<PurchaseProductDto>>>,
        IQueryHandler<PurchaseProductPagingQuery, PagedResult<List<PurchaseProductDto>>>,
        IQueryHandler<ValidateExcelPurchaseOrderDetailQuery, List<PurchaseOrderDetailValidateDto>>

    {
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IPurchaseDiscountProductRepository _purchaseDiscountProductRepository;
        private readonly IPurchaseRequestDetailRepository _purchaseRequestDetailRepository;
        private readonly IImportWarehouseProductRepository _importWarehouseProductRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitRepository _unitRepository;
        private readonly ITaxCategoryRepository _taxCategoryRepository;
        private readonly IWareHouseRepository _wareHouseRepository;
        private readonly IPurchaseContractRepository _purchaseContractRepository;
        private readonly IOrderMappingContractRepository _orderMappingContractRepository;
        public PurchaseOrderDetailQueryHandler(
            IPurchaseProductRepository purchaseProductRepository,
            IPurchaseDiscountProductRepository purchaseDiscountProductRepository,
            IPurchaseRequestDetailRepository purchaseRequestDetailRepository,
            IImportWarehouseProductRepository importWarehouseProductRepository,
            IProductRepository productRepository, IUnitRepository unitRepository,
            ITaxCategoryRepository taxCategoryRepository,
            IWareHouseRepository wareHouseRepository,
            IPurchaseContractRepository purchaseContractRepository,
            IOrderMappingContractRepository orderMappingContractRepository
            
            )
        {
            _purchaseProductRepository = purchaseProductRepository;
            _purchaseDiscountProductRepository = purchaseDiscountProductRepository;
            _purchaseRequestDetailRepository = purchaseRequestDetailRepository;
            _importWarehouseProductRepository = importWarehouseProductRepository;
            _productRepository = productRepository;
            _unitRepository = unitRepository;
            _taxCategoryRepository = taxCategoryRepository;
            _wareHouseRepository = wareHouseRepository;
            _purchaseContractRepository = purchaseContractRepository;
            _orderMappingContractRepository= orderMappingContractRepository;
        }

        public async Task<IEnumerable<PurchaseOrderDetailCustomDto>> Handle(PurchaseOrderDetailQueryByItemId request, CancellationToken cancellationToken)
        {
            var items = await _purchaseProductRepository.GetByItemId(request.ItemId, request.Take, request.Status, request.VendorId, request.CurrencyCode);
            var result = items.Select(x => new PurchaseOrderDetailCustomDto()
            {
                Id = x.Id,
                PurchaseOrderId = x.PurchaseOrderId,
                PurchaseOrderCode = x.PurchaseOrder?.Code,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                PurchaseDate = x.PurchaseOrder?.PurchaseDate,
                CurrencyCode = x.PurchaseOrder?.CurrencyCode,
                VendorId = x.PurchaseOrder?.VendorId,
                VendorCode = x.PurchaseOrder?.VendorCode,
                VendorName = x.PurchaseOrder?.VendorName,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
            });
            return result;
        }
        public async Task<PagedResult<List<ProgressPurchasePagingDto>>> Handle(ProgressPurchaseQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ProgressPurchasePagingDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseProduct>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _purchaseProductRepository.ProgressPurchaseFilter(request.Keyword, request.PurchaseTypeId, request.StartPurchaseDate, request.EndPurchaseDate, request.StartExpectedDate, request.EndExpectedDate, fopRequest);
            var listId = datas.Where(x => x.PurchaseRequestMappingOrders.Count > 0 && x.PurchaseRequestMappingOrders.First().PurchaseRequestDetailId != null).Select(x => (Guid)x.PurchaseRequestMappingOrders.First().PurchaseRequestDetailId).ToList();
            var listRqDetail = await _purchaseRequestDetailRepository.GetById(listId);
            var data = datas.Select(a => new ProgressPurchasePagingDto()
            {
                Id = a.Id,
                ExpectedDate = a.ExpectedDate,
                Quantity = a.Quantity,
                Origin = a.Origin,
                ProductCode = a.ProductCode,
                ProductId = a.ProductId,
                ProductImage = a.ProductImage,
                ProductName = a.ProductName,
                PurchaseOrderCurrency = a.PurchaseOrder?.CurrencyCode,
                ContractCode = a.PurchaseOrder?.ContractCode,
                PurchaseDate = a.PurchaseOrder?.PurchaseDate,
                PurchaseOrderCode = a.PurchaseOrder?.Code,
                PurchaseType = a.PurchaseOrder?.PurchaseType,
                PurchaseTypeId = a.PurchaseOrder?.PurchaseTypeId,
                QuantityImport = a.ImportWarehouseProducts?.SelectMany(x => x.ImportWarehouseReceiptProducts?.Where(t => t.ImportWarehouseReceipt.Status == 1)).Sum(t => t.QuantityImport),
                QuantityRequest = listRqDetail.Where(x => x.Id == a.PurchaseRequestMappingOrders.FirstOrDefault()?.PurchaseRequestDetailId).FirstOrDefault()?.QuantityApproved,
                UnitCode = a.UnitCode,
                UnitName = a.UnitName,
                UnitRate = a.UnitRate,
                Status = a.PurchaseOrder?.Status,
                UnitPrice = a.UnitPrice,
                TotalAmount = a.TotalAmount
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<PagedResult<List<PurchaseProductDto>>> Handle(PurchaseProductPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseProductDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseProduct>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _purchaseProductRepository.Filter(request.Parameters, fopRequest);
            var discountProducts = await _purchaseDiscountProductRepository.GetByListParentId(datas.Select(x => x.Id).ToList());
            var items = datas.Select(x =>
            {
                //Số tiền đã giảm giá của chi tiết đơn mua (cả duyệt chưa duyệt)
                var discountedAmount = discountProducts.Where(a => a.PurchaseProductId == x.Id).Sum(x => x.TotalAmount);
                return new PurchaseProductDto()
                {
                    Id = x.Id,
                    PurchaseOrderId = x.PurchaseOrderId,
                    PurchaseOrderCode = x.PurchaseOrder?.Code,
                    PurchaseDate = x.PurchaseOrder?.PurchaseDate,
                    Status = x.PurchaseOrder?.Status,
                    EmployeeId = x.PurchaseOrder?.PurchaseEmployeeId,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    ProductImage = x.ProductImage,
                    Origin = x.Origin,
                    CurrencyCode = x.PurchaseOrder?.CurrencyCode,
                    CurrencyName = x.PurchaseOrder?.CurrencyName,
                    ExchangeRate = x.PurchaseOrder?.ExchangeRate,
                    Calculation = x.PurchaseOrder?.Calculation,
                    UnitType = x.UnitType,
                    GroupUnitId = x.GroupUnitId,
                    UnitId = x.UnitId,
                    UnitCode = x.UnitCode,
                    UnitName = x.UnitName,
                    UnitRate = x.UnitRate,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    DiscountType = x.DiscountType,
                    DiscountPercent = x.DiscountPercent,
                    DiscountAmount = x.DiscountAmount,
                    TaxCategoryId = x.TaxCategoryId,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    ExpectedDate = x.ExpectedDate,
                    Note = x.Note,
                    WarehouseId = x.WarehouseId,
                    WarehouseCode = x.WarehouseCode,
                    WarehouseName = x.WarehouseName,
                    DisplayOrder = x.DisplayOrder,
                    PriceListDetailId = x.PriceListDetailId,
                    PriceListName = x.PriceListName,
                    PurchaseRequestCode = x.PurchaseRequestCode,
                    PurchaseRequestId = x.PurchaseRequestId,
                    QuantityReturned = x.QuantityReturned,
                    ActualQuantityReturned = x.ActualQuantityReturned,
                    QuantityImported = x.QuantityImported,
                    //Số tiền đã giảm giá của chi tiết đơn mua
                    DiscountedAmount = discountedAmount,
                    //Số lượng đã yêu cầu giảm giá
                    //QuantityDiscounted = quantityDiscounted,
                    //Tổng tiền đã trả lại
                    //TotalReturnedAmount = (decimal)(x.QuantityImported ?? 0) * (x.UnitPrice ?? 0),
                    //TotalDiscountdAmount = (decimal)(quantityDiscounted ?? 0)
                    Amount = x.Amount,
                    TotalDiscountAmount = x.TotalDiscountAmount,
                    AmountNoTax = x.AmountNoTax,
                    AmountTax = x.AmountTax,
                    TotalAmount = x.TotalAmount
                };
            }).ToList();
            response.Items = items;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<PurchaseProductDto>>> Handle(OrderDetailPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseProductDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseProductPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _purchaseProductRepository.Filter(request.Keyword, fopRequest);
            var importWarehouse = await _importWarehouseProductRepository.GetByListPurchaseProductId(datas.Select(x => x.Id).ToList());
            List<PurchaseProductDto> items = new List<PurchaseProductDto>();

            items = datas?.Select((x, i) =>
            {
                return new PurchaseProductDto()
                {
                    STT = i + 1,
                    PurchaseProductId = x.Id,
                    Id = x.Id,
                    PurchaseOrderId = x.PurchaseOrderId,
                    ContractId = x.ContractId,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    ProductImage = x.ProductImage,
                    Origin = x.Origin,
                    UnitType = x.UnitType,
                    UnitId = x.UnitId,
                    GroupUnitId = x.GroupUnitId,
                    UnitCode = x.UnitCode,
                    UnitName = x.UnitName,
                    UnitRate = x.UnitRate,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    DiscountType = x.DiscountType,
                    DiscountPercent = x.DiscountPercent,
                    DiscountAmount = x.DiscountAmount,
                    DiscountAmountDistribution = x.DiscountAmountDistribution,
                    TaxCategoryId = x.TaxCategoryId,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    ExpectedDate = x.ExpectedDate,
                    Note = x.Note,
                    WarehouseId = x.WarehouseId,
                    WarehouseCode = x.WarehouseCode,
                    WarehouseName = x.WarehouseName,
                    DisplayOrder = x.DisplayOrder,
                    CreatedByName = x.CreatedByName,
                    UpdatedByName = x.UpdatedByName,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    PriceListDetailId = x.PriceListDetailId,
                    PriceListName = x.PriceListName,
                    PurchaseRequestCode = x.PurchaseRequestCode,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    PurchaseRequestId = x.PurchaseRequestId,
                    QuantityImported = x.QuantityImported,
                    QuantityReturned = x.QuantityReturned ?? 0,
                    ActualQuantityReturned = x.ActualQuantityReturned ?? 0,
                    ActualQuantityImported = importWarehouse?.Where(y => y.PurchaseProductId == x.Id).SelectMany(y => y.ImportWarehouseReceiptProducts).Where(z => z.ImportWarehouseReceipt.Status == 1).Sum(z => z.QuantityImport) ?? 0,
                    ImportWarehouseProduct= importWarehouse?.Where(y => y.PurchaseProductId == x.Id).Select(y => new ImportWarehouseProductDto()
                    {
                        Id=y.Id,
                        ExpectedDate = y.ExpectedDate,
                        QuantityImported = (decimal)(y.ImportWarehouseReceiptProducts?.Where(z => z.ImportWarehouseReceipt.Status == 1)?.Sum(z => z.QuantityImport) ?? 0)
                    }).ToList(),
                    Amount = x.Amount,
                    TotalDiscountAmount = x.TotalDiscountAmount,
                    AmountNoTax = x.AmountNoTax,
                    AmountTax = x.AmountTax,
                    TotalAmount = x.TotalAmount
                };
            }).OrderBy(x => x.DisplayOrder).ToList();

            response.Items = items;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<PurchaseProductDto>>> Handle(ContractDetailPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseProductDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseProductPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _purchaseProductRepository.Filter(request.Keyword, fopRequest);
            List<PurchaseProductDto> items = new List<PurchaseProductDto>();
            if (request.ContractId != null && request.ContractId != Guid.Empty)
            {
                var contract = await _purchaseContractRepository.GetById((Guid)request.ContractId);
                var mappings = await _orderMappingContractRepository.GetListById((Guid)request.ContractId, null);

                List<ListDetailOrderMappingContractDto> listDetailMapping = new List<ListDetailOrderMappingContractDto>();
                //Danh sách đơn mua đc tạo từ hợp đồng
                var mapping_1 = mappings?.Where(x => x.Type == 1).ToList();
                var detail_1 = mapping_1?.SelectMany(x => JsonConvert.DeserializeObject<List<ListDetailOrderMappingContractDto>>(string.IsNullOrEmpty(x.Detail) ? "" : x.Detail)).ToList();
                //Danh sách hợp đồng đc tạo từ đơn mua
                var mapping_2 = mappings?.Where(x => x.Type == 2).ToList();
                var detail_2 = mapping_2?.SelectMany(x => JsonConvert.DeserializeObject<List<ListDetailOrderMappingContractDto>>(string.IsNullOrEmpty(x.Detail) ? "" : x.Detail)).ToList();

                if (detail_1?.Count > 0)
                {
                    listDetailMapping.AddRange(detail_1);
                }
                if (detail_2?.Count > 0)
                {
                    listDetailMapping.AddRange(detail_2);
                }

                items = datas.OrderBy(x => x.DisplayOrder).Select((x, i) => new PurchaseProductDto()
                {
                    Id = x.Id,
                    ContractId = x.ContractId,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    UnitId = x.UnitId,
                    UnitCode = x.UnitCode,
                    UnitName = x.UnitName,
                    UnitRate = x.UnitRate,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    DiscountPercent = x.DiscountPercent,
                    DiscountAmount = x.DiscountAmount,
                    DiscountAmountDistribution = x.DiscountAmountDistribution,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    Note = x.Note,
                    DisplayOrder = x.DisplayOrder,
                    QuantityPurchase = listDetailMapping?.Where(y => y.OId == x.OrderDetailId)?.Sum(y=>y.Qty) ?? 0,
                    Amount = x.Amount,
                    TotalDiscountAmount = x.TotalDiscountAmount,
                    AmountNoTax = x.AmountNoTax,
                    AmountTax = x.AmountTax,
                    TotalAmount = x.TotalAmount,
                    OrderDetailId = x.OrderDetailId,
                    STT = i + 1
                }).ToList();
            }
            else
            {
                items = datas.OrderBy(x => x.DisplayOrder).Select(x => new PurchaseProductDto()
                {
                    Id = x.Id,
                    ContractId = x.ContractId,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    UnitId = x.UnitId,
                    UnitCode = x.UnitCode,
                    UnitName = x.UnitName,
                    UnitRate = x.UnitRate,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    DiscountPercent = x.DiscountPercent,
                    DiscountAmount = x.DiscountAmount,
                    DiscountAmountDistribution = x.DiscountAmountDistribution,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    Note = x.Note,
                    DisplayOrder = x.DisplayOrder,
                    QuantityPurchase = 0,
                    Amount = x.Amount,
                    TotalDiscountAmount = x.TotalDiscountAmount,
                    AmountNoTax = x.AmountNoTax,
                    AmountTax = x.AmountTax,
                    TotalAmount = x.TotalAmount,
                    OrderDetailId = x.OrderDetailId,
                }).ToList();
            }

            response.Items = items;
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
        public async Task<List<PurchaseOrderDetailValidateDto>> Handle(ValidateExcelPurchaseOrderDetailQuery request, CancellationToken cancellationToken)
        {
            List<PurchaseOrderDetailValidateDto> result = new List<PurchaseOrderDetailValidateDto>();
            try
            {
                var getlistunti = await _unitRepository.GetUnitPaging(1, 500, null, null);
                var wareHouselist = await _wareHouseRepository.GetListBox();
                var taxlist = await _taxCategoryRepository.GetListBox();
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
                            PurchaseOrderDetailValidateDto PurchaseOrderDetailValidateDto = new PurchaseOrderDetailValidateDto()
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
                                                    PurchaseOrderDetailValidateDto.Errors.Add("productCode isRequired");
                                                }
                                                else
                                                {
                                                    var getproduct = getlistproduct.Where(x => x.Code.ToLower().Trim().Equals(cellValue.ToLower().Trim())).FirstOrDefault();
                                                    if (getproduct != null)
                                                    {
                                                        PurchaseOrderDetailValidateDto.ProductId = getproduct?.Id;
                                                        PurchaseOrderDetailValidateDto.ProductName = getproduct?.Name;
                                                        PurchaseOrderDetailValidateDto.UnitType = getproduct?.UnitType;
                                                    }
                                                    else
                                                    {
                                                        PurchaseOrderDetailValidateDto.Errors.Add("productCode IsNotExist");
                                                    }
                                                }
                                                PurchaseOrderDetailValidateDto.ProductCode = cellValue;
                                                break;
                                            case "ProductName":
                                                if (PurchaseOrderDetailValidateDto.ProductName != null && !PurchaseOrderDetailValidateDto.ProductName.ToLower().Trim().Contains(cellValue.ToLower().Trim()))
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("productName donotmatch");
                                                    PurchaseOrderDetailValidateDto.ProductName = cellValue;
                                                }
                                                break;
                                            case "WarehouseName":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                }
                                                else
                                                {
                                                    var wareHousecheck = wareHouselist.FirstOrDefault(x => x.Name.ToLower().Trim().Equals(cellValue.ToLower().Trim()));
                                                    if (wareHousecheck != null)
                                                    {
                                                        PurchaseOrderDetailValidateDto.WarehouseId = wareHousecheck.Id;
                                                        PurchaseOrderDetailValidateDto.WarehouseName = wareHousecheck.Name;
                                                        PurchaseOrderDetailValidateDto.WarehouseCode = wareHousecheck.Code;
                                                    }
                                                    else
                                                    {
                                                        PurchaseOrderDetailValidateDto.Errors.Add("warehouse IsNotExist");
                                                        PurchaseOrderDetailValidateDto.WarehouseName = cellValue;
                                                    }
                                                }
                                                break;
                                            case "UnitCode":
                                                if (String.IsNullOrEmpty(cellValue))
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("unitCode isRequired");
                                                }
                                                else
                                                {
                                                    var unit = getlistunti.FirstOrDefault(a => PurchaseOrderDetailValidateDto.ProductCode != null && PurchaseOrderDetailValidateDto.UnitType != null && cellValue != null &&
                                                        a.GroupUnitCode != null &&
                                                        a.GroupUnitCode.ToLower() == PurchaseOrderDetailValidateDto.UnitType.ToLower() && cellValue.ToLower() == a.Code.ToLower());
                                                    if (unit == null)
                                                    {
                                                        PurchaseOrderDetailValidateDto.Errors.Add("unitCode incorrect");
                                                        PurchaseOrderDetailValidateDto.UnitCode = cellValue;
                                                    }
                                                    else
                                                    {
                                                        PurchaseOrderDetailValidateDto.UnitId = unit.Id;
                                                        PurchaseOrderDetailValidateDto.UnitCode = unit.Code;
                                                        PurchaseOrderDetailValidateDto.UnitName = unit.Name;
                                                    }
                                                }
                                                break;
                                            case "UnitName":
                                                if (PurchaseOrderDetailValidateDto.UnitName != null && !PurchaseOrderDetailValidateDto.UnitName.ToLower().Trim().Contains(cellValue.ToLower().Trim()))
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("UnitName donotmatch");
                                                    PurchaseOrderDetailValidateDto.UnitName = cellValue;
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
                                                            PurchaseOrderDetailValidateDto.Errors.Add("Quantity notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (quantityRequest <= 0)
                                                            {
                                                                PurchaseOrderDetailValidateDto.Errors.Add("Quantity mustbegreaterthan0");

                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        PurchaseOrderDetailValidateDto.Errors.Add("Quantity isRequired");
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseOrderDetailValidateDto.Quantity = cellValue.Replace(",", ".");
                                                break;
                                            case "UnitPrice":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseOrderDetailValidateDto.Errors.Add("UnitPrice notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (amount <= 0)
                                                            {
                                                                PurchaseOrderDetailValidateDto.Errors.Add("UnitPrice mustbegreaterthan0");

                                                            }
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                PurchaseOrderDetailValidateDto.UnitPrice = cellValue.Replace(",", ".");
                                                break;
                                            case "DiscountPercent":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseOrderDetailValidateDto.Errors.Add("percentDiscount notincorrectformat");
                                                        }
                                                        else
                                                        {
                                                            if (amount < 0)
                                                            {
                                                                PurchaseOrderDetailValidateDto.Errors.Add("percentDiscount mustbegreaterorequalthan0");

                                                            }
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("percentDiscount notincorrectformat");
                                                }
                                                PurchaseOrderDetailValidateDto.DiscountPercent = cellValue;
                                                break;
                                            case "DiscountAmount":
                                                try
                                                {
                                                    double amount;
                                                    if (!String.IsNullOrEmpty(cellValue))
                                                    {
                                                        if (!double.TryParse(cellValue, out amount))
                                                        {
                                                            PurchaseOrderDetailValidateDto.Errors.Add("amountDiscount notincorrectformat");
                                                        }
                                                    }
                                                }
                                                catch
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("amountDiscount notincorrectformat");
                                                }
                                                PurchaseOrderDetailValidateDto.DiscountAmount = cellValue.Replace(",", ".");
                                                break;
                                            case "Tax":
                                                try
                                                {
                                                    if (!string.IsNullOrEmpty(cellValue))
                                                    {
                                                        var taxcheck = taxlist.Where(x => x.Name.ToLower().Trim().Contains(cellValue.ToLower().Trim()) || x.Code == cellValue.ToLower().Trim()).FirstOrDefault();
                                                        if (taxcheck != null)
                                                        {
                                                            PurchaseOrderDetailValidateDto.TaxCategoryId = taxcheck.Id.ToString();
                                                            PurchaseOrderDetailValidateDto.Tax = taxcheck.Name.ToString();
                                                            PurchaseOrderDetailValidateDto.TaxRate = taxcheck.Rate.ToString();
                                                        }
                                                        else
                                                        {
                                                            PurchaseOrderDetailValidateDto.Errors.Add("tax incorrect");
                                                            PurchaseOrderDetailValidateDto.Tax = cellValue;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        var tax = taxlist.Where(x => x.Rate == 0).FirstOrDefault();
                                                        PurchaseOrderDetailValidateDto.TaxCategoryId = tax.Id.ToString();
                                                        PurchaseOrderDetailValidateDto.Tax = tax.Name.ToString();
                                                        PurchaseOrderDetailValidateDto.TaxRate = tax.Rate.ToString();
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    PurchaseOrderDetailValidateDto.Errors.Add("" + ex + "");
                                                }
                                                break;

                                            case "ExpectedDate":
                                                if (!string.IsNullOrEmpty(cellValue))
                                                {
                                                    double excelDateValue;
                                                    if (double.TryParse(cellValue, out excelDateValue))
                                                    {
                                                        PurchaseOrderDetailValidateDto.ExpectedDate = DateTime.FromOADate(excelDateValue).ToString("yyyy/MM/dd");
                                                    }
                                                    else
                                                    {
                                                        PurchaseOrderDetailValidateDto.ExpectedDate = null;
                                                    }
                                                }
                                                else
                                                {
                                                    PurchaseOrderDetailValidateDto.ExpectedDate = null;
                                                }
                                                break;
                                            case "Note":
                                                PurchaseOrderDetailValidateDto.Note = cellValue.Replace("\r\n", ". ").Replace("\n", ". "); ;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                            }
                            if (!String.IsNullOrEmpty(PurchaseOrderDetailValidateDto.ProductCode))
                            {
                                result.Add(PurchaseOrderDetailValidateDto);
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
