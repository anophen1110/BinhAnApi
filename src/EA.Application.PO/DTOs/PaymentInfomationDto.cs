

using EA.Domain.PO.Models;

namespace EA.Application.PO.DTOs
{
    public class PaymentInfomationDto
    {
        public Guid Id { get; set; }
        public int? ParentType { get; set; }
        public string? ParentCode { get; set; }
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
        public Guid? FieldId { get; set; }
        public bool? IsChange { get; set; }
        public Guid? ReferenceId { get; set; }
        public string? ReferenceCode { get; set; }
        public string? ReferenceLink { get; set; }
        public List<FileDto>? Files { get; set; }
        public List<PaymentInfomationDto>? Child { get; set; }
    }
}
