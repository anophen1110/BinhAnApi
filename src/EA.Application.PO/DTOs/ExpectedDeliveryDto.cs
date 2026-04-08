

namespace EA.Application.PO.DTOs
{
    public class ExpectedDeliveryDto
    {
        public Guid Id { get; set; }
        public Guid PurchaseProductId { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public decimal? QuantityExpected { get; set; }
        public decimal? QuantityImported { get; set; } //Số lượng nhập kho
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? CreatedByName { get; set; }
        public bool? IsChange { get; set; }
    }
}
