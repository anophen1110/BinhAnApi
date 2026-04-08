using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class AddTermsRequest
    {
        public string Code { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }
    public class EditTermsRequest : AddTermsRequest
    {
        public string Id { get; set; }
    }
    public class ListBoxTermsRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class PagingTermsRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class TermsSort
    {
        public Guid Id { get; set; }
        public int? SortOrder { get; set; }
    }

    public class EditTermsSortRequest
    {
        public List<TermsSort> ListGui { get; set; }
    }
}
