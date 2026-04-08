#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class StateProvince : Entity, IAggregateRoot
    {
        public StateProvince()
        {
            Districts = new HashSet<District>();
        }

        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? ShortName { get; set; }
        public Guid CountryId { get; set; }
        public string? Note { get; set; }
        public int Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual Country Country { get; set; } = null!;
        public virtual ICollection<District> Districts { get; set; }
    }
}
