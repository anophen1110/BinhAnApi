using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class VendorContactRequest
    {
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        public int? Gender { get; set; }
        public string? Facebook { get; set; }
        public string? Tags { get; set; }
        public string? Address { get; set; }
        public string? Name { get; set; }
        public string? JobTitle { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedByName { get; set; }
    }
    public class AddVendorContactRequest : VendorContactRequest
    {
    }
    public class EditVendorContactRequest : VendorContactRequest
    {
        public Guid Id { get; set; }
        
    }
}
