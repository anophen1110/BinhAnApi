using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class PaymentInfomationRequest
    {
        public Guid? Id { get; set; }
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
        public Guid? PaymentInfomationId { get; set; }
        public bool? IsChange { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsAuto { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<FileRequest>? Files { get; set; }
        public List<PaymentInfomationRequest>? Child { get; set; }
    }
    public class AddPaymentInfomationRequest : PaymentInfomationRequest
    {
        public List<PaymentInfomationDto> List { get; set; }
    }
    public class EditPaymentInfomationRequest
    {
        public Guid Id { get; set; }
        public string ModuleCode { get; set; }
        public List<PaymentInfomationDto> List { get; set; }
    }
}
