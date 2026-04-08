#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Terms : Entity, IAggregateRoot
    {
        public Terms()
        {
            PurchaseContracts = new HashSet<PurchaseContract>();
            PurchaseOrders = new HashSet<PurchaseOrder>();
        }

        //1: Điều khoản hợp đồng. 2: Điều khoản mua hàng
        public Guid? OrganizationId { get; set; }
        public int? Type { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual ICollection<PurchaseContract> PurchaseContracts { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
    }
}
