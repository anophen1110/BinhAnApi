namespace EA.Application.PO.DTOs
{
    public class Rpt_TDTTTTGDto
    {
        public Guid? Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public int? Status { get; set; }
        public decimal? PurchaseAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RemaningAmount { get; set; }
        public decimal? Percent { get; set; }
        public int? StatusPayment { get; set; }
        public string? PaymentValue { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public int? SortOrder { get; set; }
    }

}
