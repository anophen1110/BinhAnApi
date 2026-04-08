using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class PagingRequest
    {
        [FromQuery(Name = "$skip")]
        public int Skip { get; set; }
        [FromQuery(Name = "$top")]
        public int Top { get; set; }
        [FromQuery(Name = "$keyword")]
        public string? Keyword { get; set; }
        [FromQuery(Name = "$organizationId")]
        public Guid OrganizationId { get; set; }
    }

    public class PagingFilterRequest : PagingRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        [FromQuery(Name = "$type")]
        public int? Type { get; set; }
        [FromQuery(Name = "$parentId")]
        public string? ParentId { get; set; }
    }

    public class PagingVendorFilterRequest : PagingRequest
    {
        [FromQuery(Name = "$filter")]
        public Dictionary<string, object>? Filter { get; set; }
    }
    public class PagingFilterHaveCategoryRequest : PagingFilterRequest
    {
        [FromQuery(Name = "$category")]
        public string? Category { get; set; }
    }
    public class PagingFilterHaveDateRequest : PagingFilterHaveCategoryRequest
    {
        [FromQuery(Name = "$startDate")]
        public DateTime? StartDate { get; set; }
        [FromQuery(Name = "$endDate")]
        public DateTime? EndDate { get; set; }
    }
    public class PagingFilterEditRequestRequest : PagingRequest
    {
        [FromQuery(Name = "$vendorId")]
        public string? VendorId { get; set; }
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        [FromQuery(Name = "$startDate")]
        public DateTime? StartDate { get; set; }
        [FromQuery(Name = "$endDate")]
        public DateTime? EndDate { get; set; }
    }
    public class FilterInfor
    {
        public string? Key { get; set; }
        public string? Value { get; set; }
        public string? Ope { get; set; }
    }
    public class PagingListFilterRequest
    {
        public int Skip { get; set; }
        public int Top { get; set; }
        public string? Keyword { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? OrganizationId { get; set; }
        public List<FilterInfor>? ListFilter { get; set; }

        public Dictionary<string, object> ToBaseQuery()
        {
            Dictionary<string, object> filter = new Dictionary<string, object>() { };
            foreach (FilterInfor ele in ListFilter)
            {
                filter.Add(ele.Key, (new FilterParams() { Key = ele.Key, Value = ele.Value, Ope = ele.Ope }));
            }
            return filter;
        }

    }
    public class FilterQuery
    {
        public string? Filter { get; set; }
        public string? Order { get; set; }
        public string? Keyword { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int? TypeRecord { get; set; }
        public int? Status { get; set; }
    }
}
