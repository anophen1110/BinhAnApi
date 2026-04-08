using EA.NetDevPack.Utilities;

namespace EA.Api.PO.ViewModels
{
    public class PurchaseOrderDetailRequest
    {
        public Guid? PurchaseProductId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public Guid? ContractId { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; } = null!;
        public Guid? OriginId { get; set; }
        public string? OriginName { get; set; }
        public string? Origin { get; set; }
        public string? UnitType { get; set; }
        public Guid? GroupUnitId { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? UnitPriceTarget { get; set; }
        public int? Classify { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountAmountDistribution { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public decimal? TaxRate { get; set; }
        public string? Tax { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string? Note { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? PriceListDetailId { get; set; }
        public string? PriceListName { get; set; }
        public Guid? OrderDetailId { get; set; }
        public Guid? ContractDetailId { get; set; }
        public decimal? QuantityReturned { get; set; }
        public decimal? ActualQuantityReturned { get; set; }
        public decimal? QuantityImported { get; set; }
        public decimal? ActualQuantityImported { get; set; }
        public decimal? QuantityOrder { get; set; }
        public decimal? QuantityDiscounted { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public Guid? PurchaseRequestDetailId { get; set; }
        public Guid? PurchaseRequestDetailIdOrigin { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public decimal? QuantityRemaining { get; set; }
        public decimal? QuantityPurchase { get; set; }
        //public decimal? AmountNoTax { get { return (decimal)(Quantity ?? 0) * (UnitPrice ?? 0) - (DiscountAmount ?? 0); } }
        //public decimal? AmountTax { get { return (AmountNoTax * ((decimal)(TaxRate ?? 0)) / 100); } }
        //public decimal? TotalAmount { get { return (AmountNoTax + (AmountTax ?? 0)); } }
        // Tổng tiền đã trả lại
        public decimal? TotalReturnedAmount { get; set; }
        //Tổng tiền đã giảm giá
        public decimal? DiscountedAmount { get; set; }
        public decimal? AmountNoTax { get; set; }
        public decimal? AmountTax { get; set; }
        public decimal? AmountTaxQd { get; set; }
        public decimal? Amount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalAmountQd { get; set; }
        public decimal? TotalDiscountAmount { get; set; }
        public int? STT { get; set; }
        public int? Status { get; set; }
        public Guid? FieldId { get; set; }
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
        /// <summary>
        /// Số đơn hàng bán
        /// </summary>
        public string? SaleOrderNumber { get; set; }
        public string? SoCode { get; set; }
        public Guid? SoId { get; set; }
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
        public string? File { get; set; }

    }
    public class AddPurchaseOrderDetailRequest : PurchaseOrderDetailRequest
    {
    }
    public class EditPurchaseOrderDetailRequest : PurchaseOrderDetailRequest
    {
        public Guid? Id { get; set; }
    }
    public class DeletePurchaseOrderDetailRequest
    {
        public Guid Id { get; set; }
    }
    public class PurchaseOrderDetailGetByItemRequest
    {
        public Guid Id { get; set; }
        public int PageSize { get; set; }
        public int Status { get; set; }
        public string? CurrencyCode { get; set; }
        public Guid? VendorId { get; set; }
    }
    public class ProgressPurchaseFilterPagingRequest : FilterQuery
    {
        public Guid? PurchaseTypeId { get; set; }
        public DateTime? StartExpectedDate { get; set; }
        public DateTime? EndExpectedDate { get; set; }
        public DateTime? StartPurchaseDate { get; set; }
        public DateTime? EndPurchaseDate { get; set; }
    }
    public class ProgressPurchaseExportRequest : FilterQuery
    {
        public Guid? PurchaseTypeId { get; set; }
        public DateTime? StartExpectedDate { get; set; }
        public DateTime? EndExpectedDate { get; set; }
        public DateTime? StartPurchaseDate { get; set; }
        public DateTime? EndPurchaseDate { get; set; }
        public List<HeaderColumnRequest> Header { get; set; }
    }


    public class PurchaseProductPagingRequest : FilterQuery
    {
        public int? Status { get; set; }
        public string? VendorId { get; set; }
        public string? WarehouseId { get; set; }
        public string? CurrencyCode { get; set; }
        
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Boolean? IsReturned { get; set; }
        public Boolean? IsImported { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public Guid? ContractId { get; set; }
        public string? Type { get; set; }

    }
    public class ValidateExcelPurchaseOrderDetail
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? WarehouseName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? Quantity { get; set; }
        public int? UnitPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public int? DiscountAmount { get; set; }
        public int? Tax { get; set; }
        public int? ExpectedDate { get; set; }
        public int? Note { get; set; }


    }
}
