

using EA.Domain.PO.Models;
using EA.NetDevPack.Domain;
using System.Data.SqlTypes;

namespace EA.Application.PO.DTOs
{
    public class ProgressPurchasePagingDto
    {
        public Guid Id { get; set; }
        public string? PurchaseOrderCurrency { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public string? ContractCode { get; set; }
        public string? PurchaseType { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductImage { get; set; } = null!;
        public string? Origin { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityImport { get; set; }
        public int? Status { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? ExpectedDate { get; set; }
    }
}
