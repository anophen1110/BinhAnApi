using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class ObjectCommand : Command
    {
        public Guid Id { get; set; }
        public int? Scope { get; set; }
        public int? Type { get; set; }
        public bool? IsVendor { get; set; }
        public bool? IsEmployee { get; set; }
        public bool? IsCustomer { get; set; }
        public string Image { get; set; }
        public string Code { get; set; }
        public string? ShortName { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string Address { get; set; }
        /// <summary>
        /// Mã bưu chính
        /// </summary>
        public string ZipCode { get; set; }
        public string Website { get; set; }
        public string TaxCode { get; set; }
        public string BusinessSector { get; set; }
        public string CompanySize { get; set; }
        public decimal? Capital { get; set; }
        /// <summary>
        /// Ngày thành lập. Chỉ hiển thị khi Type = 1
        /// </summary>
        public DateTime? EstablishedDate { get; set; }
        public string Tags { get; set; }
        /// <summary>
        /// Trạng thái: 1-Sử dụng, 0-Không sử dụng
        /// </summary>
        public int? Status { get; set; }
        public Guid? GroupVendorId { get; set; }
        public string GroupVendorName { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string GroupEmployeeName { get; set; }
        public string GroupEmployee { get; set; }
        public string Note { get; set; }
        /// <summary>
        /// Giới tính. 0-Nam, 1-Nữ, 2-Khác. Chỉ hiện thị khi Type = 0
        /// </summary>
        public int? Gender { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        /// <summary>
        /// Số CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public string IdNumber { get; set; }
        /// <summary>
        /// Ngày cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public DateTime? DateOfIssuanceId { get; set; }
        /// <summary>
        /// Nơi cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public string PlaceOfIssuanceId { get; set; }
        /// <summary>
        /// Công nợ
        /// </summary>
        public decimal? Debt { get; set; }
        /// <summary>
        /// Hạn mức công nợ
        /// </summary>
        public decimal? DebtLimit { get; set; }
        /// <summary>
        /// Tiền tệ chính
        /// </summary>
        public string CurrencyCode { get; set; }
        /// <summary>
        /// Tiền tệ chính
        /// </summary>
        public string CurrencyName { get; set; }
        public Guid? AccountId { get; set; }
        public string AccountEmail { get; set; }
        public string AccountName { get; set; }
        public Guid? PaymentTermId { get; set; }
        public string PaymentTermName { get; set; }
        public Guid? OrganizationId { get; set; }
        public Guid? DeliveryConditionId { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public string? MainService { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? DeliveryDateText { get; set; }
        public bool? IsManufacture { get; set; }
        public bool? IsCustomsAgency { get; set; }
        public bool? IsAgency { get; set; }
        public string? File { get; set; }
        public string? ModuleCode { get; set; }
        public string? OldCustomerCode { get; set; }
        public bool? IsAuto { get; set; }
        public List<GroupEmployeeMappingDto>? Group { get; set; }
        public List<ObjectAddressDto>? ListAddress { get; set; }
        public List<ObjectContactDto>? ListContact { get; set; }
        public List<ObjectBankDto>? ListBank { get; set; }
        public List<ObjectWorkProcessDto>? ListWorkProcess { get; set; }
    }

    public class ObjectAddCommand : ObjectCommand
    {
        public ObjectAddCommand(
            Guid id,
            int? scope,
            int? type,
            bool? isVendor,
            bool? isCustomer,
            bool? isEmployee,
            Guid? accountId,
            string? accountName,
            string code,
            string? shortName,
            string name,
            string? image,
            string? phone,
            string? email,
            string? fax,
            string? country,
            string? province,
            string? district,
            string? ward,
            string? address,
            string? zipCode,
            string? website,
            string? taxCode,
            string? businessSector,
            string? companySize,
            decimal? capital,
            DateTime? establishedDate,
            string? tags,
            int? status,
            Guid? groupVendorId,
            string? groupVendorName,
            Guid? groupEmployeeId,
            string? groupEmployeeName,
            string? groupEmployee,
            string? note,
            int? gender,
            int? year,
            int? month,
            int? day,
            string? idNumber,
            DateTime? dateOfIssuanceId,
            string? placeOfIssuanceId,
            decimal? debt,
            decimal? debtLimit,
            string? currency,
            string? currencyName,
            Guid? paymentTermId,
            string? paymentTermName,
            Guid? organizationId,
            Guid? deliveryConditionId,
            Guid? purchaseEmployeeId,
            string? purchaseEmployeeCode,
            string? purchaseEmployeeName,
            string? mainService,
            DateTime? deliveryDate,
            string? deliveryDateText,
            bool? isManufacture,
            bool? isCustomsAgency,
            bool? isAgency,
            bool? isAuto,
            string? moduleCode,
            string? file,
            string? oldCustomerCode,
            List<GroupEmployeeMappingDto>? group,
            List<ObjectAddressDto>? listAddress,
            List<ObjectContactDto>? listContact,
            List<ObjectBankDto>? listBank,
            List<ObjectWorkProcessDto>? listWorkProcess
            )
        {
            OrganizationId= organizationId;
            PurchaseEmployeeId= purchaseEmployeeId;
            PurchaseEmployeeCode= purchaseEmployeeCode;
            PurchaseEmployeeName= purchaseEmployeeName;
            MainService= mainService;
            DeliveryDate= deliveryDate;
            DeliveryDateText= deliveryDateText;
            DeliveryConditionId= deliveryConditionId;
            Id = id;
            Scope= scope;
            Type = type;
            IsCustomer = isCustomer;
            IsVendor = isVendor;
            IsEmployee = isEmployee;
            AccountId = accountId;
            AccountName = accountName;
            Code = code;
            Image = image;
            ShortName= shortName;
            Name = name;
            Phone = phone;
            Email = email;
            Fax = fax;
            Country = country;
            Province = province;
            District = district;
            Ward = ward;
            Address = address;
            ZipCode = zipCode;
            Website = website;
            TaxCode = taxCode;
            BusinessSector = businessSector;
            CompanySize = companySize;
            Capital = capital;
            EstablishedDate = establishedDate;
            Tags = tags;
            Status = status;
            GroupVendorId = groupVendorId;
            GroupVendorName = groupVendorName;
            GroupEmployeeId = groupEmployeeId;
            GroupEmployeeName = groupEmployeeName;
            GroupEmployee = groupEmployee;
            Note = note;
            Gender = gender;
            Year = year;
            Month = month;
            Day = day;
            IdNumber = idNumber;
            DateOfIssuanceId = dateOfIssuanceId;
            PlaceOfIssuanceId = placeOfIssuanceId;
            Debt = debt;
            DebtLimit = debtLimit;
            CurrencyCode = currency;
            CurrencyName = currencyName;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            Group = group;
            ListAddress = listAddress;
            ListContact = listContact;
            ListBank = listBank;
            ListWorkProcess= listWorkProcess;
            IsCustomsAgency= isCustomsAgency;
            IsManufacture = isManufacture;
            IsAgency = isAgency;
            File=file;
            IsAuto = isAuto;
            ModuleCode = moduleCode;
            OldCustomerCode = oldCustomerCode;
        }
        public bool IsValidObject(IObjectRepository _context)
        {
            ValidationResult = new ObjectAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectEditCommand : ObjectCommand
    {
        public ObjectEditCommand(
            Guid id,
            int? scope,
            int? type,
            bool? isVendor,
            bool? isCustomer,
            bool? isEmployee,
            Guid? accountId,
            string? accountName,
            string code,
            string? shortName,
            string name,
            string? image,
            string? phone,
            string? email,
            string? fax,
            string? country,
            string? province,
            string? district,
            string? ward,
            string? address,
            string? zipCode,
            string? website,
            string? taxCode,
            string? businessSector,
            string? companySize,
            decimal? capital,
            DateTime? establishedDate,
            string? tags,
            int? status,
            Guid? groupVendorId,
            string? groupVendorName,
            Guid? groupEmployeeId,
            string? groupEmployeeName,
            string? groupEmployee,
            string? note,
            int? gender,
            int? year,
            int? month,
            int? day,
            string? idNumber,
            DateTime? dateOfIssuanceId,
            string? placeOfIssuanceId,
            decimal? debt,
            decimal? debtLimit,
            string? currency,
            string? currencyName,
            Guid? paymentTermId,
            string? paymentTermName,
            Guid? organizationId,
            Guid? deliveryConditionId,
            Guid? purchaseEmployeeId,
            string? purchaseEmployeeCode,
            string? purchaseEmployeeName,
            string? mainService,
            DateTime? deliveryDate,
            string? deliveryDateText,
            bool? isManufacture,
            bool? isCustomsAgency,
            bool? isAgency,
            string? file,
            string? oldCustomerCode,
            List<GroupEmployeeMappingDto>? group,
            List<ObjectAddressDto>? listAddress,
            List<ObjectContactDto>? listContact,
            List<ObjectBankDto>? listBank,
            List<ObjectWorkProcessDto>? listWorkProcess)
        {
            OrganizationId= organizationId;
            PurchaseEmployeeId= purchaseEmployeeId;
            PurchaseEmployeeCode= purchaseEmployeeCode;
            PurchaseEmployeeName= purchaseEmployeeName;
            MainService= mainService;
            DeliveryDate= deliveryDate;
            DeliveryDateText= deliveryDateText;
            DeliveryConditionId= deliveryConditionId;
            Id = id;
            Scope= scope;
            Type = type;
            IsCustomer = isCustomer;
            IsVendor = isVendor;
            IsEmployee = isEmployee;
            AccountId = accountId;
            AccountName = accountName;
            Code = code;
            Image = image;
            ShortName= shortName;
            Name = name;
            Phone = phone;
            Email = email;
            Fax = fax;
            Country = country;
            Province = province;
            District = district;
            Ward = ward;
            Address = address;
            ZipCode = zipCode;
            Website = website;
            TaxCode = taxCode;
            BusinessSector = businessSector;
            CompanySize = companySize;
            Capital = capital;
            EstablishedDate = establishedDate;
            Tags = tags;
            Status = status;
            GroupVendorId = groupVendorId;
            GroupVendorName = groupVendorName;
            GroupEmployeeId = groupEmployeeId;
            GroupEmployeeName = groupEmployeeName;
            GroupEmployee = groupEmployee;
            Note = note;
            Gender = gender;
            Year = year;
            Month = month;
            Day = day;
            IdNumber = idNumber;
            DateOfIssuanceId = dateOfIssuanceId;
            PlaceOfIssuanceId = placeOfIssuanceId;
            Debt = debt;
            DebtLimit = debtLimit;
            CurrencyCode = currency;
            CurrencyName = currencyName;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            Group = group;
            ListAddress = listAddress;
            ListContact = listContact;
            ListBank = listBank;
            ListWorkProcess= listWorkProcess;
            IsManufacture = isManufacture;
            IsCustomsAgency= isCustomsAgency;
            IsAgency = isAgency;
            File=file;
            OldCustomerCode = oldCustomerCode;
        }
        public bool IsValidObject(IObjectRepository _context)
        {
            ValidationResult = new ObjectEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectDeleteCommand : ObjectCommand
    {
        public ObjectDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidObject(IObjectRepository _context)
        {
            ValidationResult = new ObjectDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class AddObjectManyCommand : Command
    {
        public List<ObjectDto> Object { get; set; }
        public AddObjectManyCommand(
            List<ObjectDto> item)
        {
            Object = item;
        }
    }
}
