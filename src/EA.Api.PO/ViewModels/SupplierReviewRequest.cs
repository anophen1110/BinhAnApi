using EA.Application.PO.DTOs;

namespace EA.Api.PO.ViewModels
{
    public class SupplierReviewRequest
    {
        public Guid? OrganizationId { get; set; }
        public string? Name { get; set; } = null!;
        public int? EvaluationsType { get; set; }
        public int? Status { get; set; }
        public string? Month { get; set; }
        public string? Quarterly { get; set; }
        public string? Year { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Description { get; set; }
        public Guid? ObjectId { get; set; }
        public string? ObjectCode { get; set; }
        public string? ObjectName { get; set; }
        public decimal? TotalMark { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public List<FileRequest>? Files { get; set; }
        public IEnumerable<SupplierReviewDetailRequest>? Detail { get; set; }
        public IEnumerable<Guid>? Deletes { get; set; }
        public Boolean? IsUploadFile { get; set; }
    }

    public class SupplierReviewDetailRequest
    {
        public Guid? Id { get; set; }
        public string? Code { get; set; } = null!;
        public string? Name { get; set; } = null!;
        public string? TaxCode { get; set; }
        public string? Email { get; set; }
        public decimal? TotalPoint { get; set; }
        public decimal? TotalPointMax { get; set; }
        public int? EvalueteConnet { get; set; }
        public string? Description { get; set; }
        public Guid? TargetSetupId { get; set; }
        public string? TargetSetupCode { get; set; }
        public string? TargetSetupName { get; set; }

        public IEnumerable<TargetSetupEvalueteItemRequest>? DataEvaluete { get; set; }

    }

    public class TargetSetupEvalueteItemRequest
    {
        public Guid? Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public IEnumerable<SupplierReviewDetailChiRequest>? items { get; set; }
    }
    public class SupplierReviewDetailChiRequest
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? TaxCode { get; set; }
        public string? Email { get; set; }
        public decimal? TotalPoint { get; set; }
        public decimal? TotalPointMax { get; set; }
        public int? EvalueteConnet { get; set; }
        public string? Description { get; set; }
        public IEnumerable<TargetSetupRequest>? Children { get; set; }
    }
}
