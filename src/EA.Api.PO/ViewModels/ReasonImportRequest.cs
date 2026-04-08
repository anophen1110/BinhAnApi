using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class AddReasonImportRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
    public class EditReasonImportRequest : AddReasonImportRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxReasonImportRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingReasonImportRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }

}
