using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class TermsQueryAll : IQuery<IEnumerable<TermsDto>>
    {
        public TermsQueryAll()
        {
        }
    }

    public class TermsQueryListBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public TermsQueryListBox(int? status, string? keyword)
        {
            Status = status;
            Keyword = keyword;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
    }
    public class TermsQueryCheckExist : IQuery<bool>
    {

        public TermsQueryCheckExist(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class TermsQueryById : IQuery<TermsDto>
    {
        public TermsQueryById()
        {
        }

        public TermsQueryById(Guid groupCategoryId)
        {
            TermsId = groupCategoryId;
        }

        public Guid TermsId { get; set; }
    }
    public class TermsPagingQuery : FopQuery, IQuery<PagedResult<List<TermsDto>>>
    {
        public TermsPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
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

    public class TermsQueryHandler : IQueryHandler<TermsQueryListBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<TermsQueryAll, IEnumerable<TermsDto>>,
                                             IQueryHandler<TermsQueryById, TermsDto>,
                                             IQueryHandler<TermsPagingQuery, PagedResult<List<TermsDto>>>
    {
        private readonly ITermsRepository _TermsRepository;
        public TermsQueryHandler(ITermsRepository TermsRepository)
        {
            _TermsRepository = TermsRepository;
        }

        public async Task<TermsDto> Handle(TermsQueryById request, CancellationToken cancellationToken)
        {
            var item = await _TermsRepository.GetById(request.TermsId);
            var result = new TermsDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                Status = item.Status,
                Type= item.Type,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            };
            return result;
        }

        public async Task<PagedResult<List<TermsDto>>> Handle(TermsPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<TermsDto>>();
            var fopRequest = FopExpressionBuilder<Terms>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _TermsRepository.Filter(request.Keyword, fopRequest);

            var data = datas.Select(item =>
            { 
                return new TermsDto()
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name= item.Name,
                    Status= item.Status,
                    Type= item.Type
                };
            }).ToList();

            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<TermsDto>> Handle(TermsQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _TermsRepository.GetAll();
            var result = datas.Select(item => new TermsDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Type= item.Type,
                Description = item.Description,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(TermsQueryListBox request, CancellationToken cancellationToken)
        {

            var datas = await _TermsRepository.GetListListBox(request.Status, request.Keyword);
            var result = datas.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
