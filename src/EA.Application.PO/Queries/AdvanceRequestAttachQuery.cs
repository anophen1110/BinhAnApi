using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{
    public class AdvanceRequestAttachPagingQuery : FopQuery, IQuery<PagedResult<List<AdvanceRequestAttachDto>>>
    {
        public AdvanceRequestAttachPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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

    public class AdvanceRequestAttachQueryHandler : IQueryHandler<AdvanceRequestAttachPagingQuery, PagedResult<List<AdvanceRequestAttachDto>>>
    {
        private readonly IAdvanceRequestAttachRepository _repository;
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        public AdvanceRequestAttachQueryHandler(IAdvanceRequestAttachRepository advanceRequestDetailRepository,
               IPaymentMethodRepository paymentMethodRepository
            )
        {
            _repository = advanceRequestDetailRepository;
            _paymentMethodRepository = paymentMethodRepository;
        }

        public async Task<PagedResult<List<AdvanceRequestAttachDto>>> Handle(AdvanceRequestAttachPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<AdvanceRequestAttachDto>>();
            var fopRequest = FopExpressionBuilder<AdvanceRequestAttach>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var data = datas.Select(item =>
            {
                return new AdvanceRequestAttachDto()
                {
                    Id = item.Id,
                    AdvanceRequestId = item.AdvanceRequestId,
                    AdvanceRequestCode = item.AdvanceRequestCode,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    ProductId = item.ProductId,
                    ProductCode = item.ProductCode,
                    ProductCodeNcc = item.ProductCodeNcc,
                    ProductName = item.ProductName,
                    ProductNameNcc = item.ProductNameNcc,
                    ProductImage = item.ProductImage,
                    QuantityActualImport = item.QuantityActualImport,
                    QuantityOk = item.QuantityOk,
                    UnitPrice = item.UnitPrice,
                    Amount = item.Amount,
                    SortOrder = item.SortOrder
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
