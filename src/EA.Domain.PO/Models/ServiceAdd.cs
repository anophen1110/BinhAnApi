#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ServiceAdd : Entity, IAggregateRoot
    {
        public ServiceAdd()
        {
            PurchaseOrderServiceAdds = new HashSet<PurchaseOrderServiceAdd>();
        }

        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int CalculationMethod { get; set; }
        public decimal? Price { get; set; }
        public string? PriceSyntax { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual ICollection<PurchaseOrderServiceAdd> PurchaseOrderServiceAdds { get; set; }
    }
}
