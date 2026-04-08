using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddImportMethodRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
    public class EditImportMethodRequest : AddImportMethodRequest
    {
        public string Id { get; set; }
    }

}
