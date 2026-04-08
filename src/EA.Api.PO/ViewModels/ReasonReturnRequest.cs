using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class AddReasonReturnRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
    public class EditReasonReturnRequest : AddReasonReturnRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxReasonReturnRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingReasonReturnRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }

}
