namespace EA.Application.PO.DTOs
{
    public class RptTheoDoiMuaHangDto
    {
        public Guid Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? PurchaseProductId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public string? ContractCode { get; set; }
        public string? PurchaseTypeName { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? CurrencyCode { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityImport { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public DateTime? ImportDate { get; set; }
        public int? PaymentStatus { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public int? ImportStatus
        {
            get
            {
                var remaining = (Quantity ?? 0) - (QuantityImport ?? 0);
                return remaining <= 0 ? 2 : (remaining == Quantity ? 0 : 1);
            }
        }
        public int? SortOrder { get; set; }
    }
}
