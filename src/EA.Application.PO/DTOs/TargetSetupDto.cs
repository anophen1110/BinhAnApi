using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.DTOs
{
    public class TargetSetupDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Formula { get; set; }
        public int? Status { get; set; }
        public Guid? ParentId { get; set; }
        public string? ParentName { get; set; }
        public int? MethodEvaluete { get; set; }
        public Guid? CriteriaGroupId { get; set; }
        public string? CriteriaGroupName { get; set; }
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public decimal? MaximumScore { get; set; }
        public decimal? PassingScore { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public TargetSetupDto()
        {

        }
        public TargetSetupDto(Guid id, Guid? parent = null)
        {
            Id = id;
            ParentId = parent;
        }
        public List<TargetSetupDto>? Children { get; set; }
    }
    public class TargetSetupGroupDto
    { 
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public IEnumerable<TargetSetupDto>? Items { get; set; }
    }
        public class TargetSetupItemDto
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Formula { get; set; }
        public int? Status { get; set; }
        public Guid? ParentId { get; set; }
        public int? MethodEvaluete { get; set; }
        public int? methodEvalueteResult { get; set; }
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public decimal? MaximumScore { get; set; }
        public decimal? PassingScore { get; set; }
        public decimal? PointEvaluation { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CriteriaGroupId { get; set; }
        public List<TargetSetupItemDto>? Children { get; set; }
}
    public class TargetSetupComboBoxDto
    {
        public Guid Value { get; set; }
        public string? Label { get; set; }
        public int? SortOrder { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? CriteriaGroupId { get; set; }
        public List<TargetSetupComboBoxDto>? Children { get; set; }
    }
    public class TargetSetupSortDto
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }
}
