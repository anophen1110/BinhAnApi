#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class RptTongHopDNTUTheoDonHang : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public string? RequestCode { get; set; }
        public Guid? RequestId { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public decimal? OrderAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? ReturnAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? RemainingAmount { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}
