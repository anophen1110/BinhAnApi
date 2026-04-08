

using EA.Domain.PO.Models;
using EA.NetDevPack.Utilities;
using System.Data.SqlTypes;

namespace EA.Application.PO.DTOs
{
    public class PaymentRequestDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorImage { get; set; }
        public Guid? VendorBankId { get; set; }
        public string? VendorBankName { get; set; }
        public string? VendorBankNumber { get; set; }
        public string? VendorBankOwner { get; set; }
        public string? VendorBank { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? VendorAddress { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Employee { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeImage { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ExpectedPaymentDate { get; set; }
        
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public decimal? TotalMoneyRequest { get; set; }
        public decimal? TotalRequestAmount { get; set; }
        public decimal? TotalAmountPaid { get; set; }
        public string? Payer { get; set; }
        public int? Status { get; set; }
        public int? PaymentStatus { get; set; }
        public int? IsPaid { get; set; }
        public string? Content { get; set; }
        public string? Note { get; set; }
        public List<FileDto>? Files { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? TotalAmountString { get; set; }
        public string? TotalAmountPaidString { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedByName { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? TotalRequestAmountText { get; set; }
        public ICollection<PaymentRequestDetailDto>? PaymentRequestDetail { get; set; }
        public ICollection<PaymentInfomationDto>? PaymentInfomation { get; set; }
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
        public string? ExpectedPaymentDateString
        {
            get
            {
                if (ExpectedPaymentDate != null)
                    return Convert.ToDateTime(ExpectedPaymentDate).ToString("dd/MM/yyyy");
                else
                    return "";
            }
        }
    }
}
