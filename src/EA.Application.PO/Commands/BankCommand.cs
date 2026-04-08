using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class BankCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; }
        public string? ShortName { get; set; }
        public string? EnglishName { get; set; }
        public string? Address { get; set; }
        public int DisplayOrder { get; set; }
        public int Status { get; set; }
        public string? Note { get; set; }
        public string? SwiftCode { get; set; }
        public string? Image { get; set; }
    }

    public class AddBankCommand : BankCommand
    {
        public AddBankCommand(Guid id,
                               string code,
                               string? name,
                               string? shortName,
                               string? englishName,
                               string? address,
                               int displayOrder,
                               int status,
                               string? note,
                               string? swiftCode,
                               string? image)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            EnglishName = englishName;
            Address = address;
            DisplayOrder = displayOrder;
            Status = status;
            Note = note;
            SwiftCode = swiftCode;
            Image = image;
        }

        public bool IsValid(IBankRepository repository)
        {
            ValidationResult = new AddBankValidation(repository).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EditBankCommand : BankCommand
    {
        public EditBankCommand(Guid id,
                               string code,
                               string? name,
                               string? shortName,
                               string? englishName,
                               string? address,
                               int displayOrder,
                               int status,
                               string? note,
                               string? swiftCode,
                               string? image)
        {
            Id = id;
            Code = code;
            Name = name;
            ShortName = shortName;
            EnglishName = englishName;
            Address = address;
            DisplayOrder = displayOrder;
            Status = status;
            Note = note;
            SwiftCode = swiftCode;
            Image = image;
        }

        public bool IsValid(IBankRepository repository)
        {
            ValidationResult = new EditBankValidation(repository).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class DeleteBankCommand : BankCommand
    {
        public DeleteBankCommand(Guid id)
        {
            Id = id;
        }

        public bool IsValid(IBankRepository _context)
        {
            ValidationResult = new DeleteBankValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
