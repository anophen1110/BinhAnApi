using EA.NetDevPack.Utilities;
using MassTransit.Components;

namespace EA.Application.PO.DTOs
{
    public class AdvanceRequestDetailDto
    {
        public Guid Id { get; set; }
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
        public string? AccountNumber { get; set; }
        public string? AccountName { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountExchange { get; set; }
        public decimal? AmountPayment { get; set; }
        public decimal? AmountOk { get; set; }
        public decimal? RequestAmount { get; set; }
        //Tổng tiền đã đề nghị của đơn mua hàng
        public decimal? RequestedAmount { get; set; }
        public decimal? RequestedAmountExchange { get; set; }
        public decimal? RequestAmountExchange { get; set; }
        public decimal? AdvanceAmountExchange { get; set; }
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
        public int? STT { get; set; }
        public decimal? RequestPercent { get; set; }
        public Guid? CurrencyId { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? Note { get; set; }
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
        public string? BillNumber { get; set; }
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
        public int? SortOrder { get; set; }
        public string? SaleOrderNumber { get; set; }
        public string? SoCode { get; set; }
        public Guid? SoId { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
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
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public bool? BitField1 { get; set; }
        public bool? BitField2 { get; set; }
        public bool? BitField3 { get; set; }
        public string? PurchaseDateString
        {
            get
            {
                if (PurchaseDate != null)
                    return Convert.ToDateTime(PurchaseDate).ToString("dd/MM/yyyy HH:mm");
                else
                    return "";
            }
        }
        public string? AmountString
        {
            get
            {
                return Amount == 0 ? "0" : FormatNumber.AddPeriod(Amount, 2);
            }
        }
        public string? AdvanceAmountString
        {
            get
            {
                return AdvanceAmount == 0 ? "0" : FormatNumber.AddPeriod(AdvanceAmount, 2);
            }
        }
        public string? RequestPercentString
        {
            get
            {
                return RequestPercent == 0 ? "0" : FormatNumber.AddPeriod(RequestPercent, 2);
            }
        }
        public string? RequestAmountString
        {
            get
            {
                return RequestAmount == 0 ? "0" : FormatNumber.AddPeriod(RequestAmount, 2);
            }
        }
        public decimal? PaidAmount { get; set; }
        public string? PaidAmountString
        {
            get
            {
                return PaidAmount == 0 ? "0" : FormatNumber.AddPeriod(PaidAmount, 2);
            }
        }
        public int? TypeDetail { get; set; }
        public Guid? VoucherId { get; set; }
        public string? VoucherCode { get; set; }
        public Guid? AdvancePayDetailId { get; set; }
        public string? Content { get; set; }
        public Guid? BankId { get; set; }
        public string? BankName { get; set; }
        public string? File { get; set; }

    }
}
