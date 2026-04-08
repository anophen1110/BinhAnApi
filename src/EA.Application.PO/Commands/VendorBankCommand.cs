using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class VendorBankCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? BankId { get; set; }
        public string? BankName { get; set; }
        public string? BankShortName { get; set; }
        public string? BankCode { get; set; }
        public string? BankBranch { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }
        public bool? IsDefault { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
    }

    public class VendorBankAddCommand : VendorBankCommand
    {
        public VendorBankAddCommand(
            Guid id,
            Guid? vendorId,
            Guid? employeeId,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? bankshortName,
            string? bankBranch,
            string? accountName,
            string? accountNumber,
            bool? isDefault,
            int? status,
            int? sortOrder
            )
        {
            Id = id;
            VendorId = vendorId;
            EmployeeId = employeeId;
            BankId = bankId;
            BankCode= bankCode;
            BankName = bankName;
            BankShortName = bankshortName;
            BankBranch = bankBranch;
            AccountName = accountName;
            AccountNumber = accountNumber;
            IsDefault = isDefault;
            Status = status;
            SortOrder = sortOrder;
        }
        public bool IsValidVendor(IVendorBankRepository _context)
        {
            ValidationResult = new VendorBankAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorBankEditCommand : VendorBankCommand
    {
        public VendorBankEditCommand(
            Guid id,
            Guid? vendorId,
            Guid? employeeId,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? bankshortName,
            string? bankBranch,
            string? accountName,
            string? accountNumber,
            bool? isDefault,
            int? status,
            int? sortOrder
            )
        {
            Id = id;
            VendorId = vendorId;
            EmployeeId = employeeId;
            BankId = bankId;
            BankCode= bankCode;
            BankName = bankName;
            BankShortName = bankshortName;
            BankBranch = bankBranch;
            AccountName = accountName;
            AccountNumber = accountNumber;
            IsDefault = isDefault;
            Status = status;
            SortOrder = sortOrder;
        }
        public bool IsValidVendor(IVendorBankRepository _context)
        {
            ValidationResult = new VendorBankEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorBankDeleteCommand : VendorBankCommand
    {
        public VendorBankDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidVendor(IVendorBankRepository _context)
        {
            ValidationResult = new VendorBankDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
