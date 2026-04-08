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
    public class ShippingMethodCommand : Command
    {

        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }

    public class ShippingMethodAddCommand : ShippingMethodCommand
    {
        public ShippingMethodAddCommand(
            Guid id,
            Guid? organizationId,
            string code,
            string name,
            string? description,
            int? status
            )
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
        }
        public bool IsValid(IShippingMethodRepository _context)
        {
            ValidationResult = new ShippingMethodAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ShippingMethodEditCommand : ShippingMethodCommand
    {
        public ShippingMethodEditCommand(
            Guid id,
            string code,
            string name,
            string? description,
            int? status)
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
        }
        public bool IsValid(IShippingMethodRepository _context)
        {
            ValidationResult = new ShippingMethodEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ShippingMethodDeleteCommand : ShippingMethodCommand
    {
        public ShippingMethodDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IShippingMethodRepository _context)
        {
            ValidationResult = new ShippingMethodDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
