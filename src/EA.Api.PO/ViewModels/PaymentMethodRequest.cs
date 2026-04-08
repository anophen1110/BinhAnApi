using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class AddPaymentMethodRequest
    {
        public string Code { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class EditPaymentMethodRequest : AddPaymentMethodRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxPaymentMethodRequest : ListBoxRequest
    {
        [FromQuery(Name = "$organizationId")]
        public Guid? OrganizationId { get; set; }
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingPaymentMethodRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PaymentMethodSort
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }

    public class EditPaymentMethodSortRequest
    {
        public List<PaymentMethodSort> ListGui { get; set; }
    }
}
