using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class ObjectContactRequest
    {
        public Guid? ObjectId { get; set; }
        public Guid? Id { get; set; }
        public int? Gender { get; set; }
        public string? Facebook { get; set; }
        public string? Department { get; set; }
        public string? Tags { get; set; }
        public string? Address { get; set; }
        public string? Name { get; set; }
        public string? JobTitle { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Note { get; set; }
        public bool? Default { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
    }
    public class AddObjectContactRequest : ObjectContactRequest
    {
    }
    public class EditObjectContactRequest : ObjectContactRequest
    {
        public Guid Id { get; set; }
        
    }
    public class ObjectContactEditByObjectRequest
    {
        public Guid ObjectId { get; set; }
        public List<ObjectContactRequest> ListContact { get; set; }
    }
}
