using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace EA.Application.PO.Commands
{
    public class CriteriaGroupCommand : Command
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public string? Description { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class AddCriteriaGroupCommand : CriteriaGroupCommand
    {
        public AddCriteriaGroupCommand(Guid id, string? code, string? name, int? status, int? sortOrder, string? description, Guid? createdBy, string? createdByName, DateTime? createdDate)
        {
            Id = id;
            Code = code;
            Name = name;
            Status = status;
            Description = description;
            SortOrder = sortOrder;
            CreatedBy = createdBy;
            CreatedByName = createdByName;
            CreatedDate = createdDate;
        }

        public bool IsValid()
        {
            ValidationResult = new AddCriteriaGroupValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EditCriteriaGroupCommand : CriteriaGroupCommand
    {
        public EditCriteriaGroupCommand(
            Guid id,
            string? code, 
            string? name,
            string? description,
            int? status, 
            int? sortOrder,
            Guid? updatedBy,
            string? updatedByName, 
            DateTime? updatedDate)
        {
            Id = id;
            Code = code;
            Name = name;
            Status = status;
            Description = description;
            SortOrder = sortOrder;
            UpdatedBy = updatedBy;
            UpdatedByName = updatedByName;
            UpdatedDate = updatedDate;
        }

        public bool IsValid()
        {
            ValidationResult = new EditCriteriaGroupValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
    
    public class DeleteCriteriaGroupCommand : CriteriaGroupCommand
    {
        public Guid Id { get; set; }

        public DeleteCriteriaGroupCommand(Guid id)
        {
            Id = id;
        }

        public bool IsValid()
        {
            ValidationResult = new DeleteCriteriaGroupValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
