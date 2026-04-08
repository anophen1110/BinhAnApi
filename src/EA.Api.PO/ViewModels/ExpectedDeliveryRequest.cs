using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddExpectedDeliveryRequest
    {
        public Guid PurchaseProductId { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public decimal? QuantityExpected { get; set; }
        public string? Note { get; set; }
    }
    public class EditExpectedDeliveryRequest : AddExpectedDeliveryRequest
    {
        public Guid Id { get; set; }
    }
    public class StringRequest
    {
        public string ListGuid { get; set; }
    }
     public class AddRangeExpectedDeliveryRequest
    {
        public List<ExpectedDeliveryDto>? List { get; set; }
        public List<Guid> ListGuidPurchaseProduct { get; set; }
    }

}
