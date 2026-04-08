using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddKeywordRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
    public class EditKeywordRequest : AddKeywordRequest
    {
        public string Id { get; set; }
    }

}
