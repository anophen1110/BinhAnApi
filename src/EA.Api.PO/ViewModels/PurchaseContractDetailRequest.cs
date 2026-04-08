namespace EA.Api.PO.ViewModels
{
    public class PurchaseContractDetailRequest
    {
        public Guid? ContractId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string? ProductImage { get; set; }
        public Guid? OriginId { get; set; }
        public string? OriginName { get; set; }
        public string? Origin { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public Guid? UnitId { get; set; }
        public Guid? GroupUnitId { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountAmountDistribution { get; set; }
        public decimal? TaxRate { get; set; }
        public string? Tax { get; set; }
        public decimal? AmountTax { get; set; }
        public decimal? AmountTaxQd { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string? Note { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? PurchaseRequestDetailId { get; set; }
        public Guid? PurchaseRequestDetailIdOrigin { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public Guid? PriceListDetailId { get; set; }
        public string? PriceListName { get; set; }
        public Guid? ContractDetailId { get; set; }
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
        public string? SubUnitCode { get; set; }
        public string? SubUnitName { get; set; }
        public decimal? SubQuantity { get; set; }
        public decimal? Mass { get; set; }
        public decimal? UnitPriceDepartment { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountQd { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalAmountQd { get; set; }
        public decimal? UnitPriceNegotiate { get; set; }
        public DateTime? RequestDate { get; set; }
        public Guid? CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid? OrderDetailId { get; set; }
        public string? SaleOrderNumber { get; set; }
        public string? SoCode { get; set; }
        public Guid? SoId { get; set; }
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
    public class AddPurchaseContractDetailRequest : PurchaseContractDetailRequest
    {
        public Guid? Id { get; set; }
        public Guid? ContractId { get; set; }
        public string? FinishedProductName { get; set; }

    }
    public class EditPurchaseContractDetailRequest : PurchaseContractDetailRequest
    {
        public Guid? Id { get; set; }
        public Guid? ContractId { get; set; }
        public string? FinishedProductName { get; set; }

    }
    public class DeletePurchaseContractDetailRequest
    {
        public Guid Id { get; set; }
    }
    public class PaggingPurchaseContractDetailRequest : PagingRequest
    {
    }
    public class ValidateExcelPurchaseContractDetail
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public Guid OrganizationId { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? Quantity { get; set; }
        public int? UnitPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public int? DiscountAmount { get; set; }
        public int? Tax { get; set; }
        public int? Note { get; set; }
    }
}
