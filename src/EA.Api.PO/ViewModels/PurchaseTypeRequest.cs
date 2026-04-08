using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
  public class AddPurchaseTypeRequest
    {
        public string Code { get; set; }
        public Guid? OrganizationId { get; set; }
        public int? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class EditPurchaseTypeRequest : AddPurchaseTypeRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxPurchaseTypeRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingPurchaseTypeRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PurchaseTypeSort
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }

    public class EditPurchaseTypeSortRequest
    {
        public List<PurchaseTypeSort> ListGui { get; set; }
    }
}
