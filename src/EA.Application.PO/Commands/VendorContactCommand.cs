using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class VendorContactCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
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
        public int? DisplayOrder { get; set; }
    }

    public class VendorContactAddCommand : VendorContactCommand
    {
        public VendorContactAddCommand(
            Guid id,
            Guid? vendorId,
            Guid? employeeId,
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
            VendorId = vendorId;
            EmployeeId = employeeId;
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
            DisplayOrder = displayOrder;
        }
        public bool IsValidVendor(IVendorContactRepository _context)
        {
            ValidationResult = new VendorContactAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorContactEditCommand : VendorContactCommand
    {
        public VendorContactEditCommand(
            Guid id,
            Guid? vendorId,
            Guid? employeeId,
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
            VendorId = vendorId;
            EmployeeId = employeeId;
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
            DisplayOrder = displayOrder;
        }
        public bool IsValidVendor(IVendorContactRepository _context)
        {
            ValidationResult = new VendorContactEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorContactDeleteCommand : VendorContactCommand
    {
        public VendorContactDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidVendor(IVendorContactRepository _context)
        {
            ValidationResult = new VendorContactDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
