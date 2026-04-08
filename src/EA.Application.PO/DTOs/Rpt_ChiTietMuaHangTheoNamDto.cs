namespace EA.Application.PO.DTOs
{
    public class Rpt_ChiTietMuaHangTheoNamDto
    {
        public Guid? Id { get; set; }
        public Guid? ReportId { get; set; }
        public string? SectorCode { get; set; }
        public string? SectorName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? StringValue { get; set; }
        public int? SortOrder { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalAmountQd { get; set; }
        public decimal TotalRate { get; set; }
        public Dictionary<string, decimal> DynamicData { get; set; }
    }
}
