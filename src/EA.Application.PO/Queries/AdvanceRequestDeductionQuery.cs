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
    public class AdvanceRequestDeductionPagingQuery : FopQuery, IQuery<PagedResult<List<AdvanceRequestDeductionDto>>>
    {
        public AdvanceRequestDeductionPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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

    public class AdvanceRequestDeductionQueryHandler : IQueryHandler<AdvanceRequestDeductionPagingQuery, PagedResult<List<AdvanceRequestDeductionDto>>>
    {
        private readonly IAdvanceRequestDeductionRepository _repository;
        public AdvanceRequestDeductionQueryHandler(IAdvanceRequestDeductionRepository advanceRequestDeductionRepository)
        {
            _repository = advanceRequestDeductionRepository;
        }

        public async Task<PagedResult<List<AdvanceRequestDeductionDto>>> Handle(AdvanceRequestDeductionPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<AdvanceRequestDeductionDto>>();
            var fopRequest = FopExpressionBuilder<AdvanceRequestDeduction>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var data = datas.Select(item =>
            {
                return new AdvanceRequestDeductionDto()
                {
                    Id = item.Id,
                    AdvanceRequestId = item.AdvanceRequestId,
                    AdvanceRequestCode = item.AdvanceRequestCode,
                    VoucherTypeId = item.VoucherTypeId,
                    VoucherTypeCode = item.VoucherTypeCode,
                    VoucherTypeName = item.VoucherTypeName,
                    VoucherNumber = item.VoucherNumber,
                    VoucherDate = item.VoucherDate,
                    Amount = item.Amount,
                    Note = item.Note,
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
