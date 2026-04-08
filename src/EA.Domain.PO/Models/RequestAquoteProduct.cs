#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class RequestAquoteProduct : Entity, IAggregateRoot
    {
        public Guid? RequestAquoteId { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ProductCodeNb { get; set; }
        public int? Type { get; set; }
        public string? Request { get; set; }
        public string? MachiningMaterials { get; set; }
        public string? Overlay { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? SubUnitCode { get; set; }
        public string? SubUnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? SubQuantity { get; set; }
        public string? Moq { get; set; }
        public bool? SpecificationMoq { get; set; }
        public string? Manufacturer { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? Origin { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Calculation { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Coefficient { get; set; }
        public decimal? ShippingCostsPercent { get; set; }
        public decimal? ShippingCosts { get; set; }
        public decimal? TaxImportPercent { get; set; }
        public decimal? TaxTtbdpercent { get; set; }
        public decimal? TaxBvmtpercent { get; set; }
        public decimal? TaxOtherPercent1 { get; set; }
        public decimal? TaxOtherPercent2 { get; set; }
        public decimal? UnitPriceBp { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountExchange { get; set; }
        public Guid? CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public int? CustomerBusinessForm { get; set; }
        public Guid? BusinessEmployeeId { get; set; }
        public string? BusinessEmployeeCode { get; set; }
        public string? BusinessEmployeeName { get; set; }
        public string? Image { get; set; }
        public DateTime? QuotationEffectDate { get; set; }
        public string? Tto { get; set; }
        public DateTime? DesiredDeliveryTime { get; set; }
        public int? EstimatedDeliveryTime { get; set; }
        public DateTime? CompletionConfirmationDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
        public decimal? TaxExport { get; set; }
        public int? Status { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DisplayOrder { get; set; }

        public virtual RequestAquote? RequestAquote { get; set; }
    }
}
