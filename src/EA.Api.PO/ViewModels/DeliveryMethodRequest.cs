using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class AddDeliveryMethodRequest
    {
        public string Code { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class EditDeliveryMethodRequest : AddDeliveryMethodRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxDeliveryMethodRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingDeliveryMethodRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        public string? Filter { get; set; }
    }
    public class DeliveryMethodSort
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }

    public class EditDeliveryMethodSortRequest
    {
        public List<DeliveryMethodSort> ListGui { get; set; }
    }
}
