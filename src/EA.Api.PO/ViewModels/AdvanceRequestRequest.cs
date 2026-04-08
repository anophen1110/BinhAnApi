using DocumentFormat.OpenXml.VariantTypes;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class AdvanceRequestPaggingRequest : FilterQuery
    {
        public int? PaymentStatus { get; set; }
    }

    public class AddAdvanceRequestRequest : DynamicObjectRequest
    {
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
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
        public Guid? VendorBankId { get; set; }
        public string? VendorBankName { get; set; }
        public string? VendorBankNumber { get; set; }
        public string? VendorBankOwner { get; set; }
        public string? DeclarationNumber { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public decimal? TotalAmountRequest { get; set; }
        public decimal? TotalAmountRequestQd { get; set; }
        public decimal? TotalAmountAdvance { get; set; }
        public decimal? TotalAmountAdvanceQd { get; set; }
        public int? Status { get; set; }
        public string? Reason { get; set; }
        public string? Note { get; set; }
        public Guid? ObjectDeclareTax { get; set; }
        public string? ObjectDeclareTaxName { get; set; }
        public int? IsWarehouse { get; set; }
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
        public string? ModuleCode { get; set; }
        public bool IsAuto { get; set; }
        public Boolean? IsUploadFile { get; set; }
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
        public List<FileRequest>? Files { get; set; }
        public List<AdvanceRequestDetailDto>? ListDetail { get; set; }
        public List<AdvanceRequestAttachRequest>? ListAttach { get; set; }
        public List<AdvanceRequestDeductionDto>? ListDeduction { get; set; }
        public List<AdvanceRequestInvoiceDto>? ListInvoice { get; set; }
    }
    public class EditAdvanceRequestRequest : AddAdvanceRequestRequest
    {
        public Guid Id { get; set; }
    }
    public class ApprovalAdvanceRequestRequest : AddAdvanceRequestRequest
    {
        public Guid Id { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
    }
    public class UpdateAdvanceRequestRequest
    {
        public Guid Id { get; set; }
        public int Status { get; set; }
        public int? PaymentStatus { get; set; }

    }

    public class UpdatePaymentAmountRequest
    {
        public Guid Id { get; set; }
        public decimal? AmountPaid { get; set; }
        public decimal? AmountPaidQd { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int? PaymentStatus { get; set; }

    }

    public class AdvanceRequestComboBox : ComboBoxRequest
    {
        [FromQuery(Name = "$organizationId")]
        public Guid? OrganizationId { get; set; }
        [FromQuery(Name = "$keyword")]
        public string? Keyword { get; set; }
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
        [FromQuery(Name = "$employeeId")]
        public Guid? EmployeeId { get; set; }
        [FromQuery(Name = "$type")]
        public int Type { get; set; }
        [FromQuery(Name = "$currency")]
        public string? Currency { get; set; }

    }
    public class UpdateRangeRequest
    {
        public List<Guid> ListId { get; set; }
        public int Status { get; set; }
        public string? Comment { get; set; }
        public Guid? OrganizationId { get; set; }
    }
    public class UpdateAdvancePayStatusRequest
    {
        public List<Guid> ListId { get; set; } = new List<Guid>();
    }
}
