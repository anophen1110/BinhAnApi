using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using MassTransit.Internals.GraphValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PaymentTermCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? Day { get; set; }
        public decimal? Value { get; set; }
        public decimal? Percent { get; set; }
        public int? Status { get; set; }
    }

    public class AddPaymentTermCommand : PaymentTermCommand
    {
        public AddPaymentTermCommand(
            Guid id,
            Guid? organizationId,
            string code,
            string name,
            string description,
            int? day,
            decimal? value,
            decimal? percent,
            int? status)
        {
            Id = id;
            OrganizationId= organizationId;
            Code = code;
            Name = name;
            Description = description;
            Day = day;
            Value = value;
            Percent = percent;
            Status = status;
        }

        public bool IsValid(IPaymentTermRepository _context)
        {
            ValidationResult = new AddPaymentTermValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EditPaymentTermCommand : PaymentTermCommand
    {
        public EditPaymentTermCommand(
            Guid id,
            Guid? organizationId,
            string code,
            string name,
            string description,
            int? day,
            decimal? value,
            decimal? percent,
            int? status)
        {
            Id = id;
            OrganizationId= organizationId;
            Code = code;
            Name = name;
            Description = description;
            Day = day;
            Value = value;
            Percent = percent;
            Status = status;
        }

        public bool IsValid(IPaymentTermRepository _context)
        {
            ValidationResult = new EditPaymentTermValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class DeletePaymentTermCommand : PaymentTermCommand
    {
        public DeletePaymentTermCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IPaymentTermRepository _context)
        {
            ValidationResult = new DetelePaymentTermValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
