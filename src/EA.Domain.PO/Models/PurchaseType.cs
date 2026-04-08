#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PurchaseType : Entity, IAggregateRoot
    {
        public PurchaseType()
        {
            PurchaseOrders = new HashSet<PurchaseOrder>();

            PurchaseRequests = new HashSet<PurchaseRequest>();
        }

        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public int? Type { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual ICollection<PurchaseRequest> PurchaseRequests { get; set; }
    }
}
