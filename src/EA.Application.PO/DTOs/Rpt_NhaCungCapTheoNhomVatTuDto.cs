namespace EA.Application.PO.DTOs
{
    public class Rpt_NhaCungCapTheoNhomVatTuDto
    {
        public Guid? Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? GroupProductId { get; set; }
        public string? GroupProduct { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? TaxCode { get; set; }
        public string? Website { get; set; }
        public string? Country { get; set; }
        public int? SortOrder { get; set; }
    }
}
