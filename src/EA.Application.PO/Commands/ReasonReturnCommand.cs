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
    public class ReasonReturnCommand : Command
    {

        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }

    public class ReasonReturnAddCommand : ReasonReturnCommand
    {
        public ReasonReturnAddCommand(
            Guid id,
            string name,
            string? description,
            int? status
            )
        {
            Id = id;
            Name = name;
            Description = description;
            Status = status;
        }
        public bool IsValidReasonReturn(IReasonReturnRepository _context)
        {
            ValidationResult = new ReasonReturnAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReasonReturnEditCommand : ReasonReturnCommand
    {
        public ReasonReturnEditCommand(
            Guid id,
            string name,
            string? description,
            int? status)
        {
            Id = id;
            Name = name;
            Description = description;
            Status = status;
        }
        public bool IsValidReasonReturn(IReasonReturnRepository _context)
        {
            ValidationResult = new ReasonReturnEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReasonReturnDeleteCommand : ReasonReturnCommand
    {
        public ReasonReturnDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidReasonReturn(IReasonReturnRepository _context)
        {
            ValidationResult = new ReasonReturnDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
