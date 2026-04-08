#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Employee : Entity, IAggregateRoot
    {
        public Employee()
        {
            VendorAddress = new HashSet<VendorAddress>();
            VendorBank = new HashSet<VendorBank>();
            VendorContact = new HashSet<VendorContact>();
            ReturnOrders = new HashSet<ReturnOrder>();
            PaymentRequests = new HashSet<PaymentRequest>();
            PurchaseRequests = new HashSet<PurchaseRequest>();
            PurchaseDiscounts = new HashSet<PurchaseDiscount>();
            AdvanceRequests = new HashSet<AdvanceRequest>();
            ImportWarehouseReceipts = new HashSet<ImportWarehouseReceipt>();
        }
        public bool? IsVendor { get; set; }
        public string Code { get; set; }
        public Guid? AccountId { get; set; }
        public string? AccountName { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string Address { get; set; }
        /// <summary>
        /// Giới tính. 0-Nam, 1-Nữ, 2-Khác. Chỉ hiện thị khi Type = 0
        /// </summary>
        public int? Gender { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public string TaxCode { get; set; }
        public string GroupEmployee { get; set; }
        public string Description { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }

        public virtual ICollection<ReturnOrder> ReturnOrders { get; set; }
        public virtual ICollection<VendorAddress> VendorAddress { get; set; }
        public virtual ICollection<VendorBank> VendorBank { get; set; }
        public virtual ICollection<VendorContact> VendorContact { get; set; }
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; }
        public virtual ICollection<PurchaseRequest> PurchaseRequests { get; set; }
        public virtual ICollection<PurchaseDiscount> PurchaseDiscounts { get; set; }
        public virtual ICollection<AdvanceRequest> AdvanceRequests { get; set; }
        public virtual ICollection<ImportWarehouseReceipt> ImportWarehouseReceipts { get; set; } 

    }
}
