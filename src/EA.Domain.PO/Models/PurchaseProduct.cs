#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PurchaseProduct : Entity, IAggregateRoot
    {
        public PurchaseProduct()
        {
            ImportWarehouseProducts = new HashSet<ImportWarehouseProduct>();
            PurchaseRequestMappingOrders = new HashSet<PurchaseRequestMappingOrder>();
            ReturnOrderProducts = new HashSet<ReturnOrderProduct>();
            ExpectedDelivery = new HashSet<ExpectedDelivery>();
            PurchaseDiscountProducts = new HashSet<PurchaseDiscountProduct>();
            RequestInspectionDetails = new HashSet<RequestInspectionDetail>();
        }

        public Guid Id { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string PurchaseOrderCode { get; set; }
        public Guid? ContractId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductImage { get; set; } = null!;
        public Guid? OriginId { get; set; }
        public string? OriginName { get; set; }
        public string? Origin { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string? UnitType { get; set; }
        public Guid? GroupUnitId { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal? UnitPrice { get; set; }
        /// <summary>
        /// Loại chiết khấu: 0-Phần trăm, 1-Giá trị
        /// </summary>
        public int? DiscountType { get; set; }
        /// <summary>
        /// % Chiết khấu
        /// </summary>
        public decimal? DiscountPercent { get; set; }
        /// <summary>
        /// Chiết khấu
        /// </summary>
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountAmountDistribution { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public decimal? TaxRate { get; set; }
        public string? Tax { get; set; }
        /// <summary>
        /// Ngày nhận hàng dự kiến
        /// </summary>
        public DateTime? ExpectedDate { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public string? Note { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? PriceListDetailId { get; set; }
        public string? PriceListName { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public Guid? OrderDetailId { get; set; }
        public Guid? ContractDetailId { get; set; }
        public decimal? QuantityImported { get; set; }
        public decimal? QuantityReturned { get; set; }
        public decimal? ActualQuantityReturned { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public decimal? TotalDiscountAmount { get { return (DiscountAmount ?? 0) + (DiscountAmountDistribution ?? 0); } }//Tổng chiết khấu
        public decimal? Amount { get; set; }//thành tiền chưa CK  
        public decimal? AmountNoTax { get { return Amount - TotalDiscountAmount; } }//thành tiền chưa thuế
        public decimal? AmountTax { get; set; }//tiền thuế
        public decimal? AmountTaxQd { get; set; }//tiền thuế quy đổi
        public decimal? TotalAmount { get; set; }//tổng tiền
        public decimal? TotalAmountQD { get; set; }//tổng tiền
        public string? SpecificationCode { get; set; }
        public string? SpecificationCode1 { get; set; }
        public string? SpecificationCode2 { get; set; }
        public string? SpecificationCode3 { get; set; }
        public string? SpecificationCode4 { get; set; }
        public string? SpecificationCode5 { get; set; }
        public string? SpecificationCode6 { get; set; }
        public string? SpecificationCode7 { get; set; }
        public string? SpecificationCode8 { get; set; }
        public string? SpecificationCode9 { get; set; }
        public string? SpecificationCode10 { get; set; }
        public string? ProductCodeNcc { get; set; }
        public string? ProductNameNcc { get; set; }
        public string? ProductCodeKh { get; set; }
        public string? ProductNameKh { get; set; }
        public string? FinishedProductName { get; set; }
        public string? Specification { get; set; }
        public string? SubUnitCode { get; set; }
        public string? SubUnitName { get; set; }
        public decimal? SubQuantity { get; set; }
        public decimal? Mass { get; set; }
        public decimal? UnitPriceDepartment { get; set; }
        public decimal? AmountQd { get; set; }
        public decimal? UnitPriceNegotiate { get; set; }
        public DateTime? RequestDate { get; set; }
        public Guid? CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public Guid? PurchaseRequestDetailId { get; set; }
        /// <summary>
        /// Số đơn hàng bán
        /// </summary>
        public string? SaleOrderNumber { get; set; }
        public string? SoCode { get; set; }
        public Guid? SoId { get; set; }
        /// <summary>
        /// Số lượng kết thúc
        /// </summary>
        public decimal? UnitPriceTarget { get; set; }
        public int? Classify { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public decimal? QuantityEnd { get; set; }
        public Guid? SectorId { get; set; }
        public string? SectorCode { get; set; }
        public string? SectorName { get; set; }
        public Guid? ManufacturerId { get; set; }
        public string? ManufacturerCode { get; set; }
        public string? ManufacturerName { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public string? TextField6 { get; set; }
        public string? TextField7 { get; set; }
        public string? TextField8 { get; set; }
        public string? TextField9 { get; set; }
        public string? TextField10 { get; set; }
        public string? TextField11 { get; set; }
        public string? TextField12 { get; set; }
        public string? TextField13 { get; set; }
        public string? TextField14 { get; set; }
        public string? TextField15 { get; set; }
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public decimal? DecimalField6 { get; set; }
        public decimal? DecimalField7 { get; set; }
        public decimal? DecimalField8 { get; set; }
        public decimal? DecimalField9 { get; set; }
        public decimal? DecimalField10 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public int? IntField4 { get; set; }
        public int? IntField5 { get; set; }
        public bool? BoolField1 { get; set; }
        public bool? BoolField2 { get; set; }
        public bool? BoolField3 { get; set; }
        public bool? BoolField4 { get; set; }
        public bool? BoolField5 { get; set; }
        public DateTime? DateField1 { get; set; }
        public DateTime? DateField2 { get; set; }
        public DateTime? DateField3 { get; set; }
        public DateTime? DateField4 { get; set; }
        public DateTime? DateField5 { get; set; }
        /// <summary>
        /// Số lượng NG
        /// </summary>
        public decimal? QuantityNg { get; set; }
        public string? File { get; set; }

        public virtual PurchaseContract? Contract { get; set; }
        public virtual PurchaseOrder? PurchaseOrder { get; set; }
        public virtual ICollection<ImportWarehouseProduct> ImportWarehouseProducts { get; set; }
        public virtual ICollection<PurchaseRequestMappingOrder> PurchaseRequestMappingOrders { get; set; }
        public virtual ICollection<ReturnOrderProduct> ReturnOrderProducts { get; set; }
        public virtual ICollection<ExpectedDelivery> ExpectedDelivery { get; set; }
        public virtual ICollection<PurchaseDiscountProduct> PurchaseDiscountProducts { get; set; }
        public virtual ICollection<RequestInspectionDetail> RequestInspectionDetails { get; set; }
    }
    public partial class PurchaseProductPaging
    {
        public Guid Id { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? ContractId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string ProductImage { get; set; } = null!;
        public string? Origin { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string? UnitType { get; set; }
        public Guid? GroupUnitId { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal? UnitPrice { get; set; }
        /// <summary>
        /// Loại chiết khấu: 0-Phần trăm, 1-Giá trị
        /// </summary>
        public int? DiscountType { get; set; }
        /// <summary>
        /// % Chiết khấu
        /// </summary>
        public decimal? DiscountPercent { get; set; }
        /// <summary>
        /// Chiết khấu
        /// </summary>
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountAmountDistribution { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public decimal? TaxRate { get; set; }
        public string? Tax { get; set; }
        /// <summary>
        /// Ngày nhận hàng dự kiến
        /// </summary>
        public DateTime? ExpectedDate { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public string? Note { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? PriceListDetailId { get; set; }
        public string? PriceListName { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public Guid? OrderDetailId { get; set; }
        public Guid? ContractDetailId { get; set; }
        public decimal? QuantityImported { get; set; }
        public decimal? QuantityReturned { get; set; }
        public decimal? ActualQuantityReturned { get; set; }
        public decimal? ActualQuantityImported { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public decimal? TotalDiscountAmount { get; set; }//Tổng chiết khấu
        public decimal? Amount { get; set; }//thành tiền chưa CK  
        public decimal? AmountNoTax { get; set; }//thành tiền chưa thuế
        public decimal? AmountTax { get; set; }//tiền thuế
        public decimal? TotalAmount { get; set; }//tổng tiền
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public string? StatusApprove { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string File { get; set; }

    }
}
