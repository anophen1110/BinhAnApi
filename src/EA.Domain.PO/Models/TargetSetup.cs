using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public class TargetSetup : Entity, IAggregateRoot
    {
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Formula { get; set; }
        public int? Status { get; set; }
        public Guid? ParentId { get; set; }
        public int? MethodEvaluete { get; set; }
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public decimal? MaximumScore { get; set; }
        public decimal? PassingScore { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public Guid? CriteriaGroupId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public virtual CriteriaGroup? CriteriaGroup { get; set; }
    }
}
