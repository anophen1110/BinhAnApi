using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
    public class PaymentRequestDetailRequest
    {
        public Guid? PaymentRequestId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? RequestAmount { get; set; }
        public decimal? AmountPaid { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? CurrencyCode { get; set; }
        public int? RequestType { get; set; }
        public decimal? RequestPercent { get; set; }
        public int? DisplayOrder { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
    }
    public class AddPaymentRequestDetailRequest : PaymentRequestDetailRequest
    {
    }
    public class EditPaymentRequestDetailRequest : PaymentRequestDetailRequest
    {
        public Guid? Id { get; set; }
    }

    public class DeletePaymentRequestDetailRequest
    {
        public Guid Id { get; set; }

    }
    public class PaggingPaymentRequestDetailRequest : PagingRequest
    {
    }
}
