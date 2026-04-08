using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class ObjectContactCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? ObjectId { get; set; }
        public int? Gender { get; set; }
        public string? Facebook { get; set; }
        public string? Tags { get; set; }
        public string? Address { get; set; }
        public string? Name { get; set; }
        public string? JobTitle { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public List<ObjectContactDto> ListContact { get; set; } = new List<ObjectContactDto>();
    }

    public class ObjectContactAddCommand : ObjectContactCommand
    {
        public ObjectContactAddCommand(
            Guid id,
            Guid? objectId,
            int? gender,
            string? facebook,
            string? tags,
            string? address,
            string? name,
            string? jobTitle,
            string? email,
            string? phone,
            string? note,
            int? status,
            int? displayOrder
            )
        {
            Id = id;
            ObjectId = objectId;
            Gender = gender;
            Facebook= facebook;
            Tags= tags;
            Address = address;
            Name= name;
            JobTitle = jobTitle;    
            Email = email;
            Phone = phone;
            Note = note;
            Status = status;
            SortOrder = displayOrder;
        }
        public bool IsValidObject(IObjectContactRepository _context)
        {
            ValidationResult = new ObjectContactAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectContactEditCommand : ObjectContactCommand
    {
        public ObjectContactEditCommand(
            Guid id,
            Guid? objectId,
            int? gender,
            string? facebook,
            string? tags,
            string? address,
            string? name,
            string? jobTitle,
            string? email,
            string? phone,
            string? note,
            int? status,
            int? displayOrder
            )
        {
            Id = id;
            ObjectId = objectId;
            Gender = gender;
            Facebook= facebook;
            Tags= tags;
            Address = address;
            Name= name;
            JobTitle = jobTitle;
            Email = email;
            Phone = phone;
            Note = note;
            Status = status;
            SortOrder = displayOrder;
        }
        public bool IsValidObject(IObjectContactRepository _context)
        {
            ValidationResult = new ObjectContactEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectContactDeleteCommand : ObjectContactCommand
    {
        public ObjectContactDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidObject(IObjectContactRepository _context)
        {
            ValidationResult = new ObjectContactDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class EditMultObjectContactCommand : ObjectContactCommand
    {
        public EditMultObjectContactCommand(Guid objectId, List<ObjectContactDto> listContact)
        {
            ObjectId = objectId;
            ListContact = listContact;
        }
    }
}
