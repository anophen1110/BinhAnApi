#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PaymentTerm : Entity, IAggregateRoot
    {
        public PaymentTerm()
        {
            PaymentTermDetails = new HashSet<PaymentTermDetail>();
            PurchaseContracts = new HashSet<PurchaseContract>();
            Vendors = new HashSet<Vendor>();
        }

        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? Day { get; set; }
        public decimal? Value { get; set; }
        public decimal? Percent { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual ICollection<Vendor> Vendors { get; set; }
        public virtual ICollection<PaymentTermDetail> PaymentTermDetails { get; set; }
        public virtual ICollection<PurchaseContract> PurchaseContracts { get; set; }
    }
}
