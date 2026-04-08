namespace EA.Domain.PO.Models
{
    public partial class SP_TOP_VENDOR
    {
        public Guid Id { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? Ponumber { get; set; }
        public string? Sonumber { get; set; }
        public decimal? QuantityNg { get; set; }
    }
}
