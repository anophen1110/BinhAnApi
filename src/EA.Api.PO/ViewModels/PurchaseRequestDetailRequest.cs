using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class PurchaseRequestDetailRequest
    {
        public Guid? Id { get; set; }
        public Guid? PurchaseRequestId { get; set; }
        public Guid? PurchaseRequestDetailId { get; set; }
        public string? SourceType { get; set; }
        public DateTime? RequestDate { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; }
        public string? Origin { get; set; }
        public string? ProductCodeNcc { get; set; }
        public string? ProductNameNcc { get; set; }
        public string? FinishedProductName { get; set; }
        public string? SubUnitCode { get; set; }
        public string? SubUnitName { get; set; }
        public decimal? SubQuantity { get; set; }
        public string? UnitType { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public Guid? GroupUnitId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityApproved { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? ServiceFee { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Calculation { get; set; }
        public decimal? ExchangeRate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? PriorityLevel { get; set; }
        public string? SaleOrderNumber { get; set; }
        public string? Socode { get; set; }
        public Guid? SoId { get; set; }
        public string? Note { get; set; }
        public string? Description { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public decimal? QuantityStandard { get; set; }
        public decimal? StockQuantity { get; set; }
        public decimal? AvailableStockQuantity { get; set; }
        public Guid? ProjectId { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        public Guid? ManufacturerId { get; set; }
        public string? ManufacturerCode { get; set; }
        public string? ManufacturerName { get; set; }
        public int? Classify { get; set; }
        public Guid?   CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? CreatedByName { get; set; }
        public int? Status { get; set; }
        public Guid? ChooseVendorId { get; set; }
        public string? ChooseVendorCode { get; set; }
        public string? ChooseVendorName { get; set; }
        public decimal? ChooseQuantity { get; set; }
        public decimal? ChoosePrice { get; set; }
        public decimal? ChooseServiceFee { get; set; }
        public string? ChooseCurrency { get; set; }
        public Guid? ChooseBy { get; set; }
        public string? ChooseByName { get; set; }
        public DateTime? ChooseByDate { get; set; }
        public int? StatusPurchase { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public Guid? PriceListDetailId { get; set; }
        public string? PriceListName { get; set; }

        public string? AsignedEmployeeName { get; set; }
        public string? AsignedEmployeeCode { get; set; }
        public Guid? AsignedEmployeeId { get; set; }
        /// <summary>
        /// Mã sản phẩm Kh
        /// </summary>
        public string? ProductCodeKh { get; set; }
        /// <summary>
        /// Tên sản phẩm Kh
        /// </summary>
        public string? ProductNameKh { get; set; }
        /// <summary>
        /// Mã id lĩnh vực
        /// </summary>
        public Guid? SectorId { get; set; }
        /// <summary>
        /// Mã lĩnh vực
        /// </summary>
        public string? SectorCode { get; set; }
        /// <summary>
        /// Tên lĩnh vực
        /// </summary>
        public string? SectorName { get; set; }
        /// <summary>
        /// Mã id nhân viên mua hàng
        /// </summary>
        public Guid? PurchaseEmployeeId { get; set; }
        /// <summary>
        /// Mã nhân viên mua hàng
        /// </summary>
        public string? PurchaseEmployeeCode { get; set; }
        /// <summary>
        /// Tên nhân viên mua hàng
        /// </summary>
        public string? PurchaseEmployeeName { get; set; }
        public string? SpecificationCode { get; set; }
        public Guid? OrderProductId { get; set; }
        public string? File { get; set; }
    }
    public class AddPurchaseRequestDetailRequest : PurchaseRequestDetailRequest
    {
    }
    public class EditPurchaseRequestDetailRequest : PurchaseRequestDetailRequest
    {
        

    }
    public class EditMultiPRDRequest
    {
        public List<EditPurchaseRequestDetailRequest> ListEditMulti { get; set; }
        public string? TypeEdit { get; set; }
    } 
    public class ApprovalPRDRequest
    {
        public string Id { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public int? StatusPurchase { get; set; }
    }
    public class DeletePurchaseRequestDetailRequest
    {
        public Guid Id { get; set; }
      
    }
    public class PaggingPurchaseRequestDetailRequest : PagingRequest
    {
    }
    public class AddExtPurchaseRequestDetailRequest
    {
        public Guid ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public string? Origin { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? CurrencyCode { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? PriorityLevel { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public int? Status { get; set; }
        public decimal? QuantityRequest{ get; set; }
        public string? Note { get; set; }
        public decimal? QuantityApproved { get; set; }
    }
}
