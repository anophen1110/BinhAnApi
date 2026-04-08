#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class RptTinhHinhThucHienDMH : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ContractCode { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityReturn { get; set; }
        public decimal? QuantityRemaining { get; set; }
        public decimal? QuantityReceive { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountRealizied { get; set; }
        public decimal? AmountUnrealizied { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}
