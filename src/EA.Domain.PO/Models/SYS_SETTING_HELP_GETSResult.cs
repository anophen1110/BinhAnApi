using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Domain.PO.Models
{
    public partial class SYS_SETTING_HELP_GETSResult
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public Guid? OrganizationGuid { get; set; }
        public string StateId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }
        [Column("SortOrder", TypeName = "decimal(18,2)")]
        public decimal? SortOrder { get; set; }
        public string? Description { get; set; }
        public string? Name { get; set; }
        public bool? IsDelete { get; set; }
        public Guid? ParentId { get; set; }
        public string? Title { get; set; }
        public string? ModuleCode { get; set; }
        public string? Content { get; set; }
        public string? Keyword { get; set; }
        public int? ViewCount { get; set; }
        public byte[]? FileData { get; set; }
        public int? ReadMinute { get; set; }
        public string? Comment { get; set; }
        public string? Version { get; set; }
        public string? LanguageCode { get; set; }
        public string? RefCode { get; set; }
    }
}
