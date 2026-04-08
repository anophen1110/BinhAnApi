namespace EA.Api.PO.ViewModels
{
    public class CriteriaGroupRequest
    {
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
    }
}
