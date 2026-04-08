#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách trạng thái
    /// </summary>
    public partial class AdvanceRequestDetail : Entity, IAggregateRoot
    {
        public Guid AdvanceRequestId { get; set; }
        public string? AdvanceRequestCode { get; set; }
        public Guid? VoucherTypeId { get; set; }
        public string? VoucherTypeCode { get; set; }
        public string? VoucherTypeName { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        /// <summary>
        /// Loại đối tượng (0: NCC/1: Nhân viên)
        /// </summary>
        public int? TypeObject { get; set; }
        /// <summary>
        /// Mã id của đối tượng nhận tiền
        /// </summary>
        public Guid? ObjectId { get; set; }
        /// <summary>
        /// Mã đối tượng tiền
        /// </summary>
        public string? ObjectCode { get; set; }
        /// <summary>
        /// Tên đối tượng nhận tiền
        /// </summary>
        public string? ObjectName { get; set; }
        public Guid? VendorBankId { get; set; }
        public string? VendorBankName { get; set; }
        public string? VendorBankNumber { get; set; }
        public string? VendorBankOwner { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountPayment { get; set; }
        public decimal? AmountOk { get; set; }
        public decimal? RequestAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? RequestAmountQd { get; set; }
        public decimal? AdvanceAmountQd { get; set; }
        public decimal? AmountPaid { get; set; }
        /// <summary>
        /// Số tiền đã thanh toán quy đổi
        /// </summary>
        public decimal? AmountPaidQd { get; set; }
        /// <summary>
        /// 1: %, 2: Giá trị
        /// </summary>
        public int? RequestType { get; set; }
        public decimal? RequestPercent { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? CurrencyCode { get; set; }
        public string Note { get; set; }
        public int? Status { get; set; }
        public string? ImportCode { get; set; }
        /// <summary>
        /// Đề nghị xuất hóa đơn
        /// </summary>
        public Guid? InvoiceId { get; set; }
        public string? InvoiceCode { get; set; }
        /// <summary>
        /// Ngày đề nghị
        /// </summary>
        public DateTime? InvoiceDate { get; set; }
        /// <summary>
        /// Mẫu số hóa đơn
        /// </summary>
        public string? InvoiceForm { get; set; }
        /// <summary>
        /// Ký hiệu hóa đơn
        /// </summary>
        public string? InvoiceSymbol { get; set; }
        /// <summary>
        /// Loại chi phí : thuế , phí hải quan v.v
        /// </summary>
        public int? CostType { get; set; }
        /// <summary>
        /// Số tờ khai
        /// </summary>
        public string? InvoiceReceive { get; set; }
        /// <summary>
        /// Ngày tờ khai
        /// </summary>
        public DateTime? DeclarationDate { get; set; }
        /// <summary>
        /// Số vận đơn
        /// </summary>
        public string BillNumber { get; set; }
        /// <summary>
        /// Mã id của chi phí
        /// </summary>
        public Guid? CostId { get; set; }
        /// <summary>
        /// Mã chi phí
        /// </summary>
        public string? CostCode { get; set; }
        /// <summary>
        /// Tên chi phí
        /// </summary>
        public string? CostName { get; set; }
        /// <summary>
        /// Mã id đơn vị cung cấp dịch vụ
        /// </summary>
        public Guid? ServiceProviderId { get; set; }
        /// <summary>
        /// Mã đơn vị cung cấp dịch vụ
        /// </summary>
        public string? ServiceProviderCode { get; set; }
        /// <summary>
        /// Tên đơn vị cung cấp dịch vụ
        /// </summary>
        public string? ServiceProviderName { get; set; }
        public string? SaleOrderNumber { get; set; }
        public string? SoCode { get; set; }
        public Guid? SoId { get; set; }
        public int? SortOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string TextField1 { get; set; }
        public string TextField2 { get; set; }
        public string TextField3 { get; set; }
        public string TextField4 { get; set; }
        public string TextField5 { get; set; }
        public string TextField6 { get; set; }
        public string TextField7 { get; set; }
        public string TextField8 { get; set; }
        public string TextField9 { get; set; }
        public string TextField10 { get; set; }
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public bool? BitField1 { get; set; }
        public bool? BitField2 { get; set; }
        public bool? BitField3 { get; set; }
        public int? TypeDetail { get; set; }
        /// <summary>
        /// HRM: Phiếu tạm ứng
        /// </summary>
        public Guid? VoucherId { get; set; }
        public string? VoucherCode { get; set; }
        /// <summary>
        /// HRM: Chi tiết phiếu tạm ứng
        /// </summary>
        public Guid? AdvancePayDetailId { get; set; }
        /// <summary>
        /// Nội dung
        /// </summary>
        public string? Content { get; set; }
        /// <summary>
        /// Ngân hàng
        /// </summary>
        public Guid? BankId { get; set; }
        public string? BankName { get; set; }
        public string? File { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual AdvanceRequest AdvanceRequest { get; set; } = null!;
    }
}
