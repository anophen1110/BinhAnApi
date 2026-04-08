using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    public class CatalogCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public Guid? DriverId { get; set; }
        public string? DriverCode { get; set; }
        public string? DriverName { get; set; }
        public int? Status { get; set; }
        public int? Type { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? CheckBoxA { get; set; }
        public bool? CheckBoxB { get; set; }
    }

    public class CatalogAddCommand : CatalogCommand
    {
        public CatalogAddCommand(Guid id, Guid? organizationId, string code, string? name, int? status, string? description, int? type,
            bool? checkBoxA,
            bool? checkBoxB)
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            Name = name;
            Description = description;
            Status= status;
            Type = type;
            CheckBoxA = checkBoxA;
            CheckBoxB = checkBoxB;
        }
        public bool IsValid(ICatalogRepository _context)
        {
            ValidationResult = new CatalogAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class CatalogEditCommand : CatalogCommand
    {
        public CatalogEditCommand(Guid id, Guid? organizationId, string code, string name, int? status, string? decscription, int? type,
            bool? checkBoxA,
            bool? checkBoxB)
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            Name = name;
            Description = decscription;
            Status= status;
            Status= status;
            Type = type;
            CheckBoxB = checkBoxB;
        }
        public bool IsValid(ICatalogRepository _context)
        {
            ValidationResult = new CatalogEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class CatalogDeleteCommand : CatalogCommand
    {
        public CatalogDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(ICatalogRepository _context)
        {
            ValidationResult = new CatalogDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
