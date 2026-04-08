using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class OrderInvoiceRequest
    {
        public string? FormNo { get; set; }
        public string? Serial { get; set; }
        public string? Number { get; set; }
        public decimal? Value { get; set; }
        public DateTime? Date { get; set; }
        public string? Note { get; set; }
    }
    public class AddOrderInvoiceRequest : OrderInvoiceRequest
    {
        public Guid? Id { get; set; }
        public Guid? OrderId { get; set; }
        public string? OrderCode { get; set; }
    }
    public class EditOrderInvoiceRequest : OrderInvoiceRequest
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string OrderCode { get; set; }
    }
}
