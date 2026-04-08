using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class ObjectBankCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? ObjectId { get; set; }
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
        public List<ObjectBankDto> ListBank { get; set; } = new List<ObjectBankDto> { };
    }

    public class ObjectBankAddCommand : ObjectBankCommand
    {
        public ObjectBankAddCommand(
            Guid id,
            Guid? objectId,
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
            ObjectId = objectId;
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
        public bool IsValidObject(IObjectBankRepository _context)
        {
            ValidationResult = new ObjectBankAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectBankEditCommand : ObjectBankCommand
    {
        public ObjectBankEditCommand(
            Guid id,
            Guid? objectId,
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
            ObjectId = objectId;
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
        public bool IsValidObject(IObjectBankRepository _context)
        {
            ValidationResult = new ObjectBankEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectBankDeleteCommand : ObjectBankCommand
    {
        public ObjectBankDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidObject(IObjectBankRepository _context)
        {
            ValidationResult = new ObjectBankDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class EditMultObjectBankCommand : ObjectBankCommand
    {
        public EditMultObjectBankCommand(Guid objectId, List<ObjectBankDto> listBank)
        {
            ObjectId = objectId;
            ListBank = listBank;
        }
    }
}
