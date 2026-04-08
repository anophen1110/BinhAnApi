using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using System.Data.SqlTypes;

namespace EA.Api.PO.ViewModels
{
    public class PaymentRequestPaggingRequest : FilterQuery
    {
        public Guid? VendorId { get; set; }
        public int? PaymentStatus { get; set; }
    }
    public class PaymentRequestRequest
    {

        public string? Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorBankId { get; set; }
        public Guid? VendorAddressId { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ExpectedPaymentDate { get; set; }
        
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodName { get; set; }
        public string? Payer { get; set; }
        public int? Status { get; set; }
        public int? IsPaid { get; set; }
        public string? Content { get; set; }
        public string? Note { get; set; }
        public decimal? TotalAmountRequest { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsAuto { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<FileRequest>? Files { get; set; }

    }
    public class AddPaymentRequestRequest : PaymentRequestRequest
    {
        public List<AddPaymentRequestDetailRequest>? ListDetail { get; set; }
    }
    public class EditPaymentRequestRequest : PaymentRequestRequest
    {
        public string Id { get; set; }
        public List<EditPaymentRequestDetailRequest>? ListDetail { get; set; }
        public List<DeletePaymentRequestDetailRequest>? ListDeleteDetail { get; set; }
    }
    public class ProcessPaymentRequestRequest
    {
        public string Id { get; set; }
        public string? ApproveComment { get; set; }
        public int? Status { get; set; }
    }
}
