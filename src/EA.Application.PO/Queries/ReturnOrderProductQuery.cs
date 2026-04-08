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

namespace EA.Application.PO.Queries
{
    public class ReturnOrderProductPagingQuery : FopQuery, IQuery<PagedResult<List<ReturnOrderProductDto>>>
    {
        public ReturnOrderProductPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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
    
    public class ReturnOrderProductQueryHandler : IQueryHandler<ReturnOrderProductPagingQuery, PagedResult<List<ReturnOrderProductDto>>>
    {

        private readonly IReturnOrderProductRepository _repository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;

        public ReturnOrderProductQueryHandler(
            IReturnOrderProductRepository returnOrderRepository, 
            IPurchaseProductRepository purchaseProductRepository)
        {
            _repository = returnOrderRepository;
            _purchaseProductRepository = purchaseProductRepository;
        }

        public async Task<PagedResult<List<ReturnOrderProductDto>>> Handle(ReturnOrderProductPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ReturnOrderProductDto>>();
            var fopRequest = FopExpressionBuilder<ReturnOrderProduct>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var purchaseProducts = await _purchaseProductRepository.GetByListId(datas.Select(x => x.PurchaseProductId ?? Guid.Empty).ToList());
            var data = datas.Select((x, i) =>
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
                    //CurrencyCode = returnOrder.CurrencyCode,
                    TaxCategoryId = x.TaxCategoryId,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    UnitPrice = x.UnitPrice,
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
