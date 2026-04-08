using System.ComponentModel.DataAnnotations;

namespace EA.Domain.PO.Models
{
    public class SpPurchaseOrderGetData
    {
        [Key]
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public int? Status { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public string? Calculation { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? PaymentStatus { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public int? ReceiptStatus { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalImportedAmount { get; set; }
        public decimal? RequestedAmount { get; set; }
        public decimal? TotalAmountPaid { get; set; }
        public int? RequestPaymentStatus { get; set; }
        public string? CustomsDeclarationNumber { get; set; }
        public DateTime? Date { get; set; }
        public Guid? CostId { get; set; }
        public string? CostCode { get; set; }
        public string? CostName { get; set; }
        public decimal? AmountCost { get; set; }
        public string? BillOfLadingNumber { get; set; }
        public int? PurchaseForm { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? InvoiceForm { get; set; }
        public string? InvoiceSymbol { get; set; }
        public Guid? ServiceProviderId { get; set; }
        public string? ServiceProviderCode { get; set; }
        public string? ServiceProviderName { get; set; }
        public string? InvoiceCode { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal? Amount { get; set; }
        public string? Tax { get; set; }
        public decimal? TaxRate { get; set; }
    }
}
