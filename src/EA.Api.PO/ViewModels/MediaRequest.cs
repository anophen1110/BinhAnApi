using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class AddMediaRequest
    {
        public Guid? RecordId { get; set; } = null!;
        public string? Name { get; set; }
        public string Path { get; set; } = null!;
        public string MediaType { get; set; } = null!;
        public int DisplayOrder { get; set; }
    }
    public class EditMediaRequest : AddMediaRequest
    {
        public Guid? Id { get; set; } = null!;
    }

    public class MediaRequestQuery
    {
        [FromQuery(Name = "$recordId")]
        public string? RecordId { get; set; }

        public MediaQueryParams ToBaseQuery() => new MediaQueryParams
        {
            RecordId = RecordId
        };
    }
    public class MediaRequestQueryPaging : PagingFilterHaveDateRequest
    {
        [FromQuery(Name = "$recordId")]
        public string? RecordId { get; set; }

        public MediaQueryParams ToBaseQuery() => new MediaQueryParams
        {
            RecordId = RecordId

        };
    }

}
