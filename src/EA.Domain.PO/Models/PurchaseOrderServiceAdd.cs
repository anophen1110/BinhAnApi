#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PurchaseOrderServiceAdd : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Guid? ServiceAddId { get; set; }
        public string? ServiceAddName { get; set; }
        public decimal? Price { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? CreatedByName { get; set; }

        public virtual PurchaseOrder? PurchaseOrder { get; set; }
        public virtual ServiceAdd? ServiceAdd { get; set; }
    }
}
