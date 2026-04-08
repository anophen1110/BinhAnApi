using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;
using System.Collections.Generic;

namespace EA.Application.PO.Commands
{
    public class SupplierReviewCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Name { get; set; } = null!;
        public int? EvaluationsType { get; set; }
        public int? Status { get; set; }
        public string? Month { get; set; }
        public string? Quarterly { get; set; }
        public string? Year { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Description { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? File { get; set; }
        public Guid? ObjectId { get; set; }
        public string? ObjectCode { get; set; }
        public string? ObjectName { get; set; }
        public decimal? TotalMark { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public IEnumerable<SupplierReviewDetailDto>? Detail { get; set; }
        public IEnumerable<Guid>? Deletes { get; set; }
    }
    public class SupplierReviewUploadFileCommand : SupplierReviewCommand
    {
        public SupplierReviewUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
    }
    public class AddSupplierReviewCommand : SupplierReviewCommand
    {

        public AddSupplierReviewCommand(
            Guid id, 
            Guid? organizationId, 
            string name,
            int? evaluationsType, 
            int? status, 
            string? month, 
            string? quarterly, 
            string? year,
            DateTime? startDate, 
            DateTime? endDate,
            string? description,
            Guid? createdBy, 
            string? createdByName, 
            DateTime? createdDate,
            string? file,
            Guid? objectId,
            string? objectCode,
            string? objectName,
            decimal? totalMark,
            string? textField1,
            string? textField2,
            string? textField3,
            string? textField4,
            string? textField5,
        IEnumerable<SupplierReviewDetailDto>? detail
            )
        {
            Id = id;
            OrganizationId = organizationId;
            Name = name;
            EvaluationsType = evaluationsType;
            Status = status;
            Month = month;
            Quarterly = quarterly;
            Year = year;
            StartDate = startDate;
            EndDate = endDate;
            Description = description;
            CreatedBy = createdBy;
            CreatedByName = createdByName;
            CreatedDate = createdDate;
            Detail = detail;
            File= file;
            ObjectId = objectId;
            ObjectCode = objectCode;
            ObjectName= objectName;
            TotalMark = totalMark;
            TextField1 = textField1;
            TextField2 = textField2;
            TextField3 = textField3;
            TextField4 = textField4;
            TextField5 = textField5;
        }
        public bool IsValid()
        {
            ValidationResult = new AddSupplierReviewValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class EditSupplierReviewCommand : SupplierReviewCommand
    {
        public EditSupplierReviewCommand(
             Guid id,
            Guid? organizationId,
            string name,
            int? evaluationsType,
            int? status, 
            string? month, 
            string? quarterly, 
            string? year,
            DateTime? startDate,
            DateTime? endDate,
            string? description,
            Guid? updatedBy, 
            string? updatedByName, 
            DateTime? updatedDate, 
            string? file,
            Guid? objectId,
            string? objectCode,
            string? objectName,
            decimal? totalMark,
            string? textField1,
            string? textField2,
            string? textField3,
            string? textField4,
            string? textField5,
            IEnumerable<SupplierReviewDetailDto>? detail,
            IEnumerable<Guid>? deletes
            )
        {
            Id = id;
            OrganizationId = organizationId;
            Name = name;
            EvaluationsType = evaluationsType;
            Status = status;
            Month = month;
            Quarterly = quarterly;
            Year = year;
            StartDate = startDate;
            EndDate = endDate;
            Description = description;
            UpdatedBy = updatedBy;
            UpdatedByName = updatedByName;
            UpdatedDate = updatedDate;
            File = file;
            Detail = detail;
            Deletes = deletes;
            ObjectId = objectId;
            ObjectCode = objectCode;
            ObjectName= objectName;
            TotalMark = totalMark;
            TextField1 = textField1;
            TextField2 = textField2;
            TextField3 = textField3;
            TextField4 = textField4;
            TextField5 = textField5;
        }
        public bool IsValid()
        {
            ValidationResult = new EditSupplierReviewValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
    
    public class DeleteSupplierReviewCommand : SupplierReviewCommand
    {
        public Guid Id { get; set; }

        public DeleteSupplierReviewCommand(Guid id)
        {
            Id = id;
        }

        public bool IsValid()
        {
            ValidationResult = new DeleteSupplierReviewValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
