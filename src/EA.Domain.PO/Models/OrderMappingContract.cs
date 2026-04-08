#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class OrderMappingContract : Entity, IAggregateRoot
    {
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public Guid? OrderId { get; set; }
        public string? OrderCode { get; set; }
        public int? Type { get; set; }
        public string? Detail { get; set; }
        public virtual PurchaseOrder? PurchaseOrder { get; set; }
        public virtual PurchaseContract? PurchaseContract { get; set; }
    }
}
