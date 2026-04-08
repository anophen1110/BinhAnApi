#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// PO.C.01_Danh mục quốc gia [po].[Country]
    /// </summary>
    public partial class Country: Entity, IAggregateRoot
    {
        public Country()
        {
            StateProvinces = new HashSet<StateProvince>();
        }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? ShortName { get; set; }
        public string? LocalName { get; set; }
        public string? Note { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual ICollection<StateProvince> StateProvinces { get; set; }
    }
}
