#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Đề nghị tạm ứng
    /// </summary>
    public partial class AdvanceRequest : DynamicObject, IAggregateRoot
    {
        public AdvanceRequest()
        {
            AdvanceRequestDetails = new HashSet<AdvanceRequestDetail>();
            AdvanceRequestDeductions = new HashSet<AdvanceRequestDeduction>();
            AdvanceRequestInvoices = new HashSet<AdvanceRequestInvoice>();
        }
        public Guid OrganizationId { get; set; }
        public string Code { get; set; }
        /// <summary>
        /// 0: tạm ứng, 1: thanh toán, 2 thuế, 3 đề nghị thanh toán chi phí (các phân hệ khác ghi rõ loại chi phí ra) (HRM 5: tạm ứng, 6: thanh toán, 7: hoàn ứng)
        /// </summary>
        public int? Type { get; set; }
        /// <summary>
        /// 2 - Phiếu HRM
        /// </summary>
        public int? TypeAdvanceRequest { get; set; }
        /// <summary>
        /// Hình thức mua
        /// </summary>
        public int? PurchaseForm { get; set; }
        /// <summary>
        /// Ngày đề nghị, đăng ký
        /// </summary>
        public DateTime? RequestDate { get; set; }
        /// <summary>
        /// Ngày thanh toán dự kiến, hoàn ứng dự kiến, hoàn ứng
        /// </summary>
        public DateTime? AdvanceDate { get; set; }
        /// <summary>
        /// Ngày tạm ứng
        /// </summary>
        public DateTime? DeliveryDate { get; set; }
        /// <summary>
        /// Ngày thanh toán
        /// </summary>
        public DateTime? PaymentDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        /// <summary>
        /// Ngân hàng
        /// </summary>
        public Guid? VendorBankId { get; set; }
        /// <summary>
        /// Tên ngân hàng
        /// </summary>
        public string? VendorBankName { get; set; }
        /// <summary>
        /// Số tài khoản
        /// </summary>
        public string? VendorBankNumber { get; set; }
        /// <summary>
        /// Chủ tài khoản
        /// </summary>
        public string? VendorBankOwner { get; set; }
        /// <summary>
        /// Số tờ khai
        /// </summary>
        public string? DeclarationNumber { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public Guid? CurrencyId { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        /// <summary>
        /// Số tài khoản
        /// </summary>
        public string? AccountNumber { get; set; }
        /// <summary>
        /// Chủ tài khoản
        /// </summary>
        public string? AccountName { get; set; }
        public Guid? PaymentMethodId { get; set; }
        //public string PaymentMethodCode { get; set; }
        /// <summary>
        /// Phương thức thanh toán
        /// </summary>
        //public string PaymentMethodName { get; set; }
        /// <summary>
        /// Trạng thái: 0-Nháp, 1-Chờ phê duyệt, 2-Đã duyệt,3-Đã hủy
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// Trạng thái thanh toán:0:Chưa thanh toán;1:Đã than toán 1 phần;2:Đã thanh toán
        /// </summary>
        public int? PaymentStatus { get; set; }
        /// <summary>
        /// Trạng thái hoàn ứng: 0: Chưa hoàn ứng;; 1:Đã hoàn ứng 1 phần; 2: Đã hoàn ứng
        /// </summary>
        public int? Complete { get; set; }
        /// <summary>
        /// Lý do
        /// </summary>
        public string? Reason { get; set; }
        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
        /// <summary>
        /// Đối tượng kê khai thuế
        /// </summary>
        public Guid? ObjectDeclareTax { get; set; }
        /// <summary>
        /// Tên đối tượng kê khai thuế
        /// </summary>
        public string? ObjectDeclareTaxName { get; set; }
        /// <summary>
        /// 1: Tạo từ phiếu nhập kho;0: Không tạo từ phiếu nhập kho
        /// </summary>
        public int? IsWarehouse { get; set; }
        /// <summary>
        /// HRM: Tổng tiền để nghị/thanh toán
        /// </summary>
        public decimal? TotalAmountRequest { get; set; }
        public decimal? TotalAmountRequestQd { get; set; }
        /// <summary>
        /// HRM: Tổng tiền đã để nghị/thanh toán
        /// </summary>
        public decimal? TotalAmountAdvance { get; set; }
        public decimal? TotalAmountAdvanceQd { get; set; }
        /// <summary>
        /// Số tiền đã thanh toán
        /// </summary>
        public decimal? AmountPaid { get; set; }
        /// <summary>
        /// Số tiền đã thanh toán quy đổi
        /// </summary>
        public decimal? AmountPaidQd { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? File { get; set; }
        /// <summary>
        /// Mã trạng thái
        /// </summary>
        public string? CurrentProcessCode { get; set; }
        /// <summary>
        /// Tên trạng thái
        /// </summary>
        public string? CurrentProcessName { get; set; }
        /// <summary>
        /// Tên người xử lý
        /// </summary>
        public string? Approver { get; set; }
        /// <summary>
        /// LoginId của người xử lý
        /// </summary>
        public string? ApproverId { get; set; }
        /// <summary>
        /// LoginId ucra người có quyền nhìn thấy phiếu
        /// </summary>
        public string? WatcherId { get; set; }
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
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        /// <summary>
        /// Số tiền còn phải thanh toán
        /// </summary>
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        /// <summary>
        /// Mức độ ưu tiên
        /// </summary>
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public bool? BitField1 { get; set; }
        public bool? BitField2 { get; set; }
        public bool? BitField3 { get; set; }
        public Guid? PositionId { get; set; }
        public string PositionName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        /// <summary>
        /// Chọn phiếu - HRM
        /// </summary>
        public string Voucher { get; set; }
        /// <summary>
        /// Loại tạm ứng
        /// </summary>
        public int? AdvanceType { get; set; }
        /// <summary>
        /// Hình thức tạm ứng, thanh toán
        /// </summary>
        public int? Form { get; set; }
        /// <summary>
        /// Loại phiếu
        /// </summary>
        public int? TypeVoucher { get; set; }
        public int? PayStatus { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }
        public virtual ICollection<AdvanceRequestDetail> AdvanceRequestDetails { get; set; }
        public virtual ICollection<AdvanceRequestAttach> AdvanceRequestAttaches { get; set; } = new List<AdvanceRequestAttach>();
        public virtual ICollection<AdvanceRequestDeduction> AdvanceRequestDeductions { get; set; }
        public virtual ICollection<AdvanceRequestInvoice> AdvanceRequestInvoices { get; set; }
    }
}
