using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;
using System.Collections.Generic;

namespace EA.Application.PO.Commands
{
    public class TargetSetupCommand : Command
    {
        /*public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Formula { get; set; }
        public int? Status { get; set; }
        public Guid? ParentId { get; set; }
        public int? MethodEvaluete { get; set; }
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public decimal? MaximumScore { get; set; }
        public decimal? PassingScore { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }*/
        public IEnumerable<TargetSetupDto>? Detail { get; set; }
    }

    public class AddTargetSetupCommand : TargetSetupCommand
    {
        public AddTargetSetupCommand(IEnumerable<TargetSetupDto>? detail)
        {
            Detail = detail;
        }

        public bool IsValid(ITargetSetupRepository repository)
        {
            ValidationResult = new AddTargetSetupValidation(repository).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EditTargetSetupCommand : TargetSetupCommand
    {
        public IEnumerable<Guid>? Deletes { get; set; }

        public EditTargetSetupCommand(IEnumerable<TargetSetupDto>? detail, IEnumerable<Guid>? deletes)
        {
            Detail = detail;
            Deletes = deletes;
        }

        public bool IsValid(ITargetSetupRepository repository)
        {
            ValidationResult = new EditTargetSetupValidation(repository).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class TargetSetupSortCommand : TargetSetupCommand
    {
        public IEnumerable<TargetSetupSortDto> List { get; set; }

        public TargetSetupSortCommand(IEnumerable<TargetSetupSortDto> list)
        {
            List = list;
        }

        public bool IsValid()
        {
            ValidationResult = new TargetSetupSortValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
    
    public class DeleteTargetSetupCommand : TargetSetupCommand
    {
        public IEnumerable<Guid> Id { get; set; }

        public DeleteTargetSetupCommand(IEnumerable<Guid> id)
        {
            Id = id;
        }

        public bool IsValid(ITargetSetupRepository _context)
        {
            ValidationResult = new DeleteTargetSetupValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
