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
    public class ReasonImportCommand : Command
    {

        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }

    public class ReasonImportAddCommand : ReasonImportCommand
    {
        public ReasonImportAddCommand(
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
        public bool IsValidReasonImport(IReasonImportRepository _context)
        {
            ValidationResult = new ReasonImportAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReasonImportEditCommand : ReasonImportCommand
    {
        public ReasonImportEditCommand(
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
        public bool IsValidReasonImport(IReasonImportRepository _context)
        {
            ValidationResult = new ReasonImportEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReasonImportDeleteCommand : ReasonImportCommand
    {
        public ReasonImportDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidReasonImport(IReasonImportRepository _context)
        {
            ValidationResult = new ReasonImportDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
