using EA.Api.PO.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class ListBoxRequest
    {
        [FromQuery(Name = "$keyword")]
        public string? Keyword { get; set; }
    }
}
