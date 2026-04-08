using EA.Domain.PO.Models;
using EA.NetDevPack.Utilities;

namespace EA.Application.PO.DTOs
{
    public class AdvanceRequestDto: DynamicObjectDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string Code { get; set; } = null!;
        /// <summary>
        /// 0: tạm ứng, 1: thanh toán
        /// </summary>
        public int? Type { get; set; }
        public int? TypeAdvanceRequest { get; set; }
        public int? PurchaseForm { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? AdvanceDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorImage { get; set; }
        public Guid? VendorBankId { get; set; }
        public string? VendorBankName { get; set; }
        public string? VendorBankNumber { get; set; }
        public string? VendorBankOwner { get; set; }
        public string? VendorBank { get; set; }
        public string? DeclarationNumber { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Employee { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeImage { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public int? Status { get; set; }
        public int? PaymentStatus { get; set; }
        public int? Complete { get; set; }
        public string? Reason { get; set; }
        public string? Note { get; set; }
        public Guid? ObjectDeclareTax { get; set; }
        public string? ObjectDeclareTaxName { get; set; }
        public int? IsWarehouse { get; set; }
        public List<FileDto>? Files { get; set; }
        public decimal? TotalAmountRequest { get; set; }
        public decimal? TotalAmountRequestQd { get; set; }
        public string? TotalAmountRequestQdText { get; set; }
        public decimal? TotalAmountAdvance { get; set; }
        public decimal? TotalAmountAdvanceQd { get; set; }
        public decimal? AmountPaid { get; set; }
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
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public bool? BitField1 { get; set; }
        public bool? BitField2 { get; set; }
        public bool? BitField3 { get; set; }
        public string? TotalRequestAmountText { get; set; }
        public decimal? TotalRequestAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalPaidAmount { get; set; }
        public decimal? TotalAdvanceAmount { get; set; }
        public string? TotalPaidAmountString
        {
            get
            {
                return FormatNumber.AddPeriod(TotalPaidAmount, 2);
            }
        }
         public string? TotalAmountString
        {
            get
            {
                return FormatNumber.AddPeriod(TotalAmount, 2);
            }
        }
        public string? TotalAdvanceAmountString
        {
            get
            {
                return FormatNumber.AddPeriod(TotalAdvanceAmount, 2);
            }
        }
        public string? TotalRequestAmountString
        {
            get
            {
                return FormatNumber.AddPeriod(TotalRequestAmount, 2);
            }
        }
        public string? RequestDateString
        {
            get
            {
                if (RequestDate != null)
                    return Convert.ToDateTime(RequestDate).ToString("dd/MM/yyyy HH:mm");
                else
                    return "";
            }
        }

        public string? AdvanceDateString
        {
            get
            {
                if (AdvanceDate != null)
                    return Convert.ToDateTime(AdvanceDate).ToString("dd/MM/yyyy");
                else
                    return "";
            }
        }
        public Guid? PositionId { get; set; }
        public string? PositionName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Voucher { get; set; }
        public int? AdvanceType { get; set; }
        public int? Form { get; set; }
        public int? TypeVoucher { get; set; }
        public int? PayStatus { get; set; }
        public DateTime? DeliveryDate { get; set; }

        public virtual ICollection<AdvanceRequestDetailDto> AdvanceRequestDetails { get; set; }
        public virtual ICollection<AdvanceRequestAttachDto> AdvanceRequestAttachs { get; set; }
        public virtual ICollection<AdvanceRequestDeductionDto>? AdvanceRequestDeductions { get; set; }
        public virtual ICollection<AdvanceRequestInvoiceDto>? AdvanceRequestInvoices { get; set; }
        public ICollection<PaymentInfomationDto>? PaymentInfomation { get; set; }
    }
}