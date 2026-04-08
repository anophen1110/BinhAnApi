using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Net;

namespace EA.Application.PO.Queries
{
    public class ImportWarehouseProductPagingQuery : FopQuery, IQuery<PagedResult<List<ImportWarehouseProductDto>>>
    {
        public ImportWarehouseProductPagingQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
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
    public class ImportWarehouseProductQueryHandler : IQueryHandler<ImportWarehouseProductPagingQuery, PagedResult<List<ImportWarehouseProductDto>>>
    {
        private readonly IImportWarehouseProductRepository _repository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;

        public ImportWarehouseProductQueryHandler(IImportWarehouseProductRepository importWarehouseProductRepository, 
            IPurchaseProductRepository purchaseOrderDetailRepository)
        {
            _repository = importWarehouseProductRepository;
            _purchaseProductRepository = purchaseOrderDetailRepository;
        }

        public async Task<PagedResult<List<ImportWarehouseProductDto>>> Handle(ImportWarehouseProductPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ImportWarehouseProductDto>>();
            var fopRequest = FopExpressionBuilder<ImportWarehouseProduct>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var purchaseProducts = await _purchaseProductRepository.GetByListId(datas.Select(x => x?.PurchaseProductId ?? Guid.Empty).ToList());

            var data = datas.Select((a, i) =>
            {
                return new ImportWarehouseProductDto()
                {
                    STT = i + 1,
                    Id = a.Id,
                    PurchaseProductId = a.PurchaseProductId,
                    ImportWarehouseId = a.ImportWarehouseId,
                    PurchaseOrderId = a.PurchaseOrderId,
                    PurchaseOrderCode = a.PurchaseOrderCode,
                    QuantityRequest = a.QuantityRequest,
                    //Số lượng thực nhập của chi tiết đề nghị nhập kho
                    QuantityImported = a.QuantityImported,
                    //Số lượnng đề nghị nhập(bao gồm cả chưa xác nhận, xác nhận) của phiếu nhập kho
                    QuantityImportRequest = a.QuantityImportRequest,
                    //Số lượnng đề nghị đơn mua
                    QuantityOrder = purchaseProducts is not null ? purchaseProducts.Where(x => x.Id == a.PurchaseProductId).Select(x => x.Quantity ?? 0).FirstOrDefault() : 0,
                    ProductId = a.ProductId,
                    ProductCode = a.ProductCode,
                    ProductName = a.ProductName,
                    ProductImage = a.ProductImage,
                    Origin = a.Origin,
                    UnitCode = a.UnitCode,
                    UnitType = a.UnitType,
                    UnitName = a.UnitName,
                    ExpectedDeliveryId = a.ExpectedDeliveryId,
                    ExpectedDate = a.ExpectedDate,
                    Note = a.Note,
                    DisplayOrder = a.DisplayOrder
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
