#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh mục phương thức thanh toán
    /// </summary>
    public partial class PaymentMethod : Entity, IAggregateRoot
    {
        public PaymentMethod()
        {
            PurchaseContracts = new HashSet<PurchaseContract>();
            PurchaseOrders = new HashSet<PurchaseOrder>();
            PaymentRequests = new HashSet<PaymentRequest>();
            AdvanceRequests = new HashSet<AdvanceRequest>();
        }

        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        /// <summary>
        /// Trạng thái: 1-Sử dụng, 0-Không sử dụng
        /// </summary>
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; }
        public virtual ICollection<PurchaseContract> PurchaseContracts { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual ICollection<AdvanceRequest> AdvanceRequests { get; set; }
    }
}
