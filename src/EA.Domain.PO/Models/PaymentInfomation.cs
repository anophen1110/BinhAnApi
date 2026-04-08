#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class PaymentInfomation : Entity, IAggregateRoot
    {
        public PaymentInfomation()
        {
            PaymentInfomations = new HashSet<PaymentInfomation>();
        }
        public string? Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? RecordId { get; set; }
        public string? RecordCode { get; set; }
        public string? TypeRecord { get; set; }
        public int? Type { get; set; }
        public DateTime? Date { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? AccBankReceiveId { get; set; }
        public string? AccBankReceiveName { get; set; }
        public string? AccBankReceiveNumber { get; set; }
        public Guid? BankId { get; set; }
        public string? BankCode { get; set; }
        public string? BankName { get; set; }
        public string? BankBranch { get; set; }
        public string? BankShortName { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Calculation { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Reason { get; set; }
        public decimal? Amount { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? CreatedByName { get; set; }
        public Guid? PaymentInfomationId { get; set; }
        public string? File { get; set; }
        public virtual PaymentInfomation PaymentInfo { get; set; } = null!;
        public virtual ICollection<PaymentInfomation> PaymentInfomations { get; set; }
    }
    public class AmountPaymentInfomation
    {
        public decimal? TongThu { get; set; }
        public decimal? TongChi { get; set; }
    }
}
