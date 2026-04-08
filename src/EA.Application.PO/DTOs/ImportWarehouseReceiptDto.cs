using EA.Domain.PO.Models;

namespace EA.Application.PO.DTOs
{
    public partial class ImportWarehouseReceiptDto
    {
        public Guid Id { get; set; }
        public Guid? ImportWarehouseId { get; set; }
        public string Code { get; set; }   
        public Guid? EmployeeId { get; set; }
        public string? Employee { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeImage { get; set; }
        public DateTime? ImportDate { get; set; }
        public string Note { get; set; }
        public int? Status { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string ApproveByName { get; set; }
        public string ApproveComment { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public decimal? TotalQuantityImport { get; set; }

        public ICollection<ImportWarehouseReceiptProductDto> Details { get; set; }
    }
}