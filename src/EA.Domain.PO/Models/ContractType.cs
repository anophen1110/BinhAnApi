#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ContractType: Entity, IAggregateRoot
    {
        public ContractType()
        {
            PurchaseContracts = new HashSet<PurchaseContract>();
        }

        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public bool? CheckBoxA { get; set; }
        public bool? CheckBoxB { get; set; }
        public Guid? OrganizationId { get; set; }

        public virtual ICollection<PurchaseContract> PurchaseContracts { get; set; }
    }
}
