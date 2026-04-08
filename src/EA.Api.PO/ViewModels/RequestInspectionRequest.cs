using EA.Application.PO.DTOs;

namespace EA.Api.PO.ViewModels
{
    public class AddRequestInspectionRequest
    {
        public Guid Id { get; set; }

        public Guid OrganizationId { get; set; }

        /// <summary>
        /// Số phiếu
        /// </summary>
        public string Code { get; set; } = null!;

        /// <summary>
        /// Số đơn mua hàng
        /// </summary>
        public Guid? PurchaseOrderId { get; set; }

        /// <summary>
        /// Loại phiếu, 0: Nhập mua
        /// </summary>
        public int? Type { get; set; }

        /// <summary>
        /// Người yêu cầu
        /// </summary>
        public Guid? RequestEmployeeId { get; set; }

        public string? RequestEmployeeCode { get; set; }

        public string? RequestEmployeeName { get; set; }

        /// <summary>
        /// Đối tượng
        /// </summary>
        public Guid? ObjectId { get; set; }

        public string? ObjectCode { get; set; }

        public string? ObjectName { get; set; }

        /// <summary>
        /// Ngày yêu cầu
        /// </summary>
        public DateTime? RequestDate { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// Người giao hàng
        /// </summary>
        public string? DeliveryEmployee { get; set; }

        /// <summary>
        /// Số hóa đơn
        /// </summary>
        public string? InvoiceNumber { get; set; }

        /// <summary>
        /// Ngày hóa đơn
        /// </summary>
        public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Kho nhập
        /// </summary>
        public Guid? WarehouseId { get; set; }

        public string? WarehouseCode { get; set; }

        public string? WarehouseName { get; set; }

        /// <summary>
        /// Tiền tệ
        /// </summary>
        public string? CurrencyCode { get; set; }

        /// <summary>
        /// Tỉ giá
        /// </summary>
        public decimal? ExchangeRate { get; set; }

        public string? Calculation { get; set; }

        /// <summary>
        /// Số tờ khai
        /// </summary>
        public string? DeclarationNumber { get; set; }

        /// <summary>
        /// Mức độ ưu tiên
        /// </summary>
        public int? Priority { get; set; }

        /// <summary>
        /// Đối tượng kê khai thuế
        /// </summary>
        public string? ObjectDeclareTax { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Kiểm tra tất cả
        /// </summary>
        public bool? CheckAll { get; set; }
        public List<FileRequest>? Files { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public Guid? UpdatedBy { get; set; }

        public string? CreatedByName { get; set; }

        public string? UpdatedByName { get; set; }

        public List<RequestInspectionDetailDto> Details { get; set; }
    }
    public class EditRequestInspectionRequest : AddRequestInspectionRequest
    {
        public string Id { get; set; }
    }
}
