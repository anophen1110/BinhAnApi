using EA.Api.PO.ViewModels;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{

    public class PaymentTermRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }

    public class AddPaymentTermRequest
    {
        public string Code { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Day { get; set; }
        public decimal? Value { get; set; }
        public decimal? Percent { get; set; }
        public int Status { get; set; }
    }
    public class EditPaymentTermRequest : AddPaymentTermRequest
    {
        public Guid Id { get; set; }
    }
  
    public class ListBoxPaymentTermRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        [FromQuery(Name = "$organizationId")]
        public Guid? OrganizationId { get; set; }
    }
    public class PagingPaymentTermRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
}
