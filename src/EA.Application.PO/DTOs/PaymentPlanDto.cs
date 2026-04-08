

namespace EA.Application.PO.DTOs
{
    public class PaymentPlanDto
    {
        public Guid Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public DateTime? Date { get; set; }
        public int? TypePayment { get; set; }
        public int? DisplayOrder { get; set; }
        public decimal? Percent { get; set; }
        public decimal? Amount { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }
}
