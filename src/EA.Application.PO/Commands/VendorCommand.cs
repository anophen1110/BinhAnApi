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
    public class VendorCommand : Command
    {

        public Guid Id { get; set; }
        public int? Type { get; set; }
        public bool? IsCustomer { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Image { get; set; }
        public string? Email { get; set; }
        public string? Fax { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        /// <summary>
        /// Mã bưu chính
        /// </summary>
        public string? ZipCode { get; set; }
        public string? Website { get; set; }
        public string? TaxCode { get; set; }
        public string? BusinessSector { get; set; }
        public string? CompanySize { get; set; }
        public decimal? Capital { get; set; }
        /// <summary>
        /// Ngày thành lập. Chỉ hiển thị khi Type = 1
        /// </summary>
        public DateTime? EstablishedDate { get; set; }
        public string? Tags { get; set; }
        /// <summary>
        /// Trạng thái: 1-Sử dụng, 0-Không sử dụng
        /// </summary>
        public int? Status { get; set; }
        public Guid? GroupVendorId { get; set; }
        public string? GroupVendorName { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string? GroupEmployeeName { get; set; }
        public string? Note { get; set; }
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
        public string? IdNumber { get; set; }
        /// <summary>
        /// Ngày cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public DateTime? DateOfIssuanceId { get; set; }
        /// <summary>
        /// Nơi cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public string? PlaceOfIssuanceId { get; set; }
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
        public string? CurrencyCode { get; set; }
        /// <summary>
        /// Tiền tệ chính
        /// </summary>
        public string? CurrencyName { get; set; }
        public Guid? PaymentTermId { get; set; }
        public string? PaymentTermName { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public List<VendorAddressDto>? ListAddress { get; set; }
        public List<VendorContactDto>? ListContact { get; set; }
        public List<VendorBankDto>? ListBank { get; set; }
        public List<DeleteByIdDto>? ListDeleteAddress { get; set; }
        public List<DeleteByIdDto>? ListDeleteContactInfo { get; set; }
        public List<DeleteByIdDto>? ListDeleteBank{ get; set; }

    }

    public class VendorAddCommand : VendorCommand
    {
        public VendorAddCommand(
            Guid id,
            int? type,
            bool? isCustomer,
            string code,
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
            List<VendorAddressDto>? listAddress,
            List<VendorContactDto>? ListContact,
            List<VendorBankDto>? listBank
            )
        {
            Id = id;
            Type= type;
            IsCustomer = isCustomer;  
            Code= code;
            Image= image;
            Name = name;
            Phone = phone;    
            Email= email;
            Fax= fax;
            Country = country;
            Province= province;
            District= district;
            Ward= ward;
            Address = address;
            ZipCode=zipCode;
            Website= website;
            TaxCode=taxCode;
            BusinessSector= businessSector;
            CompanySize=companySize;
            Capital = capital;
            EstablishedDate= establishedDate;
            Tags= tags;
            Status= status;
            GroupVendorId= groupVendorId;
            GroupVendorName= groupVendorName;
            GroupEmployeeId= groupEmployeeId;
            GroupEmployeeName= groupEmployeeName;
            Note= note;
            Gender=gender;
            Year= year;
            Month= month;
            Day= day;
            IdNumber= idNumber;
            DateOfIssuanceId= dateOfIssuanceId;
            PlaceOfIssuanceId = placeOfIssuanceId;    
            Debt= debt;
            DebtLimit = debtLimit;
            CurrencyCode= currency;
            CurrencyName= currencyName;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            ListAddress = listAddress;
            ListContact = ListContact;
            ListBank = listBank;
        }
        public bool IsValidVendor(IVendorRepository _context)
        {
            ValidationResult = new VendorAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorEditCommand : VendorCommand
    {
        public VendorEditCommand(
            Guid id,
            int? type,
            bool? isCustomer,
            string code,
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
            List<VendorAddressDto>? listAddress,
            List<VendorContactDto>? ListContact,
            List<VendorBankDto>? listBank,
            List<DeleteByIdDto>? listDeleteAddress,
            List<DeleteByIdDto>? listDeleteContactInfo,
            List<DeleteByIdDto>? listDeleteBank)
        {
            Id = id;
            Type= type;
            IsCustomer = isCustomer;  
            Code= code;
            Image = image;
            Name = name;
            Phone = phone;    
            Email= email;
            Fax= fax;
            Country = country;
            Province= province;
            District= district;
            Ward= ward;
            Address = address;
            ZipCode=zipCode;
            Website= website;
            TaxCode=taxCode;
            BusinessSector= businessSector;
            CompanySize=companySize;
            Capital = capital;
            EstablishedDate= establishedDate;
            Tags= tags;
            Status= status;
            GroupVendorId= groupVendorId;
            GroupVendorName= groupVendorName;
            GroupEmployeeId= groupEmployeeId;
            GroupEmployeeName= groupEmployeeName;
            Note= note;
            Gender=gender;
            Year= year;
            Month= month;
            Day= day;
            IdNumber= idNumber;
            DateOfIssuanceId= dateOfIssuanceId;
            PlaceOfIssuanceId = placeOfIssuanceId;    
            Debt= debt;
            DebtLimit = debtLimit;
            CurrencyCode= currency;
            CurrencyName= currencyName;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            ListAddress = listAddress;
            ListContact = ListContact;
            ListBank = listBank;
            ListDeleteAddress = listDeleteAddress;
            ListDeleteContactInfo = listDeleteContactInfo;
            ListDeleteBank = listDeleteBank;
        }
        public bool IsValidVendor(IVendorRepository _context)
        {
            ValidationResult = new VendorEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorDeleteCommand : VendorCommand
    {
        public VendorDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidVendor(IVendorRepository _context)
        {
            ValidationResult = new VendorDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class AddVendorManyCommand : Command
    {
        public List<VendorDto> Vendor { get; set; }
        public List<VendorAddressDto> ListAddress { get; set; } 
        public List<VendorContactDto> ListContact { get; set; }
        public List<VendorBankDto> ListBank { get; set; }
        public AddVendorManyCommand(
            List<VendorDto> vendor,
            List<VendorAddressDto> vendorAdress,
            List<VendorContactDto> listContact,
            List<VendorBankDto> listBank)
        {
            Vendor = vendor;
            ListAddress = vendorAdress;
            ListContact = listContact;
            ListBank = listBank;
        }
    }
}
