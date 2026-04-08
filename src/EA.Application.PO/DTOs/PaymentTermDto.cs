

namespace EA.Application.PO.DTOs
{
    public class PaymentTermDto
    {
        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Type { get; set; }
        public int? Day { get; set; }
        public decimal? Value { get; set; }
        public decimal? Percent { get; set; }
        public int? Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }
}
