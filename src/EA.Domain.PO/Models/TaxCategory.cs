#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class TaxCategory : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; } = null!;
        public decimal? Rate { get; set; }
        public string? Group { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }
}
