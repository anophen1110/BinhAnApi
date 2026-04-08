using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using MassTransit.Internals;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace EA.Application.PO.Queries
{

    public class VendorQueryAll : IQuery<IEnumerable<VendorDto>>
    {
        public VendorQueryAll()
        {
        }
    }

    public class VendorQueryComboBox : IQuery<IEnumerable<VendorComboxDto>>
    {
        public VendorQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class VendorQueryCheckCode : IQuery<bool>
    {

        public VendorQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class VendorQueryById : IQuery<VendorDto>
    {
        public VendorQueryById()
        {
        }

        public VendorQueryById(Guid Id)
        {
            VendorId = Id;
        }

        public Guid VendorId { get; set; }
    }
    public class VendorQueryByCode : IQuery<VendorDto>
    {
        public VendorQueryByCode()
        {
        }

        public VendorQueryByCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }

    public class VendorPagingQuery : FopQuery, IQuery<PagedResult<List<VendorDto>>>
    {
        public VendorPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword= keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }
    public class VendorPagingWithEmployeeQuery : FopQuery, IQuery<PagedResult<List<VendorDto>>>
    {
        public VendorPagingWithEmployeeQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword= keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }
    public class VendorQueryExcel : FopQuery, IQuery<PagedResult<List<VendorDto>>>
    {
        public VendorQueryExcel(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }
    
    public class VendorQueryHandler : IQueryHandler<VendorQueryComboBox, IEnumerable<VendorComboxDto>>,
                                             IQueryHandler<VendorQueryAll, IEnumerable<VendorDto>>,
                                             IQueryHandler<VendorQueryCheckCode, bool>,
                                             IQueryHandler<VendorQueryById, VendorDto>,
                                             IQueryHandler<VendorQueryByCode, VendorDto>,
                                             IQueryHandler<VendorQueryExcel, PagedResult<List<VendorDto>>>,
                                             IQueryHandler<VendorPagingQuery, PagedResult<List<VendorDto>>>,
                                             IQueryHandler<VendorPagingWithEmployeeQuery, PagedResult<List<VendorDto>>>
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly IVendorAddressRepository _vendorAddressRepository;
        private readonly IVendorContactRepository _VendorContactRepository;
        private readonly IVendorBankRepository _vendorBankRepository;
        public VendorQueryHandler(
            IVendorRepository vendorRespository, 
            IVendorAddressRepository vendorAddressRepository, 
            IVendorContactRepository vendorContactRepository,
            IVendorBankRepository vendorBankRepository
            )
        {
            _vendorRepository = vendorRespository;
            _vendorAddressRepository = vendorAddressRepository;
            _VendorContactRepository = vendorContactRepository;
            _vendorBankRepository = vendorBankRepository;
        }
        public async Task<bool> Handle(VendorQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _vendorRepository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }
        public async Task<VendorDto> Handle(VendorQueryByCode request, CancellationToken cancellationToken)
        {
            var item = await _vendorRepository.GetByCode(request.Code);
            if (item != null)
            {
                var addresses = await _vendorAddressRepository.GetByParentId(item.Id);
                var contactInfos = await _VendorContactRepository.GetByParentId(item.Id);
                var banks = await _vendorBankRepository.GetByParentId(item.Id);
                var result = new VendorDto()
                {
                    Id = item.Id,
                    Type= item.Type,
                    IsCustomer = item.IsCustomer,
                    Image= item.Image,
                    Code= item.Code,
                    Name = item.Name,
                    Phone = item.Phone,
                    Email= item.Email,
                    Fax= item.Fax,
                    Country = item.Country,
                    Province= item.Province,
                    District= item.District,
                    Ward= item.Ward,
                    Address = item.Address,
                    ZipCode=item.ZipCode,
                    Website= item.Website,
                    TaxCode=item.TaxCode,
                    BusinessSector= item.BusinessSector,
                    CompanySize=item.CompanySize,
                    Capital = item.Capital,
                    EstablishedDate= item.EstablishedDate,
                    Tags= item.Tags,
                    Status= item.Status,
                    GroupVendorId= item.GroupVendorId,
                    GroupVendorName= item.GroupVendorName,
                    GroupEmployeeId=   item.GroupEmployeeId,
                    GroupEmployeeName= item.GroupEmployeeName,
                    Note= item.Note,
                    Gender= item.Gender,
                    Year= item.Year,
                    Month= item.Month,
                    Day= item.Day,
                    IdNumber= item.IdNumber,
                    DateOfIssuanceId= item.DateOfIssuanceId,
                    PlaceOfIssuanceId = item.PlaceOfIssuanceId,
                    Debt= item.Debt,
                    DebtLimit = item.DebtLimit,
                    CurrencyCode= item.Currency,
                    CurrencyName= item.CurrencyName,
                    CreatedBy = item.CreatedBy,
                    CreatedDate = item.CreatedDate,
                    CreatedByName = item.CreatedByName,
                    UpdatedBy = item.UpdatedBy,
                    UpdatedDate = item.UpdatedDate,
                    UpdatedByName = item.UpdatedByName,
                    ListAddress = addresses.Select(address => new VendorAddressDto()
                    {
                        Id = address.Id,
                        VendorId = address.VendorId,
                        Name = address.Name,
                        Country = address.Country,
                        Province = address.Province,
                        District = address.District,
                        Ward = address.Ward,
                        Address = address.Address,
                        BillingDefault = address.BillingDefault,
                        ShippingDefault = address.ShippingDefault,
                        Email = address.Email,
                        Phone = address.Phone,
                        ZipCode = address.ZipCode,
                        Note = address.Note,
                        DisplayOrder = address.DisplayOrder,
                        Status = address.Status,
                        CreatedBy = address.CreatedBy,
                        CreatedDate = address.CreatedDate,
                        CreatedByName= address.CreatedByName,
                        UpdatedBy= address.UpdatedBy,
                        UpdatedDate = address.UpdatedDate,
                        UpdatedByName= address.UpdatedByName
                    }).ToList(),
                    ListContact = contactInfos.Select(contact => new VendorContactDto()
                    {
                        Id = contact.Id,
                        VendorId = contact.VendorId,
                        Gender = contact.Gender,
                        Facebook = contact.Facebook,
                        Tags = contact.Tags,
                        Address = contact.Address,
                        Name = contact.Name,
                        JobTitle = contact.JobTitle,
                        Phone = contact.Phone,
                        Email = contact.Email,
                        Note = contact.Note,
                        Status = contact.Status,
                        DisplayOrder = contact.DisplayOrder,
                        CreatedBy = contact.CreatedBy,
                        CreatedDate = contact.CreatedDate,
                        UpdatedBy= contact.UpdatedBy,
                        UpdatedDate = contact.UpdatedDate
                    }).ToList(),
                    ListBank = banks.Select(bank => new VendorBankDto()
                    {
                        Id = bank.Id,
                        VendorId = bank.VendorId,
                        AccountName = bank.AccountName,
                        AccountNumber = bank.AccountNumber,
                        BankBranch = bank.BankBranch,
                        IsDefault = bank.IsDefault,
                        BankId= bank.BankId,
                        BankCode= bank.BankCode,
                        BankName= bank.BankName,
                        BankShortName= bank.BankShortName,    
                        Status = bank.Status,
                        CreatedBy = bank.CreatedBy,
                        CreatedDate = bank.CreatedDate,
                        CreatedByName= bank.CreatedByName,
                        UpdatedBy= bank.UpdatedBy,
                        UpdatedDate = bank.UpdatedDate,
                        UpdatedByName= bank.UpdatedByName,
                        SortOrder= bank.SortOrder
                    }).ToList()
                };
                return result;
            }
            return null;
        }

        public async Task<VendorDto> Handle(VendorQueryById request, CancellationToken cancellationToken)
        {
            var item = await _vendorRepository.GetById(request.VendorId); 
            var addresses = await _vendorAddressRepository.GetByParentId(request.VendorId); 
            var contactInfos = await _VendorContactRepository.GetByParentId(request.VendorId); 
            var banks = await _vendorBankRepository.GetByParentId(request.VendorId); 
            var result = new VendorDto()
            {
                Id = item.Id,
                Type= item.Type,
                IsCustomer = item.IsCustomer,
                Image= item.Image,
                Code= item.Code,
                Name = item.Name,
                Phone = item.Phone,
                Email= item.Email,
                Fax= item.Fax,
                Country = item.Country,
                Province= item.Province,
                District= item.District,
                Ward= item.Ward,
                Address = item.Address,
                ZipCode=item.ZipCode,
                Website= item.Website,
                TaxCode=item.TaxCode,
                BusinessSector= item.BusinessSector,
                CompanySize=item.CompanySize,
                Capital = item.Capital,
                EstablishedDate= item.EstablishedDate,
                Tags= item.Tags,
                Status= item.Status,
                GroupVendorId= item.GroupVendorId,
                GroupVendorName= item.GroupVendorName,
                GroupEmployeeId=   item.GroupEmployeeId,
                GroupEmployeeName= item.GroupEmployeeName,
                Note= item.Note,
                Gender= item.Gender,
                Year= item.Year,
                Month= item.Month,
                Day= item.Day,
                IdNumber= item.IdNumber,
                DateOfIssuanceId= item.DateOfIssuanceId,
                PlaceOfIssuanceId = item.PlaceOfIssuanceId,
                Debt= item.Debt,
                DebtLimit = item.DebtLimit,
                CurrencyCode= item.Currency,
                CurrencyName= item.CurrencyName,
                PaymentTermId = item.PaymentTermId,
                PaymentTermName = item.PaymentTermName,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                UpdatedByName = item.UpdatedByName,
                ListAddress = addresses.Select(address => new VendorAddressDto()
                {
                    Id = address.Id,
                    VendorId = address.VendorId,
                    Name = address.Name,
                    Country = address.Country,
                    Province = address.Province,
                    District = address.District,
                    Ward = address.Ward,
                    Address = address.Address,
                    BillingDefault = address.BillingDefault,
                    ShippingDefault = address.ShippingDefault,
                    Email = address.Email,
                    Phone = address.Phone,
                    ZipCode = address.ZipCode,
                    Note = address.Note,
                    DisplayOrder = address.DisplayOrder,
                    Status = address.Status,
                    CreatedBy = address.CreatedBy,
                    CreatedDate = address.CreatedDate,
                    CreatedByName= address.CreatedByName,
                    UpdatedBy= address.UpdatedBy,
                    UpdatedDate = address.UpdatedDate,
                    UpdatedByName= address.UpdatedByName
                }).ToList(),
                ListContact = contactInfos.Select(contact => new VendorContactDto()
                {
                    Id = contact.Id,
                    VendorId = contact.VendorId,
                    Gender = contact.Gender,
                    Facebook = contact.Facebook,
                    Tags = contact.Tags,
                    Address = contact.Address,
                    Name = contact.Name,
                    JobTitle = contact.JobTitle,
                    Phone = contact.Phone,
                    Email = contact.Email,
                    Note = contact.Note,
                    Status = contact.Status,
                    DisplayOrder = contact.DisplayOrder,
                    CreatedBy = contact.CreatedBy,
                    CreatedDate = contact.CreatedDate,
                    UpdatedBy= contact.UpdatedBy,
                    UpdatedDate = contact.UpdatedDate
                }).ToList(),
                ListBank = banks.Select(bank => new VendorBankDto()
                {
                    Id = bank.Id,
                    VendorId = bank.VendorId,
                    AccountName = bank.AccountName,
                    AccountNumber = bank.AccountNumber,
                    BankBranch = bank.BankBranch,
                    IsDefault = bank.IsDefault,
                    BankName= bank.BankName,
                    BankShortName= bank.BankShortName,
                    BankId= bank.BankId,
                    BankCode= bank.BankCode,
                    Status = bank.Status,
                    CreatedBy = bank.CreatedBy,
                    CreatedDate = bank.CreatedDate,
                    CreatedByName= bank.CreatedByName,
                    UpdatedBy= bank.UpdatedBy,
                    UpdatedDate = bank.UpdatedDate,
                    UpdatedByName= bank.UpdatedByName,
                    SortOrder= bank.SortOrder
                }).ToList()
            };
            return result;
        }

        public async Task<PagedResult<List<VendorDto>>> Handle(VendorPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<VendorDto>>();

            var fopRequest = FopExpressionBuilder<Vendor>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _vendorRepository.Filter(request.Keyword, fopRequest);
            var data = datas.Select(x => new VendorDto()
            {
                Id = x.Id,
                Type= x.Type,
                IsCustomer = x.IsCustomer,  
                Code= x.Code,
                Image= x.Image,
                Name = x.Name,
                Phone = x.Phone,    
                Email= x.Email,
                Fax= x.Fax,
                Country = x.Country,
                Province= x.Province,
                District= x.District,
                Ward= x.Ward,
                Address = x.Address,
                ZipCode=x.ZipCode,
                Website= x.Website,
                TaxCode=x.TaxCode,
                BusinessSector= x.BusinessSector,
                CompanySize=x.CompanySize,
                Capital = x.Capital,
                EstablishedDate= x.EstablishedDate,
                Tags= x.Tags,
                Status= x.Status,
                GroupVendorId= x.GroupVendorId,
                GroupVendorName= x.GroupVendorName,
                GroupEmployeeId=   x.GroupEmployeeId,
                GroupEmployeeName= x.GroupEmployeeName,
                Note= x.Note,
                Gender= x.Gender,
                Year= x.Year,
                Month= x.Month,
                Day= x.Day,
                IdNumber= x.IdNumber,
                DateOfIssuanceId= x.DateOfIssuanceId,
                PlaceOfIssuanceId = x.PlaceOfIssuanceId,    
                Debt= x.Debt,
                DebtLimit = x.DebtLimit,
                CurrencyCode= x.Currency,
                CurrencyName= x.CurrencyName,  
                PaymentTermId = x.PaymentTermId,
                PaymentTermName = x.PaymentTermName
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<PagedResult<List<VendorDto>>> Handle(VendorPagingWithEmployeeQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<VendorDto>>();

            var fopRequestEmp = FopExpressionBuilder<Employee>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var fopRequestVendor = FopExpressionBuilder<Vendor>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (dataVendor, dataEmployee, count) = await _vendorRepository.Filter(request.Keyword, fopRequestEmp, fopRequestVendor);
            List<VendorDto> data= new List<VendorDto>();
            var data_1 = dataVendor?.Select(x => new VendorDto()
            {
                Id = x.Id,
                Type= x.Type,
                IsCustomer = x.IsCustomer,  
                Code= x.Code,
                Image= x.Image,
                Name = x.Name,
                Phone = x.Phone,    
                Email= x.Email,
                Fax= x.Fax,
                Country = x.Country,
                Province= x.Province,
                District= x.District,
                Ward= x.Ward,
                Address = x.Address,
                ZipCode=x.ZipCode,
                Website= x.Website,
                TaxCode=x.TaxCode,
                BusinessSector= x.BusinessSector,
                CompanySize=x.CompanySize,
                Capital = x.Capital,
                EstablishedDate= x.EstablishedDate,
                Tags= x.Tags,
                Status= x.Status,
                GroupVendorId= x.GroupVendorId,
                GroupVendorName= x.GroupVendorName,
                GroupEmployeeId=   x.GroupEmployeeId,
                GroupEmployeeName= x.GroupEmployeeName,
                Note= x.Note,
                Gender= x.Gender,
                Year= x.Year,
                Month= x.Month,
                Day= x.Day,
                IdNumber= x.IdNumber,
                DateOfIssuanceId= x.DateOfIssuanceId,
                PlaceOfIssuanceId = x.PlaceOfIssuanceId,    
                Debt= x.Debt,
                DebtLimit = x.DebtLimit,
                CurrencyCode= x.Currency,
                CurrencyName= x.CurrencyName,  
                PaymentTermId = x.PaymentTermId,
                PaymentTermName = x.PaymentTermName
            }).ToList();
            
            var data_2 = dataEmployee?.Select(x => new VendorDto()
            {
                Id = x.Id,
                Code= x.Code,
                Image= x.Image,
                Name = x.Name
            }).ToList();
            if (data_1.Count > 0)
            {
                data.AddRange(data_1);
            }
            if (data_2.Count > 0)
            {
                data.AddRange(data_2);
            }
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<VendorDto>> Handle(VendorQueryAll request, CancellationToken cancellationToken)
        {
            var vendors = await _vendorRepository.GetAll();
            var result = vendors.Select((item, i) => new VendorDto()
            {
                STT = i + 1,
                Id = item.Id,
                VendorType = item.Type == 0 ? "Cá nhân" : item.Type == 1 ? "Doanh nghiệp" : "",
                IsCustomer = item.IsCustomer,
                Image = item.Image,
                Code = item.Code,
                Name = item.Name,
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
            }); ;
            return result;
        }
        public async Task<PagedResult<List<VendorDto>>> Handle(VendorQueryExcel request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<VendorDto>>();

            var fopRequest = FopExpressionBuilder<Vendor>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _vendorRepository.Filter(request.Keyword, fopRequest);
            var result = datas.Select((item, i) => new VendorDto()
            {
                STT = i + 1,
                Id = item.Id,
                VendorType = item.Type == 0 ? "Cá nhân" : item.Type == 1 ? "Doanh nghiệp" : "",
                IsCustomer = item.IsCustomer,
                Image = item.Image,
                Code = item.Code,
                Name = item.Name,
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

        public async Task<IEnumerable<VendorComboxDto>> Handle(VendorQueryComboBox request, CancellationToken cancellationToken)
        {

            var vendors = await _vendorRepository.GetListCbx(request.Status);
            var result = vendors.Select(x => new VendorComboxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                Image = x.Image,
            });
            return result;
        }
    }
}
