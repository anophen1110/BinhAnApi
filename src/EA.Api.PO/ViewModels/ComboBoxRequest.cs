using EA.Api.PO.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class ComboBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        [FromQuery(Name = "$groupId")]
        public Guid? GroupId { get; set; }
        [FromQuery(Name = "$keyWord")]
        public string? KeyWord { get; set; }
    }

    public class ComboBoxHaveCategoryRequest : ComboBoxRequest
    {
        [FromQuery(Name = "$category")]
        public string? Category { get; set; }
    }

}
