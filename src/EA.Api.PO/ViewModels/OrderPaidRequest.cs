using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class OrderPaidRequest
    {
        public Guid? Id { get; set; }
        public Guid? OrderId { get; set; }
        public string? OrderCode { get; set; }
        public string? Number { get; set; }
        public int? Type { get; set; }
        public decimal? Value { get; set; }
        public DateTime? Date { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? Note { get; set; }
    }
    public class AddOrderPaidRequest : OrderPaidRequest
    {

    }
    public class EditOrderPaidRequest : OrderPaidRequest
    {
        
    }
}
