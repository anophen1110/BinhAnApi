using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public class SupplierReviewsDetail : Entity, IAggregateRoot
    {
        public string? Code { get; set; } = null!;
        public string? Name { get; set; } = null!;
        public string? TaxCode { get; set; }
        public string? Email { get; set; }
        public decimal? TotalPoint { get; set; }
        public decimal? TotalPointMax { get; set; }
        public int? EvalueteConnet { get; set; }
        public string? Description { get; set; }
        public string? DataEvaluete { get; set; }
        public Guid? SupplierReviewsId { get; set; }
        public Guid? TargetSetupId { get; set; }
        public string? TargetSetupCode { get; set; }
        public string? TargetSetupName { get; set; }

        public virtual SupplierReview? SupplierReviews { get; set; }
    }
}
