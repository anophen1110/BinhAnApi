using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class OrganizationInfoRequest
    {
        
        public string? Code { get; set; }
        public string? Name { get; set; }
        public bool? MainOrganization { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Phone { get; set; }
        public string? Representative { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    public class AddOrganizationInfoRequest : OrganizationInfoRequest
    {
    }
    public class EditOrganizationInfoRequest : OrganizationInfoRequest
    {
        public Guid? Id { get; set; }
        public Guid? VendorId { get; set; }
    }
    public class DeleteOrganizationInfoRequest
    {
        public Guid Id { get; set; }
    }
    public class PaggingOrganizationInfoRequest : PagingRequest
    {
    }
}
