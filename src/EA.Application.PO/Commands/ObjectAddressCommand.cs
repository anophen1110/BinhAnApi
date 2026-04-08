using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class ObjectAddressCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? ObjectId { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? BillingDefault { get; set; }
        public bool? ShippingDefault { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public List<ObjectAddressDto> ListAddress { get; set; } = new List<ObjectAddressDto> { };
    }

    public class ObjectAddressAddCommand : ObjectAddressCommand
    {
        public ObjectAddressAddCommand(
            Guid id,
            Guid? objectId,
            string? name,
            string? country,
            string? province,
            string? district,
            string? ward,
            string? address,
            string? email,
            string? phone,
            bool? billingDefault,
            bool? shippingDefault,
            string? note,
            int? status,
            int? displayOrder
            )
        {
            Id = id;
            ObjectId = objectId;
            Name = name;
            Country = country;
            Province = province;
            District = district;
            Ward = ward;
            Address = address;
            Email = email;
            Phone = phone;
            BillingDefault = billingDefault;
            ShippingDefault = shippingDefault;
            Note = note;
            Status = status;
            SortOrder = displayOrder;
        }
        public bool IsValidObject(IObjectAddressRepository _context)
        {
            ValidationResult = new ObjectAddressAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectAddressEditCommand : ObjectAddressCommand
    {
        public ObjectAddressEditCommand(
            Guid id,
            Guid? objectId,
            string? name,
            string? country,
            string? province,
            string? district,
            string? ward,
            string? address,
            string? email,
            string? phone,
            bool? billingDefault,
            bool? shippingDefault,
            string? note,
            int? status,
            int? displayOrder)
        {
            Id = id;
            ObjectId = objectId;
            Name = name;
            Country = country;
            Province = province;
            District = district;
            Ward = ward;
            Address = address;
            Email = email;
            Phone = phone;
            BillingDefault = billingDefault;
            ShippingDefault = shippingDefault;
            Note = note;
            Status = status;
            SortOrder = displayOrder;
        }
        public bool IsValidObject(IObjectAddressRepository _context)
        {
            ValidationResult = new ObjectAddressEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ObjectAddressDeleteCommand : ObjectAddressCommand
    {
        public ObjectAddressDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidObject(IObjectAddressRepository _context)
        {
            ValidationResult = new ObjectAddressDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class EditMultObjectAddressCommand : ObjectAddressCommand
    {
        public EditMultObjectAddressCommand(Guid objectId, List<ObjectAddressDto> listAddress)
        {
            ObjectId = objectId;
            ListAddress = listAddress;
        }
    }
}
