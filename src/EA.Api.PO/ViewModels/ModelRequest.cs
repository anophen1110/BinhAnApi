using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class IdRequest
    {
        public Guid Id { get; set; }
    }
    public class ListIdRequest
    {
        public List<Guid>? ListId { get; set; }
    }
    public class ApprovalRequest
    {
        public Guid Id { get; set; }
        public int Status { get; set; }
        public string? Description { get; set; }
    }
    public class ResultWithCode
    {
        public string? Code { get; set; }
        public bool IsValid { get; set; }
    }
    public class SelectOption
    {
        public int Value { get; set; }
        public string Label { get; set; }
    }
    public class HeaderColumnRequest
    {
        public string Text { get; set; }
        public string Field { get; set; }
        public string? Type { get; set; }
        public List<SelectOption>? Options { get; set; }
    }
    public class FooterColumnRequest
    {
        public string Type { get; set; }
        public string Field { get; set; }
    }
    public class ExportRequest
    {
        public Guid Id { get; set; }
        public List<HeaderColumnRequest> Header { get; set; }
    }
}
