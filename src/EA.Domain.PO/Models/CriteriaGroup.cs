using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public class CriteriaGroup : Entity, IAggregateRoot
    {
        public CriteriaGroup()
        {
            TargetSetups = new HashSet<TargetSetup>();
        }

        public string? Code { get; set; }
        public string? Name { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public string? Description { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual ICollection<TargetSetup> TargetSetups { get; set; }
    }
}
