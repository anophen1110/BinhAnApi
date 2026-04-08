

namespace EA.Application.PO.DTOs
{
    public class EditRequestDto
    {
        public Guid Id { get; set; }
        public int Type { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string Title { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? Reason { get; set; }
        public DateTime? Date { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? ApproverId { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
