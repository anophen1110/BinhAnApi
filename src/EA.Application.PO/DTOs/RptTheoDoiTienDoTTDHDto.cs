namespace EA.Application.PO.DTOs
{
    public class RptTheoDoiTienDoTTDHDto
    {
        public Guid Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? PurchaseAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? ReturnAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? RequestAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RefundAmount { get; set; }
        public decimal? RemainingAmount { get; set; }
        public int? PaymentStatus { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? CurrencyCode { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public int? SortOrder { get; set; }
    }
}
