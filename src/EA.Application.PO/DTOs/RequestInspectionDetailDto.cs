using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.DTOs
{
    public class RequestInspectionDetailDto
    {

        public Guid Id { get; set; }
        public Guid RequestInspectionId { get; set; }
        public Guid? PurchaseProductId { get; set; }
        public Guid OrganizationId { get; set; }
        public decimal? QuantityRequest { get; set; }
        public string? Sonumber { get; set; }
        public string? Ponumber { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public Guid? ObjectId { get; set; }
        public string? ObjectCode { get; set; }
        public string? ObjectName { get; set; }
        public bool? ExportInvoice { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public string? Note { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; } = null!;
        public string? ProductCodeNcc { get; set; }
        public string? ProductNameNcc { get; set; }
        public decimal? Quantity { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? QuantityRemaining { get; set; }
        public PurchaseProductDto? PurchaseProduct { get; set; }
    }
}
