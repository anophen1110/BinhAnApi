namespace EA.Application.PO.DTOs
{
    public class Rpt_ChiTietMuaHangTheoNhomVatTuHangHoaDto
    {
        public Guid? ReportId { get; set; }
        public Guid? GroupProductId { get; set; }
        public string? GroupProduct { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ProductCodeKh { get; set; }
        public string? ProductNameKh { get; set; }
        public string? SpecificationCode { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Quantity { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountQd { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? Rate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public int? SortOrder { get; set; }
    }
}
