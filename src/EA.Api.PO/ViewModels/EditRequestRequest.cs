using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddEditRequestRequest
    {
        public int Type { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string Title { get; set; }
        public Guid? VendorId { get; set; }
        public string? Reason { get; set; }
        public DateTime? Date { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? ApproverId { get; set; }
        public int? Status { get; set; }
    }
    public class EditEditRequestRequest : AddEditRequestRequest
    {
        public string Id { get; set; }
    }

}
