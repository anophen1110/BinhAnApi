using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class PurchaseOrderServiceAddRequest
    {
        public Guid? ServiceAddId { get; set; }
        public string? ServiceAddName { get; set; }
        public decimal? Price { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class AddPurchaseOrderServiceAddRequest : PurchaseOrderServiceAddRequest
    {
    }
    public class EditPurchaseOrderServiceAddRequestt : PurchaseOrderServiceAddRequest
    {
        public Guid? Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
    }
}
