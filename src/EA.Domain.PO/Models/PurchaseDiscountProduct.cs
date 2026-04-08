#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;
using System.Text.Json.Serialization;

namespace EA.Domain.PO.Models
{
    public partial class PurchaseDiscountProduct : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public Guid? PurchaseDiscountId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid? PurchaseProductId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal? Quantity { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitName { get; set; }
        public string? UnitCode { get; set; }
        public Guid? GroupUnitId { get; set; }
        public string? UnitType { get; set; }
        public decimal? UnitPrice { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public decimal? TaxRate { get; set; }
        public string Tax { get; set; }
        public string ReasonDiscount { get; set; }
        public int? DisplayOrder { get; set; }
        public decimal? AmountNoTax { get { return (decimal)(Quantity ?? 0) * (UnitPrice ?? 0); } }//thành tiền chưa thuế
        public decimal? AmountTax { get { return (AmountNoTax * ((decimal)(TaxRate ?? 0)) / 100); } }//tiền thuế
        public decimal? TotalAmount { get { return (AmountNoTax + (AmountTax ?? 0)); } }//tổng tiền gồm thuế
        public virtual PurchaseDiscount PurchaseDiscount { get; set; }
        public virtual PurchaseProduct PurchaseProduct { get; set; }
    }
    public partial class PurchaseDiscountProductPlus
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public decimal? Quantity { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitType { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public decimal? TaxRate { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
    }
}
