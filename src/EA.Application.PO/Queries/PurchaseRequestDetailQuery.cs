using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{
    public class GetPurchaseOrderById : IQuery<IEnumerable<PurchaseOrderDto>>
    {
        public GetPurchaseOrderById()
        {
        }

        public GetPurchaseOrderById(Guid Id)
        {
            PurchaseRequestDetailId = Id;
        }

        public Guid PurchaseRequestDetailId { get; set; }
    }

    public class PurchaseRequestDetailPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseRequestDetailPagingDto>>>
    {
        public PurchaseRequestDetailPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class PurchaseRequestDetailFilterQuery : FopQuery, IQuery<PagedResult<List<PurchaseRequestDetailDto>>>
    {
        public PurchaseRequestDetailFilterQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }


    public class PurchaseRequestDetailQueryHandler : IQueryHandler<GetPurchaseOrderById, IEnumerable<PurchaseOrderDto>>,
                                                     IQueryHandler<PurchaseRequestDetailPagingQuery, PagedResult<List<PurchaseRequestDetailPagingDto>>>,
                                                     IQueryHandler<PurchaseRequestDetailFilterQuery, PagedResult<List<PurchaseRequestDetailDto>>>
    {
        private readonly IPurchaseRequestDetailRepository _repository;
        public PurchaseRequestDetailQueryHandler(IPurchaseRequestDetailRepository purchaseRequestDetailRespository)
        {
            _repository = purchaseRequestDetailRespository;
        }

        public async Task<PagedResult<List<PurchaseRequestDetailPagingDto>>> Handle(PurchaseRequestDetailPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseRequestDetailPagingDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseRequestDetailPaging>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var data = datas.Select(item => new PurchaseRequestDetailPagingDto()
            {
                Id = item.Id,
                PurchaseRequestDetailId = item.PurchaseRequestDetailId,
                PurchaseRequestId = item.PurchaseRequestId,
                ProductId = item.ProductId,
                ProductCode = item.ProductCode,
                ProductName = item.ProductName,
                Product = item.Product,
                ProductCodeNcc= item.ProductCodeNcc,
                ProductNameNcc= item.ProductNameNcc,
                Origin = item.Origin,
                SubUnitCode = item.SubUnitCode,
                SubUnitName= item.SubUnitName,
                SubQuantity = item.SubQuantity,
                ExchangeRate= item.ExchangeRate,
                Calculation = item.Calculation,
                UnitType = item.UnitType,
                UnitCode = item.UnitCode,
                UnitName = item.UnitName,
                UnitRate = item.UnitRate,
                Quantity = item.Quantity,
                QuantityApproved = item.QuantityApproved,
                UnitPrice = item.UnitPrice,
                ServiceFee = item.ServiceFee,
                Amount = item.Amount,
                CurrencyCode = item.CurrencyCode,
                DeliveryDate = item.DeliveryDate,
                PriorityLevel = item.PriorityLevel,
                Socode = item.Socode,
                SaleOrderNumber = item.SaleOrderNumber,
                SoId= item.SoId,
                Note = item.Note,
                Description = item.Description,
                Status = item.Status,
                DisplayOrder = item.DisplayOrder,
                VendorId = item.VendorId,
                VendorCode = item.VendorCode,
                VendorName = item.VendorName,
                WarehouseCode= item.WarehouseCode,
                WarehouseId= item.WarehouseId,
                WarehouseName= item.WarehouseName,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                UpdatedByName = item.UpdatedByName,
                CreatedByName = item.CreatedByName,
                ChooseVendorId = item.ChooseVendorId,
                ChooseVendorCode = item.ChooseVendorCode,
                ChooseVendorName = item.ChooseVendorName,
                ChooseQuantity = item.ChooseQuantity,
                ChoosePrice = item.ChoosePrice,
                ChooseCurrency = item.ChooseCurrency,
                ChooseServiceFee = item.ChooseServiceFee,
                ChooseAmount = item.ChooseAmount,
                ChooseBy = item.ChooseBy,
                ChooseByName = item.ChooseByName,
                ChooseByDate = item.ChooseByDate,
                StatusPurchase = item.StatusPurchase,
                QuantityPurchase = item.QuantityPurchase ?? 0,
                QuantityPurchased = item.QuantityPurchased ?? 0,
                QuantityRemaining = (item.QuantityApproved ?? 0) - (item.QuantityPurchase ?? 0),
                RequestByName = item.RequestByName,
                RequestDate = item.RequestDate,
                RequestCode = item.RequestCode,
                RequestId = item.RequestId,
                RequestStatus = item.RequestStatus,
                IsCreatedOrder = item.IsCreatedOrder,
                PriceListDetailId = item.PriceListDetailId,
                OrderStatus = item.OrderStatus,
                PriceListName = item.PriceListName,
                PurchaseTypeId = item.PurchaseTypeId,
                PurchaseType = item.PurchaseType,
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<PurchaseOrderDto>> Handle(GetPurchaseOrderById request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetPurchaseOrderId(request.PurchaseRequestDetailId);
            var result = items.Select(item => new PurchaseOrderDto()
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
            });
            return result;
        }

        public async Task<PagedResult<List<PurchaseRequestDetailDto>>> Handle(PurchaseRequestDetailFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseRequestDetailDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseRequestDetail>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.FilterDetail(request.Keyword, fopRequest);
            var data = datas.Select(x => new
            {
                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                Quantity = x.Quantity,
                QuantityApproved = x.QuantityApproved,
                PurchaseRequestMappingOrders = x.PurchaseRequestMappingOrders
            })
            .GroupBy(x => x.PurchaseRequestDetailId)
            .Select(x =>
            {
                var i = datas.FirstOrDefault(t => t.Id == x.Key);
                return new PurchaseRequestDetailDto()
                {
                    Id = (Guid)x.Key,
                    PurchaseRequestId = i.PurchaseRequestId,
                    PurchaseRequestDetailId = i.PurchaseRequestDetailId,
                    ProductId = i.ProductId,
                    ProductCode = i.ProductCode,
                    ProductName = i.ProductName,
                    ProductImage = i.ProductImage,
                    ProductCodeNcc= i.ProductCodeNcc,
                    ProductNameNcc= i.ProductNameNcc,
                    Origin = i.Origin,
                    SubUnitCode = i.SubUnitCode,
                    SubUnitName= i.SubUnitName,
                    SubQuantity = i.SubQuantity,
                    ExchangeRate= i.ExchangeRate,
                    Calculation = i.Calculation,
                    UnitId = i.UnitId,
                    GroupUnitId = i.GroupUnitId,
                    UnitCode = i.UnitCode,
                    UnitName = i.UnitName,
                    UnitType = i.UnitType,
                    UnitRate = i.UnitRate,
                    Quantity = x.Sum(y => y.Quantity),
                    QuantityApproved = x.Sum(y => y.QuantityApproved),
                    QuantityRemaining = (x.Sum(y => y.QuantityApproved) ?? 0) - (x.Sum(y => y.PurchaseRequestMappingOrders.Sum(z => z.QuantityPurchase)) ?? 0),
                    UnitPrice = i.UnitPrice,
                    ServiceFee = i.ServiceFee,
                    CurrencyCode = i.CurrencyCode,
                    DeliveryDate = i.DeliveryDate,
                    PriorityLevel = i.PriorityLevel,
                    Socode = i.Socode,
                    SaleOrderNumber = i.SaleOrderNumber,
                    SoId= i.SoId,
                    VendorId = i.VendorId,
                    VendorCode = i.VendorCode,
                    VendorName = i.VendorName,
                    WarehouseId = i.WarehouseId,
                    WarehouseCode = i.WarehouseCode,
                    WarehouseName = i.WarehouseName,
                    Status = i.Status,
                    Note = i.Note,
                    Description = i.Description,
                    StatusPurchase = i.StatusPurchase,
                    DisplayOrder = i.DisplayOrder,
                    CreatedBy = i.CreatedBy,
                    CreatedDate = i.CreatedDate,
                    CreatedByName = i.CreatedByName,
                    ActualQuantityPurchase = x.Sum(y => y.PurchaseRequestMappingOrders.Where(a => a.PurchaseOrder.Status == 2).Sum(z => z.QuantityPurchase)),
                    QuantityPurchase = x.Sum(y => y.PurchaseRequestMappingOrders.Sum(z => z.QuantityPurchase)),
                    QuantityPurchased = x.Sum(y => y.PurchaseRequestMappingOrders.Sum(z => z.QuantityPurchased)),
                    STT = i.DisplayOrder
                };
            }).ToList();

            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
    }
}
