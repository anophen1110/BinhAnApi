using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class AddShippingMethodRequest
    {
        public string Code { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class EditShippingMethodRequest : AddShippingMethodRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxShippingMethodRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingShippingMethodRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class ShippingMethodSort
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }

    public class EditShippingMethodSortRequest
    {
        public List<ShippingMethodSort> ListGui { get; set; }
    }
}
