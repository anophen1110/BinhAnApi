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
    public class ContractTypeCommand : Command
    {

        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? CheckBoxA { get; set; }
        public bool? CheckBoxB { get; set; }
        public int? Status { get; set; }
        public Guid? OrganizationId { get; set; }
    }

    public class ContractTypeAddCommand : ContractTypeCommand
    {
        public ContractTypeAddCommand(
            Guid id,
            string code,
            string name,
            string? description,
            bool? checkBoxA,
            bool? checkBoxB,
            int? status,
            Guid? organizationId
            )
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            CheckBoxA = checkBoxA;
            CheckBoxB = checkBoxB;
            Status = status;
            OrganizationId = organizationId;
        }
        public bool IsValid(IContractTypeRepository _context)
        {
            ValidationResult = new ContractTypeAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ContractTypeEditCommand : ContractTypeCommand
    {
        public ContractTypeEditCommand(
            Guid id,
            string code,
            string name,
            string? description,
            bool? checkBoxA,
            bool? checkBoxB,
            int? status,
            Guid? organizationId)
        {
            Id = id;
            Code = code;
            Name = name;
            Description = description;
            CheckBoxA = checkBoxA;
            CheckBoxB = checkBoxB;
            Status = status;
            OrganizationId = organizationId;
        }
        public bool IsValid(IContractTypeRepository _context)
        {
            ValidationResult = new ContractTypeEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ContractTypeDeleteCommand : ContractTypeCommand
    {
        public ContractTypeDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IContractTypeRepository _context)
        {
            ValidationResult = new ContractTypeDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
