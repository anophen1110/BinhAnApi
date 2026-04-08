using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class PurchaseTypeQueryAll : IQuery<IEnumerable<PurchaseTypeDto>>
    {
        public PurchaseTypeQueryAll()
        {
        }
    }

    public class PurchaseTypeQueryListBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public PurchaseTypeQueryListBox(int? status, string? keyword)
        {
            Status = status;
            Keyword = keyword;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
    }
    public class PurchaseTypeQueryCheckExist : IQuery<bool>
    {

        public PurchaseTypeQueryCheckExist(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class PurchaseTypeQueryById : IQuery<PurchaseTypeDto>
    {
        public PurchaseTypeQueryById()
        {
        }

        public PurchaseTypeQueryById(Guid groupCategoryId)
        {
            PurchaseTypeId = groupCategoryId;
        }

        public Guid PurchaseTypeId { get; set; }
    }
    public class PurchaseTypePagingQuery : ListQuery, IQuery<PagingResponse<PurchaseTypeDto>>
    {
        public PurchaseTypePagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Filter = new Dictionary<string, object>();
            if (status != null)
            {
                Filter.Add("status", status);
            }
        }

        public PurchaseTypePagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Filter = new Dictionary<string, object>();
            if (status != null)
            {
                Filter.Add("status", status);
            }
        }

        public string? Keyword { get; set; }
        public Dictionary<string, object> Filter
        {
            get; set;
        }
    }

    public class PurchaseTypeQueryHandler : IQueryHandler<PurchaseTypeQueryListBox, IEnumerable<ComboBoxDto>>, 
                                             IQueryHandler<PurchaseTypeQueryAll, IEnumerable<PurchaseTypeDto>>, 
                                             IQueryHandler<PurchaseTypeQueryById, PurchaseTypeDto>, 
                                             IQueryHandler<PurchaseTypePagingQuery, PagingResponse<PurchaseTypeDto>>
    {
        private readonly IPurchaseTypeRepository _purchaseTypeRepository;
        public PurchaseTypeQueryHandler(IPurchaseTypeRepository purchaseTypeRepository)
        {
            _purchaseTypeRepository = purchaseTypeRepository;
        }

        public async Task<PurchaseTypeDto> Handle(PurchaseTypeQueryById request, CancellationToken cancellationToken)
        {
            var item = await _purchaseTypeRepository.GetById(request.PurchaseTypeId);
            var result = new PurchaseTypeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Type= item.Type,
                Name = item.Name,
                Description= item.Description,
                DisplayOrder = item.DisplayOrder,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            };
            return result;
        }

        public async Task<PagingResponse<PurchaseTypeDto>> Handle(PurchaseTypePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<PurchaseTypeDto>();
            var count = await _purchaseTypeRepository.FilterCount(request.Keyword, request.Filter);
            var datas = await _purchaseTypeRepository.Filter(request.Keyword, request.Filter, request.PageSize, request.PageIndex);
            var data = datas.Select(item => new PurchaseTypeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Type = item.Type,
                Name = item.Name,
                Description = item.Description,
                DisplayOrder = item.DisplayOrder,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            });
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<IEnumerable<PurchaseTypeDto>> Handle(PurchaseTypeQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _purchaseTypeRepository.GetAll();
            var result = datas.Select(item => new PurchaseTypeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Type= item.Type,
                Name = item.Name,
                Description = item.Description,
                DisplayOrder = item.DisplayOrder,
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

        public async Task<IEnumerable<ComboBoxDto>> Handle(PurchaseTypeQueryListBox request, CancellationToken cancellationToken)
        {

            var datas = await _purchaseTypeRepository.GetListListBox(request.Status, request.Keyword);
            var result = datas.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                Status= x.Status,
                Type= x.Type,
            });
            return result;
        }
    }
}
