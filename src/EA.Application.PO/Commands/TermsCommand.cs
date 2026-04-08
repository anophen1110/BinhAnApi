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
    public class TermsCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? Type { get; set; }
    }

    public class TermsAddCommand : TermsCommand
    {
        public TermsAddCommand(
            Guid id,
            Guid? organizationId,
            string code,
            string name,
            string? description,
            int? status,
            int? type
            )
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            Type = type;
        }
        public bool IsValid(ITermsRepository _context)
        {
            ValidationResult = new TermsAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class TermsEditCommand : TermsCommand
    {
        public TermsEditCommand(
            Guid id,
            string code,
            string name,
            string? description,
            int? status,
            int? type)
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            Status = status;
            Type = type;
        }
        public bool IsValid(ITermsRepository _context)
        {
            ValidationResult = new TermsEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class TermsDeleteCommand : TermsCommand
    {
        public TermsDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(ITermsRepository _context)
        {
            ValidationResult = new TermsDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
