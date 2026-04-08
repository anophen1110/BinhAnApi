using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Transports;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{
    public class RequestAquoteQueryById : IQuery<RequestAquoteDto>
    {
        public RequestAquoteQueryById()
        {
        }

        public RequestAquoteQueryById(Guid requestAquoteId)
        {
            RequestAquoteId = requestAquoteId;
        }

        public Guid RequestAquoteId { get; set; }
    }
    public class RequestAquotePagingQuery : FopQuery,  IQuery<PagedResult<List<RequestAquoteDto>>>
    {


        public RequestAquotePagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;

        }

        public string? Keyword { get; set; }
    }


    public class RequestAquoteQueryHandler : IQueryHandler<RequestAquoteQueryById, RequestAquoteDto>,
                                             IQueryHandler<RequestAquotePagingQuery, PagedResult<List<RequestAquoteDto>>>
    {
        private readonly IRequestAquoteRepository _RequestAquoteRepository;
        public RequestAquoteQueryHandler(IRequestAquoteRepository RequestAquoteRespository)
        {
            _RequestAquoteRepository = RequestAquoteRespository;
        }
        public async Task<RequestAquoteDto> Handle(RequestAquoteQueryById request, CancellationToken cancellationToken)
        {
            var item = await _RequestAquoteRepository.GetById(request.RequestAquoteId);
            RequestAquoteDto result = ObjectMapper<RequestAquote, RequestAquoteDto>.MapToObject<RequestAquoteDto>(item ?? new RequestAquote());
            result.Details = ObjectMapper<RequestAquoteProduct, RequestAquoteProductDto>.MapToList<RequestAquoteProductDto>(item.RequestAquoteProducts.ToList());
            return result;
        }
        public async Task<PagedResult<List<RequestAquoteDto>>> Handle(RequestAquotePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<RequestAquoteDto>>();

            var fopRequest = FopExpressionBuilder<RequestAquote>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _RequestAquoteRepository.Filter(request.Keyword, fopRequest);
            var data = datas.OrderByDescending(x => x.CreatedDate).Select(x =>
            {
                var item = ObjectMapper<RequestAquote, RequestAquoteDto>.MapToObject<RequestAquoteDto>(x);
                return item;
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

    }
}
