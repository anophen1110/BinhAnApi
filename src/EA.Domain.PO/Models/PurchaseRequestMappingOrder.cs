#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PurchaseRequestMappingOrder : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public Guid? PurchaseRequestDetailId { get; set; }
        public Guid? PurchaseRequestDetailIdOrigin { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? PurchaseProductId { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual PurchaseProduct? PurchaseProduct { get; set; }
        public virtual PurchaseRequestDetail? PurchaseRequestDetail { get; set; }
    }
}
