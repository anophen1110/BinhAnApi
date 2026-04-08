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
    public class PurchaseTypeCommand : Command
    {

        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public int? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
    }

    public class PurchaseTypeAddCommand : PurchaseTypeCommand
    {
        public PurchaseTypeAddCommand(
            Guid id,
            Guid? organizationId,
            string code,
            int? type,
            string? name,
            string? description,
            int status,
            int displayOrder
            )
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            Type = type;
            Name = name;
            Description = description;
            Status = status;
            DisplayOrder = displayOrder;
        }
        public bool IsValid(IPurchaseTypeRepository _context)
        {
            ValidationResult = new PurchaseTypeAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseTypeEditCommand : PurchaseTypeCommand
    {
        public PurchaseTypeEditCommand(
           Guid id,
            string code,
            int? type,
            string? name,
            string? description,
            int status,
            int displayOrder
            )
        {
            Id = id;
            Code = code;
            Type = type;
            Name = name;
            Description = description;
            Status = status;
            DisplayOrder = displayOrder;
        }
        public bool IsValid(IPurchaseTypeRepository _context)
        {
            ValidationResult = new PurchaseTypeEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class EditPurchaseTypeSortCommand : PurchaseTypeCommand
    {
        public IEnumerable<PurchaseTypeSortDto> List { get; set; }

        public EditPurchaseTypeSortCommand(IEnumerable<PurchaseTypeSortDto> list)
        {
            List = list;
        }
    }
    public class PurchaseTypeDeleteCommand : PurchaseTypeCommand
    {
        public PurchaseTypeDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IPurchaseTypeRepository _context)
        {
            ValidationResult = new PurchaseTypeDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
