using EA.Domain.PO.Models;
using EA.NetDevPack.Domain;

namespace EA.Domain.PO.Models
{
    public class SupplierReview : Entity, IAggregateRoot
    {
        public SupplierReview()
        {
            SupplierReviewsDetails = new HashSet<SupplierReviewsDetail>();
        }
        public Guid? OrganizationId { get; set; }
        public string Name { get; set; } = null!;
        public int? EvaluationsType { get; set; }
        public int? Status { get; set; }
        public string? Month { get; set; }
        /// <summary>
        /// Quý
        /// </summary>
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

        public virtual ICollection<SupplierReviewsDetail> SupplierReviewsDetails { get; set; }
    }
    public class SupplierReviewPaging
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int? EvaluationsType { get; set; }
        public string? EvaluationsTypeString { get; set; }
        public int? Status { get; set; }
        public string? Month { get; set; }
        /// <summary>
        /// Quý
        /// </summary>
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

    }

}
