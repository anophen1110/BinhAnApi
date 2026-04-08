using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddGroupVendorRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public Guid? OrganizationId { get; set; }
    }
    public class EditGroupVendorRequest : AddGroupVendorRequest
    {
        public string Id { get; set; }
    }

}
