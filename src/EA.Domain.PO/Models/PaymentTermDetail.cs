#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PaymentTermDetail : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public Guid? PaymentTermId { get; set; }
        public int? Type { get; set; }
        public decimal? Value { get; set; }
        public int? Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual PaymentTerm? PaymentTerm { get; set; }
    }
}
