#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PaymentPlan : Entity, IAggregateRoot
    {
        public Guid PurchaseOrderId { get; set; }
        public DateTime? Date { get; set; }
        public int? TypePayment { get; set; }
        public int? DisplayOrder { get; set; }
        public decimal? Percent { get; set; }
        public decimal? Amount { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public virtual PurchaseOrder? PurchaseOrder { get; set; }
    }
}
