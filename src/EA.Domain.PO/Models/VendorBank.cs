#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Thông tin liên hệ doanh nghiệp
    /// </summary>
    public partial class VendorBank : Entity, IAggregateRoot
    {
        public VendorBank()
        {
            PaymentRequests = new HashSet<PaymentRequest>();
            AdvanceRequests = new HashSet<AdvanceRequest>();
        }

        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? BankId { get; set; }
        public string? BankShortName { get; set; }
        public string? BankName { get; set; }
        public string? BankCode { get; set; }
        public string? BankBranch { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }
        public bool? IsDefault { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual Employee Employee { get; set; }
        public virtual Vendor Vendor { get; set; }
        public virtual Bank Bank { get; set; } 
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; }
        public virtual ICollection<AdvanceRequest> AdvanceRequests { get; set; } 
    }
}
