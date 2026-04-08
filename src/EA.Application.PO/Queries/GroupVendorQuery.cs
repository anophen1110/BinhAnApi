using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class GroupVendorQueryAll : IQuery<IEnumerable<GroupVendorDto>>
    {
        public GroupVendorQueryAll()
        {
        }
    }

    public class GroupVendorQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public GroupVendorQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class GroupVendorQueryCheckCode : IQuery<bool>
    {

        public GroupVendorQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class GroupVendorQueryById : IQuery<GroupVendorDto>
    {
        public GroupVendorQueryById()
        {
        }

        public GroupVendorQueryById(Guid Id)
        {
            GroupVendorId = Id;
        }

        public Guid GroupVendorId { get; set; }
    }
    public class GroupVendorPagingQuery : ListQuery, IQuery<PagingResponse<GroupVendorDto>>
    {
        public GroupVendorPagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Status = status;
        }

        public GroupVendorPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Status = status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }
    }

    public class GroupVendorQueryHandler : IQueryHandler<GroupVendorQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<GroupVendorQueryAll, IEnumerable<GroupVendorDto>>,
                                             IQueryHandler<GroupVendorQueryCheckCode, bool>,
                                             IQueryHandler<GroupVendorQueryById, GroupVendorDto>,
                                             IQueryHandler<GroupVendorPagingQuery, PagingResponse<GroupVendorDto>>
    {
        private readonly IGroupVendorRepository _GroupVendorRepository;
        public GroupVendorQueryHandler(IGroupVendorRepository GroupVendorRespository)
        {
            _GroupVendorRepository = GroupVendorRespository;
        }
        public async Task<bool> Handle(GroupVendorQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _GroupVendorRepository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<GroupVendorDto> Handle(GroupVendorQueryById request, CancellationToken cancellationToken)
        {
            var groupVendor = await _GroupVendorRepository.GetById(request.GroupVendorId);
            var result = new GroupVendorDto()
            {
                Id = groupVendor.Id,
                Code = groupVendor.Code,
                Name = groupVendor.Name,
                Description = groupVendor.Description,
                Status = groupVendor.Status,
                CreatedBy = groupVendor.CreatedBy,
                CreatedDate = groupVendor.CreatedDate,
                CreatedByName = groupVendor.CreatedByName,
                UpdatedByName = groupVendor.UpdatedByName,
                UpdatedBy = groupVendor.UpdatedBy,
                UpdatedDate = groupVendor.UpdatedDate,
                OrganizationId = groupVendor.OrganizationId,
            };
            return result;
        }

        public async Task<PagingResponse<GroupVendorDto>> Handle(GroupVendorPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<GroupVendorDto>();
            var count = await _GroupVendorRepository.FilterCount(request.Keyword, request.Status);
            var groupVendors = await _GroupVendorRepository.Filter(request.Keyword, request.Status, request.PageSize, request.PageIndex);
            var data = groupVendors.OrderByDescending(x => x.CreatedDate).Select(groupVendor => new GroupVendorDto()
            {
                Id = groupVendor.Id,
                Code = groupVendor.Code,
                Name = groupVendor.Name,
                Description = groupVendor.Description,
                Status = groupVendor.Status,
                CreatedBy = groupVendor.CreatedBy,
                CreatedDate = groupVendor.CreatedDate,
                CreatedByName = groupVendor.CreatedByName,
                UpdatedByName = groupVendor.UpdatedByName,
                UpdatedBy = groupVendor.UpdatedBy,
                UpdatedDate = groupVendor.UpdatedDate,
                OrganizationId = groupVendor.OrganizationId,
            });
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<IEnumerable<GroupVendorDto>> Handle(GroupVendorQueryAll request, CancellationToken cancellationToken)
        {
            var groupVendors = await _GroupVendorRepository.GetAll();
            var result = groupVendors.Where(x => x.Status == 1).Select(groupVendor => new GroupVendorDto()
            {
                Id = groupVendor.Id,
                Code = groupVendor.Code,
                Name = groupVendor.Name,
                Description = groupVendor.Description,
                Status = groupVendor.Status,
                CreatedBy = groupVendor.CreatedBy,
                CreatedDate = groupVendor.CreatedDate,
                CreatedByName = groupVendor.CreatedByName,
                UpdatedByName = groupVendor.UpdatedByName,
                UpdatedBy = groupVendor.UpdatedBy,
                UpdatedDate = groupVendor.UpdatedDate,
                OrganizationId = groupVendor?.OrganizationId,
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(GroupVendorQueryComboBox request, CancellationToken cancellationToken)
        {

            var groupVendors = await _GroupVendorRepository.GetListCbx(request.Status);
            var result = groupVendors.Where(x=> x.Status == 1).Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
