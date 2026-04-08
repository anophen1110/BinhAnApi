using DocumentFormat.OpenXml.Spreadsheet;
using EA.Application.PO.Commands;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using MassTransit.Internals;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Object = EA.Domain.PO.Models.Object;

namespace EA.Application.PO.Queries
{

    public class ObjectQueryAll : IQuery<IEnumerable<ObjectDto>>
    {
        public ObjectQueryAll()
        {
        }
    }

    public class ObjectQueryComboBox : IQuery<IEnumerable<ObjectComboxDto>>
    {
        public ObjectQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class ObjectQueryCheckCode : IQuery<bool>
    {

        public ObjectQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class ObjectQueryById : IQuery<ObjectDto>
    {
        public ObjectQueryById()
        {
        }

        public ObjectQueryById(Guid Id)
        {
            ObjectId = Id;
        }

        public Guid ObjectId { get; set; }
    }
    public class ObjectQueryByCode : IQuery<ObjectDto>
    {
        public ObjectQueryByCode()
        {
        }

        public ObjectQueryByCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }

    public class ObjectQueryByAccountId : IQuery<ObjectDto>
    {
        public ObjectQueryByAccountId()
        {
        }

        public ObjectQueryByAccountId(Guid accountId)
        {
            AccountId = accountId;
        }

        public Guid AccountId { get; set; }
    }

    public class ObjectPagingQuery : FopQuery, IQuery<PagedResult<List<ObjectDto>>>
    {
        public ObjectPagingQuery(string? keyword, Dictionary<string, object> parameters, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Parameters = parameters;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public Dictionary<string, object> Parameters { get; set; }
        public string? Keyword { get; set; }
        public Guid? GroupId { get; set; }
    }

    public class ObjectQueryExcel : FopQuery, IQuery<PagedResult<List<ObjectDto>>>
    {
        public ObjectQueryExcel(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }

    public class ObjectQueryHandler : IQueryHandler<ObjectQueryComboBox, IEnumerable<ObjectComboxDto>>,
                                             IQueryHandler<ObjectQueryByCode, ObjectDto>,
                                             IQueryHandler<ObjectQueryById, ObjectDto>,
                                             IQueryHandler<ObjectPagingQuery, PagedResult<List<ObjectDto>>>,
                                             IQueryHandler<ObjectQueryExcel, PagedResult<List<ObjectDto>>>,
                                             IQueryHandler<ObjectQueryByAccountId, ObjectDto>
    {
        private readonly IObjectRepository _repository;
        private readonly IGroupEmployeeMappingRepository _groupEmpRepository;
        private readonly IObjectWorkProcessRepository _objectWorkProcessRepository;
        private readonly IObjectAddressRepository _addressRepository;
        private readonly IObjectContactRepository _contactRepository;
        private readonly IObjectBankRepository _bankRepository;
        public ObjectQueryHandler(
            IObjectRepository respository,
            IGroupEmployeeMappingRepository groupEmpRepository,
            IObjectAddressRepository addressRepository,
            IObjectContactRepository contactRepository,
            IObjectBankRepository bankRepository,
            IObjectWorkProcessRepository objectWorkProcessRepository)
        {
            _repository = respository;
            _groupEmpRepository = groupEmpRepository;
            _addressRepository = addressRepository;
            _contactRepository = contactRepository;
            _bankRepository = bankRepository;
            _objectWorkProcessRepository=objectWorkProcessRepository;
        }

        public async Task<ObjectDto> Handle(ObjectQueryByCode request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByCode(request.Code);
            if (item != null)
            {
                var addresses = await _addressRepository.GetByParentId(item.Id);
                var contactInfos = await _contactRepository.GetByParentId(item.Id);
                var banks = await _bankRepository.GetByParentId(item.Id);
                var workProcess = await _objectWorkProcessRepository.GetByParentId(item.Id);
                var result = ObjectMapper<Object, ObjectDto>.MapToObject<ObjectDto>(item);
                result.ListAddress = ObjectMapper<ObjectAddress, ObjectAddressDto>.MapToList<ObjectAddressDto>(addresses);
                result.ListContact = ObjectMapper<ObjectContact, ObjectContactDto>.MapToList<ObjectContactDto>(contactInfos);
                result.ListBank = ObjectMapper<ObjectBank, ObjectBankDto>.MapToList<ObjectBankDto>(banks);
                result.ListWorkProcess = ObjectMapper<ObjectWorkProcess, ObjectWorkProcessDto>.MapToList<ObjectWorkProcessDto>(workProcess);

                return result;
            }
            return null;
        }

        public async Task<ObjectDto> Handle(ObjectQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.ObjectId);
            if (item != null)
            {
                var addresses = await _addressRepository.GetByParentId(item.Id);
                var contactInfos = await _contactRepository.GetByParentId(item.Id);
                var banks = await _bankRepository.GetByParentId(item.Id);
                var workProcess = await _objectWorkProcessRepository.GetByParentId(item.Id);
                var result = ObjectMapper<Object, ObjectDto>.MapToObject<ObjectDto>(item);
                result.ListAddress = ObjectMapper<ObjectAddress, ObjectAddressDto>.MapToList<ObjectAddressDto>(addresses);
                result.ListContact = ObjectMapper<ObjectContact, ObjectContactDto>.MapToList<ObjectContactDto>(contactInfos);
                result.ListBank = ObjectMapper<ObjectBank, ObjectBankDto>.MapToList<ObjectBankDto>(banks);
                result.ListWorkProcess = ObjectMapper<ObjectWorkProcess, ObjectWorkProcessDto>.MapToList<ObjectWorkProcessDto>(workProcess);

                return result;
            }
            return null;
        }

        public async Task<PagedResult<List<ObjectDto>>> Handle(ObjectPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ObjectDto>>();

            var fopRequest = FopExpressionBuilder<Object>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _repository.Filter(request.Keyword, request.Parameters, fopRequest);
            var data = datas.Select(x => new ObjectDto()
            {
                Id = x.Id,
                Scope = x.Scope,
                Type = x.Type,
                IsCustomer = x.IsCustomer,
                IsEmployee = x.IsEmployee,
                IsVendor = x.IsVendor,
                AccountId = x.AccountId,
                AccountName = x.AccountName,
                Code = x.Code,
                Image = x.Image,
                ShortName = x.ShortName,
                Name = x.Name,
                Phone = x.Phone,
                Email = x.Email,
                Fax = x.Fax,
                Country = x.Country,
                Province = x.Province,
                District = x.District,
                Ward = x.Ward,
                Address = x.Address,
                ZipCode = x.ZipCode,
                Website = x.Website,
                TaxCode = x.TaxCode,
                BusinessSector = x.BusinessSector,
                CompanySize = x.CompanySize,
                Capital = x.Capital,
                EstablishedDate = x.EstablishedDate,
                Tags = x.Tags,
                Status = x.Status,
                GroupVendorId = x.GroupVendorId,
                GroupVendorName = x.GroupVendorName,
                GroupEmployeeId = x.GroupEmployeeId,
                GroupEmployeeName = x.GroupEmployeeName,
                GroupEmployee = x.GroupEmployee,
                Note = x.Note,
                Gender = x.Gender,
                Year = x.Year,
                Month = x.Month,
                Day = x.Day,
                IdNumber = x.IdNumber,
                DateOfIssuanceId = x.DateOfIssuanceId,
                PlaceOfIssuanceId = x.PlaceOfIssuanceId,
                Debt = x.Debt,
                DebtLimit = x.DebtLimit,
                CurrencyCode = x.CurrencyCode,
                CurrencyName = x.CurrencyName,
                PaymentTermId = x.PaymentTermId,
                PaymentTermName = x.PaymentTermName
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }              

        public async Task<IEnumerable<ObjectComboxDto>> Handle(ObjectQueryComboBox request, CancellationToken cancellationToken)
        {

            var vendors = await _repository.GetListCbx(request.Status);
            var result = vendors.Select(x => new ObjectComboxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                Image = x.Image,
            });
            return result;
        }

        public async Task<ObjectDto> Handle(ObjectQueryByAccountId request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByAccountId(request.AccountId);
            if (item != null)
            {
                var result = new ObjectDto()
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

        public async Task<PagedResult<List<ObjectDto>>> Handle(ObjectQueryExcel request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ObjectDto>>();

            var fopRequest = FopExpressionBuilder<Object>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            Dictionary<string, object> parameters = new Dictionary<string, object>();
            var (datas, count) = await _repository.Filter(request.Keyword, parameters, fopRequest);
            var result = datas.Select((item, i) => new ObjectDto()
            {
                STT = i + 1,
                Id = item.Id,
                VendorType = item.Type == 0 ? "Cá nhân" : item.Type == 1 ? "Doanh nghiệp" : "",
                VendorScope = item.Scope == 1 ? "Trong nước" : item.Type == 2 ? "Nước ngoài" : "",
                IsCustomer = item.IsCustomer,
                Image = item.Image,
                Code = item.Code,
                ShortName = item.ShortName,
                Phone = item.Phone,
                Email = item.Email,
                Fax = item.Fax,
                Country = item.Country,
                Province = item.Province,
                District = item.District,
                Ward = item.Ward,
                Address = item.Address,
                ZipCode = item.ZipCode,
                Website = item.Website,
                TaxCode = item.TaxCode,
                BusinessSector = item.BusinessSector,
                CompanySize = item.CompanySize,
                Capital = item.Capital,
                EstablishedDate = item.EstablishedDate,
                Tags = item.Tags,
                Status = item.Status,
                StatusString = item.Status == 0 ? "Không sủ dụng" : item.Status == 1 ? "Sử dụng" : "",
                GroupVendorName = item.GroupVendorName,
                GroupEmployeeName = item.GroupEmployeeName,
                Note = item.Note,
                Gender = item.Gender,
                Year = item.Year,
                Month = item.Month,
                Day = item.Day,
            }).ToList();
            response.Items = result;
            return response;
        }

    }
}
