using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{
    public class GroupEmployeeQueryAll : IQuery<IEnumerable<GroupEmployeeDto>>
    {
        public GroupEmployeeQueryAll()
        {
        }
    }

    public class GroupEmployeeQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public GroupEmployeeQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class GroupEmployeeQueryCheckCode : IQuery<bool>
    {

        public GroupEmployeeQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class GroupEmployeeQueryById : IQuery<GroupEmployeeDto>
    {
        public GroupEmployeeQueryById()
        {
        }

        public GroupEmployeeQueryById(Guid groupEmployeeId)
        {
            GroupEmployeeId = groupEmployeeId;
        }

        public Guid GroupEmployeeId { get; set; }
    }

    public class GroupEmployeeQueryByListId : IQuery<IEnumerable<GroupEmployeeDto>>
    {
        public GroupEmployeeQueryByListId()
        {
        }

        public GroupEmployeeQueryByListId(List<Guid> listGroupEmployeeId)
        {
            ListGroupEmployeeId = listGroupEmployeeId;
        }

        public List<Guid> ListGroupEmployeeId { get; set; }
    }
    public class GroupEmployeePagingQuery : FopQuery, IQuery<PagedResult<List<GroupEmployeeDto>>>
    {
        public GroupEmployeePagingQuery(string? keyword, int? status, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Status = status;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
        public int? Status { get; set; }
        public string Filter { get; set; }
        public string Order { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }


    public class GroupEmployeeQueryHandler : IQueryHandler<GroupEmployeeQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<GroupEmployeeQueryAll, IEnumerable<GroupEmployeeDto>>,
                                             IQueryHandler<GroupEmployeeQueryByListId, IEnumerable<GroupEmployeeDto>>,
                                             IQueryHandler<GroupEmployeeQueryCheckCode, bool>,
                                             IQueryHandler<GroupEmployeeQueryById, GroupEmployeeDto>,
                                             IQueryHandler<GroupEmployeePagingQuery, PagedResult<List<GroupEmployeeDto>>>
    {
        private readonly IGroupEmployeeRepository _groupEmployeeRepository;
        private readonly IGroupEmployeeMappingRepository _groupEmpMappingRepository;

        public GroupEmployeeQueryHandler(IGroupEmployeeRepository groupEmployeeRespository, IGroupEmployeeMappingRepository groupEmpMappingRepository)
        {
            _groupEmployeeRepository = groupEmployeeRespository;
            _groupEmpMappingRepository = groupEmpMappingRepository;
        }
        public async Task<bool> Handle(GroupEmployeeQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _groupEmployeeRepository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<GroupEmployeeDto> Handle(GroupEmployeeQueryById request, CancellationToken cancellationToken)
        {
            var groupEmployee = await _groupEmployeeRepository.GetById(request.GroupEmployeeId);
            var groupEmployeeMapping = await _groupEmpMappingRepository.CheckLeaderGroupEmpById(request.GroupEmployeeId);
            var result = new GroupEmployeeDto()
            {
                Id = groupEmployee.Id,
                Code = groupEmployee.Code,
                Name = groupEmployee.Name,
                Description = groupEmployee.Description,
                Status = groupEmployee.Status,
                CreatedDate = groupEmployee.CreatedDate,
                CreatedBy = groupEmployee.CreatedBy,
                UpdatedDate = groupEmployee.UpdatedDate,
                UpdatedBy = groupEmployee.UpdatedBy,
                CreatedByName = groupEmployee.CreatedByName,
                UpdatedByName = groupEmployee.UpdatedByName,
                Leader = groupEmployeeMapping
            };
            return result;
        }

        public async Task<PagedResult<List<GroupEmployeeDto>>> Handle(GroupEmployeePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<GroupEmployeeDto>>();

            var fopRequest = FopExpressionBuilder<GroupEmployee>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (GroupEmployee, count) = await _groupEmployeeRepository.Filter(request.Keyword, request.Status, fopRequest);

            var data = GroupEmployee.Select(item => new GroupEmployeeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                Status = item.Status,
                CreatedDate = item.CreatedDate,
                CreatedBy = item.CreatedBy,
                UpdatedDate = item.UpdatedDate,
                UpdatedBy = item.UpdatedBy,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                Leader = item.GroupEmployeeMappings.Any(x => x.IsLeader == true && x.GroupEmployeeId == item.Id)
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<GroupEmployeeDto>> Handle(GroupEmployeeQueryAll request, CancellationToken cancellationToken)
        {
            var GroupEmployees = await _groupEmployeeRepository.GetAll();
            var result = GroupEmployees.Select(GroupEmployee => new GroupEmployeeDto()
            {
                Id = GroupEmployee.Id,
                Code = GroupEmployee.Code,
                Name = GroupEmployee.Name,
                Description = GroupEmployee.Description,
                Status = GroupEmployee.Status,
                CreatedDate = GroupEmployee.CreatedDate,
                UpdatedDate = GroupEmployee.UpdatedDate,
                CreatedBy = GroupEmployee.CreatedBy,
                UpdatedBy = GroupEmployee.UpdatedBy,
                CreatedByName = GroupEmployee.CreatedByName,
                UpdatedByName = GroupEmployee.UpdatedByName
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(GroupEmployeeQueryComboBox request, CancellationToken cancellationToken)
        {

            var GroupEmployees = await _groupEmployeeRepository.GetListCbx(request.Status);
            var result = GroupEmployees.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }

        public async Task<IEnumerable<GroupEmployeeDto>> Handle(GroupEmployeeQueryByListId request, CancellationToken cancellationToken)
        {
            var items = await _groupEmployeeRepository.GetByListId(request.ListGroupEmployeeId);
            var result = items.Select(item => new GroupEmployeeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Leader = item.GroupEmployeeMappings.Any(x => x.IsLeader == true && x.GroupEmployeeId == item.Id)
            }).ToList();
            return result;
        }
    }
}
