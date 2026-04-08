using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace EA.Application.PO.Queries
{
    public class CriteriaGroupQueryById : IQuery<CriteriaGroupDto>
    {
        public CriteriaGroupQueryById(Guid ids)
        {
            Ids = ids;
        }
        public Guid Ids { get; set; }
    }
    
    public class CriteriaGroupQueryCombobox: IQuery<IEnumerable<ComboBoxDto>>
    {

    }

    public class CriteriaGroupQueryPage : FopQuery, IQuery<PagedResult<IEnumerable<CriteriaGroupDto>>>
    {
        public CriteriaGroupQueryPage(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }

    public class CriteriaGroupQueryHandler : 
        IQueryHandler<CriteriaGroupQueryById, CriteriaGroupDto>,
        IQueryHandler<CriteriaGroupQueryPage, PagedResult<IEnumerable<CriteriaGroupDto>>>,
        IQueryHandler<CriteriaGroupQueryCombobox, IEnumerable<ComboBoxDto>>
    {
        private readonly ICriteriaGroupRepository _repository;
        public CriteriaGroupQueryHandler(ICriteriaGroupRepository respository)
        {
            _repository = respository;
        }
        
        public async Task<PagedResult<IEnumerable<CriteriaGroupDto>>> Handle(CriteriaGroupQueryPage request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<IEnumerable<CriteriaGroupDto>>();

            var fopRequest = FopExpressionBuilder<CriteriaGroup>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);

            var result = datas.Select(item => new CriteriaGroupDto()
            {
              Id = item.Id,
              Name = item.Name,
              Code = item.Code,
              SortOrder = item.SortOrder,
              Status = item.Status ,
              Description = item.Description ,
              CreatedBy = item.CreatedBy,
              CreatedByName = item.CreatedByName ,
              CreatedDate = item.CreatedDate ,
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

        public async Task<CriteriaGroupDto> Handle(CriteriaGroupQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Ids);
            var result = new CriteriaGroupDto()
            {
                Id = item.Id,
                Name = item.Name,
                Code = item.Code,
                SortOrder = item.SortOrder,
                Status = item.Status,
                Description = item.Description,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedByName = item.UpdatedByName,
                UpdatedDate = item.UpdatedDate
            };
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(CriteriaGroupQueryCombobox request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetAll();

            var result = item.Select(x => new ComboBoxDto()
            {
                Value = x.Id,
                Key = x.Code,
                Label = x.Name
            });

            return result;
        }
    }

    

}
