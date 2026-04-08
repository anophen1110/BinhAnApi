using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddCurrencyRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
    public class EditCurrencyRequest : AddCurrencyRequest
    {
        public string Id { get; set; }
    }

}
