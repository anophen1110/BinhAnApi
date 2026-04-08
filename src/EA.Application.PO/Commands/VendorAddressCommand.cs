using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class VendorAddressCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ZipCode { get; set; }
        public bool? BillingDefault { get; set; }
        public bool? ShippingDefault { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
    }

    public class VendorAddressAddCommand : VendorAddressCommand
    {
        public VendorAddressAddCommand(
            Guid id,
            Guid? vendorId,
            Guid? employeeId,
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
            VendorId = vendorId;
            EmployeeId = employeeId;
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
            DisplayOrder = displayOrder;
        }
        public bool IsValidVendor(IVendorAddressRepository _context)
        {
            ValidationResult = new VendorAddressAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorAddressEditCommand : VendorAddressCommand
    {
        public VendorAddressEditCommand(
            Guid id,
            Guid? vendorId,
            Guid? employeeId,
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
            VendorId = vendorId;
            EmployeeId = employeeId;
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
            DisplayOrder = displayOrder;
        }
        public bool IsValidVendor(IVendorAddressRepository _context)
        {
            ValidationResult = new VendorAddressEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class VendorAddressDeleteCommand : VendorAddressCommand
    {
        public VendorAddressDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidVendor(IVendorAddressRepository _context)
        {
            ValidationResult = new VendorAddressDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
