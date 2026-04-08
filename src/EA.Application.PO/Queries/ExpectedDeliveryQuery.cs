using AutoMapper.Internal;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;

namespace EA.Application.PO.Queries
{
    public class ExpectedDeliveryPagingQuery : FopQuery, IQuery<PagedResult<List<ExpectedDeliveryDto>>>
    {
        public ExpectedDeliveryPagingQuery(string? filter, string? order, int pageNumber, int pageSize)
        {
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Filter { get; set; }
        public string? Order { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    public class ExpectedDeliveryGetByListPurchaseProduct : IQuery<List<ExpectedDeliveryDto>>
    {
        public ExpectedDeliveryGetByListPurchaseProduct(string listGuid)
        {
            ListGuid = listGuid;
        }
        public string ListGuid { get; set; }
    }
    public class ExpectedDeliveryQueryHandler : IQueryHandler<ExpectedDeliveryPagingQuery, PagedResult<List<ExpectedDeliveryDto>>>,
        IQueryHandler<ExpectedDeliveryGetByListPurchaseProduct, List<ExpectedDeliveryDto>>
    {
        private readonly IExpectedDeliveryRepository _repository;
        public ExpectedDeliveryQueryHandler(IExpectedDeliveryRepository expectedDeliveryRepository)
        {
            _repository = expectedDeliveryRepository;
        }

        public async Task<List<ExpectedDeliveryDto>> Handle(ExpectedDeliveryGetByListPurchaseProduct request, CancellationToken cancellationToken)
        {
            List<Guid> listGuid = new List<Guid>();
            if (request.ListGuid != "")
            {
                listGuid = request.ListGuid.Split(",").Select(x => new Guid(x)).ToList();
            }
            var datas = await _repository.GetByPurchaseProductId(listGuid);
            var data = datas?.OrderBy(x => x.ExpectedDate).Select(item => new ExpectedDeliveryDto()
            {
                Id = item.Id,
                Note = item.Note,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                QuantityExpected = item.QuantityExpected,
                PurchaseProductId = item.PurchaseProductId,
                UpdatedByName = item.UpdatedByName,
                CreatedByName = item.CreatedByName,
                ExpectedDate = item.ExpectedDate
            }).ToList();
            return data;
        }
        public async Task<PagedResult<List<ExpectedDeliveryDto>>> Handle(ExpectedDeliveryPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ExpectedDeliveryDto>>();

            var fopRequest = FopExpressionBuilder<ExpectedDelivery>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _repository.Filter(fopRequest);

            var data = datas?.Select(item => new ExpectedDeliveryDto()
            {
                Id = item.Id,
                Note = item.Note,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                QuantityExpected = item.QuantityExpected,
                PurchaseProductId = item.PurchaseProductId,
                UpdatedByName = item.UpdatedByName,
                CreatedByName = item.CreatedByName,
                ExpectedDate = item.ExpectedDate

            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
    }
}
