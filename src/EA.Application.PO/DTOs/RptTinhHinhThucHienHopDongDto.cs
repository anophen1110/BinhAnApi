namespace EA.Application.PO.DTOs
{
    public class RptTinhHinhThucHienHopDongDto
    {
        public Guid Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public DateTime? ContractDate { get; set; }
        public DateTime? ExpireDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityOrder { get; set; }
        public decimal? QuantityReceive { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountRealizied { get; set; }
        public decimal? AmountUnrealizied { get; set; }
        public int? ValidityStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public int? SortOrder { get; set; }
    }
}
