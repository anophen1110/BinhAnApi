#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Chi tiết đề nghị mua
    /// </summary>
    public partial class PurchaseRequestDetail : Entity, IAggregateRoot
    {
        public PurchaseRequestDetail()
        {
            PurchaseRequestMappingOrders = new HashSet<PurchaseRequestMappingOrder>();
        }

        public Guid Id { get; set; }
        public Guid PurchaseRequestDetailId { get; set; }
        public Guid PurchaseRequestId { get; set; }
        public string? SourceType { get; set; }
        public DateTime? RequestDate { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; }
        public string? Origin { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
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
        /// <summary>
        /// Số lượng đề nghị
        /// </summary>
        public decimal? Quantity { get; set; }
        /// <summary>
        /// Số lượng duyệt
        /// </summary>
        public decimal? QuantityApproved { get; set; }
        /// <summary>
        /// Đơn giá trước VAT
        /// </summary>
        public decimal? UnitPrice { get; set; }
        public decimal? ServiceFee { get; set; }
        public decimal? Amount { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Calculation { get; set; }
        public decimal? ExchangeRate { get; set; }
        /// <summary>
        /// Ngày cần hàng
        /// </summary>
        public DateTime? DeliveryDate { get; set; }
        /// <summary>
        /// Mức độ ưu tiên: 0--Bình thường, 1--Gấp
        /// </summary>
        public int? PriorityLevel { get; set; }
        public string? Socode { get; set; }
        public string? SaleOrderNumber { get; set; }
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
        public Guid? CustomerId { get; set; }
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
        public string? ChooseCurrency { get; set; }
        public decimal? ChooseServiceFee { get; set; }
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

        public virtual PurchaseRequest PurchaseRequest { get; set; } = null!;
        public virtual ICollection<PurchaseRecommendDetail> PurchaseRecommendDetails { get; set; }
        public virtual ICollection<PurchaseRequestMappingOrder> PurchaseRequestMappingOrders { get; set; }
    }
    public partial class PurchaseRequestDetailPaging : PurchaseRequestDetail
    {
        public Guid Id { get; set; }
        public Guid PurchaseRequestDetailId { get; set; }
        public Guid PurchaseRequestId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string Product
        {
            get
            {
                return ProductCode + " - " + ProductName;
            }
        }
        public string? Origin { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        /// <summary>
        /// Số lượng đề nghị
        /// </summary>
        public decimal? Quantity { get; set; }
        /// <summary>
        /// Số lượng duyệt
        /// </summary>
        public decimal? QuantityApproved { get; set; }
        /// <summary>
        /// Đơn giá trước VAT
        /// </summary>
        public decimal? UnitPrice { get; set; }
        public decimal? ServiceFee { get; set; }
        public decimal? Amount
        {
            get
            {
                return QuantityApproved == null ? (decimal)Quantity * UnitPrice + ServiceFee : (decimal)QuantityApproved * UnitPrice + ServiceFee;
            }
        }
        public string? CurrencyCode { get; set; }
        /// <summary>
        /// Ngày cần hàng
        /// </summary>
        public DateTime? DeliveryDate { get; set; }
        /// <summary>
        /// Mức độ ưu tiên: 0--Bình thường, 1--Gấp
        /// </summary>
        public int? PriorityLevel { get; set; }
        public string? Socode { get; set; }
        public Guid? SoId { get; set; }
        public string? Note { get; set; }
        public string? Description { get; set; }

        //
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        //

        //public Guid? ObjectId { get; set; }
        //public string ObjectCode { get; set; }
        //public string ObjectName { get; set; }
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
        public string? ChooseCurrency { get; set; }
        public decimal? ChooseServiceFee { get; set; }
        public decimal? ChooseAmount
        {
            get
            {
                return (decimal)(ChooseQuantity ?? 0) * ChoosePrice + (ChooseServiceFee ?? 0);
            }
        }
        public Guid? ChooseBy { get; set; }
        public string? ChooseByName { get; set; }
        public DateTime? ChooseByDate { get; set; }
        public int? StatusPurchase { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public Guid RequestId { get; set; }
        public string RequestCode { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? RequestByName { get; set; }
        public DateTime? RequestCreatedDate { get; set; }
        public int? RequestStatus { get; set; }
        public bool? IsCreatedOrder { get; set; }
        public Guid? PriceListDetailId { get; set; }
        public string? PriceListName { get; set; }
        //Trạng thái đặt hàng: 0-Chưa, 1- Đã đặt
        public int? OrderStatus { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }

        public string? ProductCodeNcc { get; set; }
        public string? ProductNameNcc { get; set; }
        public string? PurchaseContent { get; set; }
        public Guid? PurchaseContentId { get; set; }

    }
}
