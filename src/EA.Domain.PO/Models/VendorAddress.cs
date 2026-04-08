#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Địa chỉ
    /// </summary>
    public partial class VendorAddress : Entity, IAggregateRoot
    {
        public VendorAddress()
        {
            ReturnOrders = new HashSet<ReturnOrder>();
            PaymentRequests = new HashSet<PaymentRequest>();
            PurchaseDiscounts = new HashSet<PurchaseDiscount>();
        }

        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        /// <summary>
        /// Loại địa chỉ: 0--Đ/C giao hàng, 1--Đ/C xuất hóa đơn
        /// </summary>
        public int? Type { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ZipCode { get; set; }
        /// <summary>
        /// Địa chỉ xuất hóa đơn mặc định
        /// </summary>
        public bool? BillingDefault { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng mặc định
        /// </summary>
        public bool? ShippingDefault { get; set; }
        public string Note { get; set; }
        /// <summary>
        /// Trạng thái: 0-Không sử dụng, 1-Sử dụng
        /// </summary>
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }

        public virtual Employee Employee { get; set; }
        public virtual Vendor Vendor { get; set; }
        public virtual ICollection<ReturnOrder> ReturnOrders { get; set; }
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; }
        public virtual ICollection<PurchaseDiscount> PurchaseDiscounts { get; set; }
    }
}
