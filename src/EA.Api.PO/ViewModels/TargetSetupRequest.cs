namespace EA.Api.PO.ViewModels
{
    public class TargetSetupRequest
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Formula { get; set; }
        public int? Status { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? CriteriaGroupId { get; set; }
        public int? MethodEvaluete { get; set; }
        public int? methodEvalueteResult { get; set; }
        public string? Description { get; set; }
        public int? SortOrder { get; set; }
        public decimal? MaximumScore { get; set; }
        public decimal? PassingScore { get; set; }
        public decimal? PointEvaluation { get; set; }
        public IEnumerable<TargetSetupRequest>? Children { get; set; }
    }
    public class AddTargetSetupRequest : TargetSetupRequest
    {
    }
    public class EditTargetSetupRequest
    {
        public IEnumerable<TargetSetupRequest>? Detail { get; set; }
        public IEnumerable<Guid>? Deletes { get; set; }
    }
    public class TargetSetupSort
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }
    public class TargetSetupSortRequest
    {
        public Guid? parentId { get; set; }
        public List<TargetSetupSort> ListGuid { get; set; }
    }

}
