namespace EA.Application.PO.DTOs
{
    public class RptThmutheoMhvaNvDto
    {
        public Guid Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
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
