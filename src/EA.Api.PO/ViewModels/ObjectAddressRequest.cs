using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class ObjectAddressRequest
    {
        public Guid? ObjectId { get; set; }
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ZipCode { get; set; }
        public bool? BillingDefault { get; set; }
        public bool? ShippingDefault { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
    }
    public class AddObjectAddressRequest : ObjectAddressRequest
    {
    }
    public class EditObjectAddressRequest : ObjectAddressRequest
    {
        public Guid Id { get; set; }
    }
    public class ObjectAddressEditByObjectRequest
    {
        public Guid ObjectId { get; set; }
        public List<ObjectAddressRequest> ListAddress { get; set; }
    }
}
