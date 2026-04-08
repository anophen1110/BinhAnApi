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
    public class PaymentMethodCommand : Command
    {

        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
    }

    public class PaymentMethodAddCommand : PaymentMethodCommand
    {
        public PaymentMethodAddCommand(
            Guid id,
            Guid? organizationId,
            string code,
            string? name,
            string? description,
            int status,
            int displayOrder
            )
        {
            Id = id;
            OrganizationId= organizationId;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            DisplayOrder = displayOrder;
        }
        public bool IsValid(IPaymentMethodRepository _context)
        {
            ValidationResult = new PaymentMethodAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PaymentMethodEditCommand : PaymentMethodCommand
    {
        public PaymentMethodEditCommand(
           Guid id,
            Guid? organizationId,
            string code,
            string? name,
            string? description,
            int status,
            int displayOrder
            )
        {
            Id = id;
            OrganizationId= organizationId;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            DisplayOrder = displayOrder;
        }
        public bool IsValid(IPaymentMethodRepository _context)
        {
            ValidationResult = new PaymentMethodEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class EditPaymentMethodSortCommand : PaymentMethodCommand
    {
        public IEnumerable<PaymentMethodSortDto> List { get; set; }

        public EditPaymentMethodSortCommand(IEnumerable<PaymentMethodSortDto> list)
        {
            List = list;
        }
    }
    public class PaymentMethodDeleteCommand : PaymentMethodCommand
    {
        public PaymentMethodDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IPaymentMethodRepository _context)
        {
            ValidationResult = new PaymentMethodDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
