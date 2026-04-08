

namespace EA.Application.PO.DTOs
{
    public class OrganizationInfoDto
    {
        public Guid Id { get; set; }
        public Guid VendorId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public bool? MainOrganization { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Phone { get; set; }
        public string? Representative { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    } 
    public class DeleteOrganizationInfoDto
    {
        public Guid Id { get; set; }
    }
}
