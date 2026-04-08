#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class RptThmhtheoNcc : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? PurchaseAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalAmountWithTax { get; set; }
        public decimal? ReturnQuantity { get; set; }
        public decimal? ReturnAmountWithTax { get; set; }
        public decimal? DiscountAmountWithTax { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}
