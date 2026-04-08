namespace EA.Domain.PO.Models
{
    public partial class SP_VENDOR_TEN_DAY
    {
        public Guid Id { get; set; }
        public string? PONumber { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? SONumber { get; set; }
    }
}
