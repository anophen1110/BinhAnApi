#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class RptSoChiTietMuaHang : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? ContractCode { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TaxRate { get; set; }
        public decimal? ReturnQuantity { get; set; }
        public decimal? ReturnAmount { get; set; }
        public decimal? ReturnAmountExchange { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? DiscountValueExchange { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation{ get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
    public partial class RptSoChiTietMuaHangPaging
    {
        public Guid Id { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? ContractCode { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? UnitPriceExchange { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountAmountExchange { get; set; }
        public decimal? TaxRate { get; set; }
        public decimal? ReturnQuantity { get; set; }
        public decimal? ReturnAmount { get; set; }
        public decimal? ReturnAmountExchange { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? DiscountValueExchange { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountExchange { get; set; }
        public decimal? TotalAmountNoTax { get; set; }
        public decimal? AmountTax { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalPurchaseValue { get; set; }
        public decimal? TotalPurchaseValueExchange { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}
