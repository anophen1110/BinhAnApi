#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class District : Entity, IAggregateRoot
    {
        public District()
        {
            Wards = new HashSet<Ward>();
        }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? ShortName { get; set; }
        public Guid StateProvinceId { get; set; }
        public string? Note { get; set; }
        public int Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual StateProvince StateProvince { get; set; } = null!;
        public virtual ICollection<Ward> Wards { get; set; }
    }
}
