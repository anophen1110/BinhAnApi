using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.DTOs
{
    public class SupplierReviewDetailDto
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
        public string? DataEvaluete { get; set; }
        public Guid? SupplierReviewsId { get; set; }
        public Guid? TargetSetupId { get; set; }
        public string? TargetSetupCode { get; set; }
        public string? TargetSetupName { get; set; }

        //public IEnumerable<TargetSetupDto>? Children { get; set; }
        public List<SupplierReviewDetailItemDto>? Items { get; set; }
    }
    public class SupplierReviewDetailDataDto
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
        public Guid? SupplierReviewsId { get; set; }
        public Guid? TargetSetupId { get; set; }
        public string? TargetSetupCode { get; set; }
        public string? TargetSetupName { get; set; }

        public List<SupplierReviewDetailItemDto>? DataEvaluete { get; set; }
    }

    public class SupplierReviewDetailItemDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public IEnumerable<TargetSetupItemDto>? items { get; set; }
    }

}
