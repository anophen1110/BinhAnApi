using Consul;
using EA.Application.PO.Commands.Validations;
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
    public class GroupVendorCommand : Command
    {

        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public Guid? OrganizationId { get; set; }
    }

    public class GroupVendorAddCommand : GroupVendorCommand
    {
        public GroupVendorAddCommand(
            Guid id,
            string code,
            string name,
            string? description,
            int? status,
            Guid? organizationId)
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            OrganizationId = organizationId;
        }
        public bool IsValidGroupVendor(IGroupVendorRepository _context)
        {
            ValidationResult = new GroupVendorAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class GroupVendorEditCommand : GroupVendorCommand
    {
        public GroupVendorEditCommand(
            Guid id,
            string code,
            string name,
            string? description,
            int? status,
            Guid? organizationId)
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            OrganizationId = organizationId;
        }
        public bool IsValidGroupVendor(IGroupVendorRepository _context)
        {
            ValidationResult = new GroupVendorEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class GroupVendorDeleteCommand : GroupVendorCommand
    {
        public GroupVendorDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidGroupVendor(IGroupVendorRepository _context)
        {
            ValidationResult = new GroupVendorDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
