namespace EA.Application.PO.DTOs
{
    public class RptThmhtheoNccDto
    {
        public Guid? Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? PurchaseAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalAmountWithTax { get; set; }
        public decimal? ReturnQuantity { get; set; }
        public decimal? ReturnAmountWithTax { get; set; }
        public decimal? DiscountAmountWithTax { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? SortOrder { get; set; }
    }
}
