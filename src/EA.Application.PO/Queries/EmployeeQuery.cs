using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using static MassTransit.ValidationResultExtensions;

namespace EA.Application.PO.Queries
{
    public class EmployeeQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public EmployeeQueryComboBox(int? status, Guid? groupId)
        {
            Status = status;
            GroupId = groupId;
        }
        public int? Status { get; set; }
        public Guid? GroupId { get; set; }
    }
    public class EmployeeQueryById : IQuery<EmployeeDto>
    {
        public EmployeeQueryById()
        {
        }

        public EmployeeQueryById(Guid employeeId)
        {
            EmployeeId = employeeId;
        }

        public Guid EmployeeId { get; set; }
    }
    public class EmployeeQueryByAccountId : IQuery<EmployeeDto>
    {
        public EmployeeQueryByAccountId()
        {
        }

        public EmployeeQueryByAccountId(Guid accountId)
        {
            AccountId = accountId;
        }

        public Guid AccountId { get; set; }
    }

    public class EmployeeQueryByCode : IQuery<EmployeeDto>
    {
        public EmployeeQueryByCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class EmployeePagingQuery : FopQuery, IQuery<PagedResult<List<EmployeeDto>>>
    {
        public EmployeePagingQuery(int? status, string? keyword, Guid? groupId, string filter, string order, int pageNumber, int pageSize)
        {
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            Status = status;
            Keyword = keyword;
            GroupId = groupId;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
        public Guid? GroupId { get; set; }

    }

    public class EmployeeQueryHandler : IQueryHandler<EmployeeQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<EmployeeQueryById, EmployeeDto>,
                                             IQueryHandler<EmployeeQueryByCode, EmployeeDto>,
                                             IQueryHandler<EmployeePagingQuery, PagedResult<List<EmployeeDto>>>,
                                             IQueryHandler<EmployeeQueryByAccountId, EmployeeDto>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IGroupEmployeeMappingRepository _groupEmpRepository;
        public EmployeeQueryHandler(IEmployeeRepository employeeRespository, IGroupEmployeeMappingRepository groupEmpRepository)
        {
            _employeeRepository = employeeRespository;
            _groupEmpRepository = groupEmpRepository;
        }

        public async Task<EmployeeDto> Handle(EmployeeQueryById request, CancellationToken cancellationToken)
        {
            var item = await _employeeRepository.GetByIdQuery(request.EmployeeId);
            var groupEmp = await _groupEmpRepository.Filter(request.EmployeeId);
            var result = new EmployeeDto()
            {
                Id = item.Id,
                IsVendor = item.IsVendor,
                Code = item.Code,
                AccountId = item.AccountId,
                AccountName = item.AccountName,
                Email = item.Email,
                Name = item.Name,
                Image = item.Image,
                Phone = item.Phone,
                Country = item.Country,
                Province = item.Province,
                District = item.District,
                Ward = item.Ward,
                Address = item.Address,
                Gender = item.Gender,
                Year = item.Year,
                Month = item.Month,
                Day = item.Day,
                TaxCode = item.TaxCode,
                GroupEmployee = item.GroupEmployee,
                Description = item.Description,
                Status = item.Status,
                CreatedDate = item.CreatedDate,
                CreatedBy = item.CreatedBy,
                UpdatedDate = item.UpdatedDate,
                UpdatedBy = item.UpdatedBy,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                Groups = groupEmp.Select(x => new GroupEmployeeMappingDto()
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    GroupEmployeeId = x.GroupEmployeeId,
                    GroupEmployeeName = x.GroupEmployee?.Name,
                    IsLeader = x.IsLeader
                }).ToList(),
                ListAddress = item.VendorAddress?.Select(x => new VendorAddressDto()
                {
                    Id = x.Id,
                    VendorId = x.VendorId,
                    EmployeeId = x.EmployeeId,
                    Name = x.Name,
                    Country = x.Country,
                    Province = x.Province,
                    District = x.District,
                    Ward = x.Ward,
                    Address = x.Address,
                    BillingDefault = x.BillingDefault,
                    ShippingDefault = x.ShippingDefault,
                    Email = x.Email,
                    Phone = x.Phone,
                    ZipCode = x.ZipCode,
                    Note = x.Note,
                    DisplayOrder = x.DisplayOrder,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    CreatedByName = x.CreatedByName,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    UpdatedByName = x.UpdatedByName
                }).ToList(),
                ListContact = item.VendorContact.Select(x => new VendorContactDto()
                {
                    Id = x.Id,
                    VendorId = x.VendorId,
                    EmployeeId = x.EmployeeId,
                    Gender = x.Gender,
                    Facebook = x.Facebook,
                    Tags = x.Tags,
                    Address = x.Address,
                    Name = x.Name,
                    JobTitle = x.JobTitle,
                    Phone = x.Phone,
                    Email = x.Email,
                    Note = x.Note,
                    Status = x.Status,
                    DisplayOrder = x.DisplayOrder,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate
                }).ToList(),
                ListBank = item.VendorBank.Select(x => new VendorBankDto()
                {
                    Id = x.Id,
                    VendorId = x.VendorId,
                    EmployeeId = x.EmployeeId,
                    AccountName = x.AccountName,
                    AccountNumber = x.AccountNumber,
                    BankBranch = x.BankBranch,
                    IsDefault = x.IsDefault,
                    BankId = x.BankId,
                    BankCode= x.BankCode,
                    BankName= x.BankName,
                    BankShortName= x.BankShortName,
                    Status = x.Status,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    CreatedByName = x.CreatedByName,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    UpdatedByName = x.UpdatedByName,
                    SortOrder = x.SortOrder
                }).ToList()
            };
            return result;
        }
        public async Task<EmployeeDto> Handle(EmployeeQueryByCode request, CancellationToken cancellationToken)
        {
            var item = await _employeeRepository.GetByCode(request.Code);
            var result = new EmployeeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                AccountId = item.AccountId
            };
            return result;
        }

        public async Task<PagedResult<List<EmployeeDto>>> Handle(EmployeePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<EmployeeDto>>();

            var fopRequest = FopExpressionBuilder<Employee>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var filter = new Dictionary<string, object>();
            if (request.Status != null)
            {
                filter.Add("status", request.Status.ToString());
            }
            if (request.GroupId != null)
            {
                filter.Add("groupId", request.GroupId);
            }
            var (datas, count) = await _employeeRepository.Filter(request.Keyword, filter, fopRequest);
            var result = datas.Select(obj =>
            {
                return new EmployeeDto()
                {
                    Id = obj.Id,
                    AccountId = obj.AccountId,
                    Email = obj.Email,
                    Code = obj.Code,
                    Name = obj.Name,
                    Image = obj.Image,
                    GroupEmployee = obj.GroupEmployee,
                    Description = obj.Description,
                    Status = obj.Status,
                    //CreatedBy = obj.CreatedBy,
                    //CreatedDate = obj.CreatedDate,
                    //UpdatedBy = obj.UpdatedBy,
                    //UpdatedDate = obj.UpdatedDate,
                    //CreatedByName = obj.CreatedByName,
                    //UpdatedByName = obj.UpdatedByName,
                };
            }).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(EmployeeQueryComboBox request, CancellationToken cancellationToken)
        {

            var Employees = await _employeeRepository.GetListCbx(request.Status, request.GroupId);
            var result = Employees.Where(x => x.Status == request.Status).Select(x => new ComboBoxDto()
            {
                Key = x.Email,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }

        public async Task<EmployeeDto> Handle(EmployeeQueryByAccountId request, CancellationToken cancellationToken)
        {
            var item = await _employeeRepository.GetByAccountId(request.AccountId);
            if (item != null)
            {
                var result = new EmployeeDto()
                {
                    Id = item.Id,
                    Code = item.Code,
                    AccountId = item.AccountId,
                    Email = item.Email,
                    Name = item.Name,
                    Image = item.Image,
                };
                return result;
            }
            return null;
        }
    }
}
