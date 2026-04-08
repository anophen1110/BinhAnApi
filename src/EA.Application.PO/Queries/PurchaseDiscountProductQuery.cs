using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Net;

namespace EA.Application.PO.Queries
{

    public class PurchaseDiscountProductPagingQuery : FopQuery, IQuery<PagedResult<List<PurchaseDiscountProductDto>>>
    {
        public PurchaseDiscountProductPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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
    public class PurchaseDiscountProductQueryHandler : IQueryHandler<PurchaseDiscountProductPagingQuery, PagedResult<List<PurchaseDiscountProductDto>>>
    {
        private readonly IPurchaseDiscountProductRepository _repository;
        public PurchaseDiscountProductQueryHandler(IPurchaseDiscountProductRepository repository)
        {
            _repository = repository;
        }
     
        public async Task<PagedResult<List<PurchaseDiscountProductDto>>> Handle(PurchaseDiscountProductPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PurchaseDiscountProductDto>>();
            var fopRequest = FopExpressionBuilder<PurchaseDiscountProduct>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);

            var data = datas.Select(x =>
            {
                return new PurchaseDiscountProductDto()
                {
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
                    ReasonDiscount = x.ReasonDiscount,
                    //CurrencyCode = item.CurrencyCode,
                    TaxCategoryId = x.TaxCategoryId,
                    TaxRate = x.TaxRate,
                    Tax = x.Tax,
                    UnitPrice = x.UnitPrice,
                    UnitId = x.UnitId,
                    UnitName = x.UnitName,
                    UnitCode = x.UnitCode,
                    GroupUnitId = x.GroupUnitId,
                    UnitType = x.UnitType,
                    DisplayOrder = x.DisplayOrder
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
