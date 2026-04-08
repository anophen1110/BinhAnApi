#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách bảng giá nhà cung cấp
    /// </summary>
    public class ProductItemListRequest
    {
        public Guid? Id { get; set; }
        public Guid? TicketId { get; set; }
        public string? TicketCode { get; set; }
        public Guid? WarehouseId { get; set; }
        /// <summary>
        /// Kho
        /// </summary>
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public Guid? AsnId { get; set; }
        public string? AsnCode { get; set; }
        public Guid? ItemReceiptId { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public string? Sku { get; set; }
        /// <summary>
        /// GTIN (global trade item number)
        /// </summary>
        public string? Gtin { get; set; }
        public string? Origin { get; set; }
        public string? UnitType { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? ReasonQC { get; set; }
        public DateTime? DateQC { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityPicking { get; set; }
        public decimal? QuantityNg { get; set; }
        public decimal? QuantityOk { get; set; }
        public decimal? QuantityReceipt { get; set; }
        public decimal? QuantityReturn { get; set; }
        public decimal? QuantityAdjustment { get; set; }
        public decimal? QuantityTransfer { get; set; }
        public decimal? QuantityForewarned { get; set; }
        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal? UnitPrice { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? TaxRate { get; set; }
        public string? Tax { get; set; }
        public string? Note { get; set; }
        /// <summary>
        /// Số kiện
        /// </summary>
        public bool? MultiPacking { get; set; }
        public int? Packages { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public Guid? InventoryAdjustmentId { get; set; }
        public Guid? BinTransferId { get; set; }
        public Guid? PutawayId { get; set; }
        public Guid? PickingId { get; set; }
        public Guid? FulfillmentRequestId { get; set; }
        public decimal? PickedUpQty { get; set; }
        public decimal? StockQuantity { get; set; }
        public int? SortOrder { get; set; }
        public string? LotNumber { get; set; }
        public DateTime? ExpireDate { get; set; }
        public Guid? LocationId { get; set; }
        public string? LocationCode { get; set; }
        public string? LocationName { get; set; }
        public int? STT { get; set; }
        public DateTime? AccountingDate { set; get; }
        public DateTime? ItemReceiptDate { set; get; }
        public string? InvoiceNumber { set; get; }
        public DateTime? InvoiceDate { set; get; }
        public Guid? OrderId { set; get; }
        public string? OrderCode { set; get; }
        public string? PONumber { set; get; }
        public string? SpecificationCode1 { set; get; }
        public string? SpecificationCode2 { set; get; }
        public string? SpecificationCode3 { set; get; }
        public string? SpecificationCode4 { set; get; }
        public string? SpecificationCode5 { set; get; }
        public string? SpecificationCode6 { set; get; }
        public string? SpecificationCode7 { set; get; }
        public string? SpecificationCode8 { set; get; }
        public string? SpecificationCode9 { set; get; }
        public string? SpecificationCode10 { set; get; }
        public string? SpecificationCodeJson { set; get; }
        public string? VendorCode { set; get; }
        public string? VendorName { set; get; }
        public int? IsQC { set; get; }
        public int? Type { set; get; }
        public string ProductItemId { set; get; }
        public string ProductItemName { set; get; }

    }
}
