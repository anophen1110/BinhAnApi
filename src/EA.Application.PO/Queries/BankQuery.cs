using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using static System.Net.Mime.MediaTypeNames;

namespace EA.Application.PO.Queries
{

    public class BankListboxQuery : IQuery<IEnumerable<BankListboxDto>>
    {
        public BankListboxQuery(string keyword, BankQueryParams @params)
        {
            Keyword = keyword;
            if (@params.Status != null)
            {
                Filter.Add("status", @params.Status);
            }
        }
        public string Keyword { get; set; }
        public Dictionary<string, object> Filter { get; set; } = new Dictionary<string, object>();
    }

    public class BankQueryById : IQuery<BankDto>
    {
        public BankQueryById(Guid id)
        {
            BankId = id;
        }

        public Guid BankId { get; set; }
    }


    public class BankPagingQuery : FopQuery, IQuery<PagedResult<IEnumerable<BankDto>>>
    {
        public BankPagingQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }

    public class BankQueryHandler : IQueryHandler<BankListboxQuery, IEnumerable<BankListboxDto>>,
                                     IQueryHandler<BankQueryById, BankDto>,
                                     IQueryHandler<BankPagingQuery, PagedResult<IEnumerable<BankDto>>>
    {
        private readonly IBankRepository _repository;
        public BankQueryHandler(IBankRepository respository)
        {
            _repository = respository;
        }

        public async Task<BankDto> Handle(BankQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.BankId);
            var result = new BankDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                ShortName = item.ShortName,
                Note = item.Note,
                SwiftCode = item.SwiftCode,
                Status = item.Status,
                Address = item.Address,
                DisplayOrder = item.DisplayOrder,
                EnglishName = item.EnglishName,
                Image = item.Image,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedByName = item.UpdatedByName,
                UpdatedDate = item.UpdatedDate
            };
            return result;
        }

        public async Task<PagedResult<IEnumerable<BankDto>>> Handle(BankPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<IEnumerable<BankDto>>();
            var fopRequest = FopExpressionBuilder<Bank>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var result = datas.Select(item => new BankDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                ShortName = item.ShortName,
                Note = item.Note,
                SwiftCode = item.SwiftCode,
                Status = item.Status,
                Address = item.Address,
                DisplayOrder = item.DisplayOrder,
                EnglishName = item.EnglishName,
                Image = item.Image,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedByName = item.UpdatedByName,
                UpdatedDate = item.UpdatedDate
            });

            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<BankListboxDto>> Handle(BankListboxQuery request, CancellationToken cancellationToken)
        {
            var datas = await _repository.Filter(request.Keyword, request.Filter);
            var result = datas.Select(x => new BankListboxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                Image = x.Image,
                ShortName = x.ShortName
            }) ?? Enumerable.Empty<BankListboxDto>();

            return result;
        }
    }
}
