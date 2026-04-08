using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class POInvoiceRequest
    {
        public string FormNo { get; set; }
        public string Serial { get; set; }
        public string Number { get; set; }
        public DateTime? Date { get; set; }
        public string? Note { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class AddPOInvoiceRequest : POInvoiceRequest
    {
    }
    public class EditPOInvoiceRequest : POInvoiceRequest
    {
        public Guid? Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
    }
    public class DeletePOInvoiceRequest
    {
        public Guid Id { get; set; }
    }
    public class PaggingPOInvoiceRequest : PagingRequest
    {
    }
}
