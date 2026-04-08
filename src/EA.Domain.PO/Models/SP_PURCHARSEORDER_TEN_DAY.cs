namespace EA.Domain.PO.Models
{
    public partial class SP_PURCHARSEORDER_TEN_DAY
    {
        public Guid Id { get; set; }
        public Guid? Poid { get; set; }
        public string? Code { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? purchaseEmployeeName { get; set; }
        public string? PurchaseType { get; set; }
        public DateTime? expectedDate { get; set; }
    }
}
