namespace EA.Application.PO.DTOs
{
    public class RptTongHopDNTUTheoDonHangDto
    {
        public Guid? Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid? RequestId { get; set; }
        public string? RequestCode { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RequestDateString
        {
            get
            {
                if (RequestDate != null)
                    return Convert.ToDateTime(RequestDate).ToString("dd/MM/yyyy ");
                else
                    return "";
            }
        }
        public DateTime? ExpireDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public decimal? OrderAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? ReturnAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? RemainingAmount { get; set; }
        public int? SortOrder { get; set; }
    }
}
