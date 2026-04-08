using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class EmployeeCommand : Command
    {

        public Guid Id { get; set; }
        public bool? IsVendor { get; set; }
        public string? Code { get; set; }
        public Guid AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public string? Image { get; set; }
        public string? Phone { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        public int? Gender { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public string? TaxCode { get; set; }
        public string? GroupEmployee { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public List<GroupEmployeeMappingDto>? Group { get; set; }
        public List<VendorAddressDto>? ListAddress { get; set; }
        public List<VendorBankDto>? ListBank { get; set; }
        public List<VendorContactDto>? ListContact { get; set; }
    }

    public class EmployeeAddCommand : EmployeeCommand
    {
        public EmployeeAddCommand(
            Guid id,
            bool? isVendor,
            string? code,
            Guid accountId,
            string? accountName,
            string? email,
            string? name,
            string? image,
            string? phone,
            string? country,
            string? province,
            string? district,
            string? ward,
            string? address,
            int? gender,
            int? year,
            int? month,
            int? day,
            string? taxCode,
            string? groupEmployee,
            string? description,
            int? status,
            List<GroupEmployeeMappingDto>? group,
            List<VendorAddressDto>? listAddress,
            List<VendorBankDto>? listBank,
            List<VendorContactDto>? listContact
            )
        {
            Id = id;
            IsVendor = isVendor;
            Code = code;
            AccountId = accountId;
            AccountName = accountName;
            Email = email;
            Name = name;
            Image = image;
            Phone = phone;
            Country = country;
            Province = province;
            District = district;
            Ward = ward;
            Address = address;
            Gender = gender;
            Year = year;
            Month = month;
            Day = day;
            TaxCode = taxCode;
            GroupEmployee = groupEmployee;
            Description = description;
            Status = status;
            Group = group;
            ListAddress = listAddress;
            ListBank = listBank;
            ListContact = listContact;
        }
        public bool IsValid(IEmployeeRepository _context)
        {
            ValidationResult = new EmployeeAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EmployeeEditCommand : EmployeeCommand
    {
        public List<DeleteGroupEmployeeMappingDto>? Delete { get; set; }
        public EmployeeEditCommand(
            Guid id,
            bool? isVendor,
            string? code,
            Guid accountId,
            string? accountName,
            string? email,
            string? name,
            string? image,
            string? phone,
            string? country,
            string? province,
            string? district,
            string? ward,
            string? address,
            int? gender,
            int? year,
            int? month,
            int? day,
            string? taxCode,
            string? groupEmployee,
            string? description,
            int? status,
            List<GroupEmployeeMappingDto>? group,
            List<DeleteGroupEmployeeMappingDto>? delete,
            List<VendorAddressDto>? listAddress,
            List<VendorBankDto>? listBank,
            List<VendorContactDto>? listContact
            )
        {
            Id = id;
            IsVendor = isVendor;
            Code = code;
            AccountId = accountId;
            AccountName = accountName;
            Email = email;
            Name = name;
            Image = image;
            Phone = phone;
            Country = country;
            Province = province;
            District = district;
            Ward = ward;
            Address = address;
            Gender = gender;
            Year = year;
            Month = month;
            Day = day;
            TaxCode = taxCode;
            GroupEmployee = groupEmployee;
            Description = description;
            Status = status;
            Group = group;
            Delete = delete;
            ListAddress = listAddress;
            ListBank = listBank;
            ListContact = listContact;
        }
        public bool IsValid(IEmployeeRepository _context)
        {
            ValidationResult = new EmployeeEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EmployeeDeleteCommand : EmployeeCommand
    {
        public EmployeeDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IEmployeeRepository _context)
        {
            ValidationResult = new EmployeeDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
