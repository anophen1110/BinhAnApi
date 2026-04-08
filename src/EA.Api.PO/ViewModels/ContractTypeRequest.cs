using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddContractTypeRequest
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public bool? CheckBoxA { get; set; }
        public bool? CheckBoxB { get; set; }
        public Guid? OrganizationId { get; set; }
    }
    public class EditContractTypeRequest : AddContractTypeRequest
    {
        public string Id { get; set; }
    }

}
