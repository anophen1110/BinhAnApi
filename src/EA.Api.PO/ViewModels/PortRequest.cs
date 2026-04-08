using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddPortRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public Guid CountryId { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
    public class EditPortRequest : AddPortRequest
    {
        public string Id { get; set; }
    }

}
