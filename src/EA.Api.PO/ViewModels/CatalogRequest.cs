using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddCatalogRequest
    {
        public Guid? OrganizationId { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public int? Type { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public bool? CheckBoxA { get; set; }
        public bool? CheckBoxB { get; set; }
    }
    public class EditCatalogRequest : AddCatalogRequest
    {
        public Guid Id { get; set; }
    }

}
