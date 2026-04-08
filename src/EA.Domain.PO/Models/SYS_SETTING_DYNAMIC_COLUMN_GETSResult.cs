using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Domain.PO.Models
{
    public partial class SYS_SETTING_DYNAMIC_COLUMN_GETSResult
    {
        public Guid Id { get; set; }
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
        public string? ColumnName { get; set; }
        public string? ColumnLabel { get; set; }
        public string? ColumnType { get; set; }
        public string? ColumnOptionId { get; set; }
        public string? ColumnDefault { get; set; }
        public bool? ColumnRequired { get; set; }
        public string? ColumnColor { get; set; }
        public int? ColumnWidth { get; set; }
        public Guid? ApiSourceId { get; set; }
        public string? ApiSourceCode { get; set; }
        public string? ApiSourceName { get; set; }
        public string? ApiSourceUrl { get; set; }
        public string? ApiSourceMethod { get; set; }
        public string? ApiSourceBody { get; set; }
        public string? LocationType { get; set; }
    }
}
