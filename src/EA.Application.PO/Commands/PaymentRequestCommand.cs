using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PaymentRequestCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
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
        
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; }
        public string Payer { get; set; }
        public int? Status { get; set; }
        public int? IsPaid { get; set; }
        public string Content { get; set; }
        public string Note { get; set; }
        public decimal? TotalRequestAmount { get; set; }
        public string? File { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public List<PaymentRequestDetailDto>? ListPaymentRequestDetail { get; set; }
        public List<DeletePaymentRequestDetailDto>? ListDeleteDetail { get; set; }
    }

    public class PaymentRequestUploadFileCommand : PaymentRequestCommand
    {
        public PaymentRequestUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidPaymentRequest(IPaymentRequestRepository _context)
        {
            ValidationResult = new PaymentRequestUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PaymentRequestAddCommand : PaymentRequestCommand
    {
        public PaymentRequestAddCommand(
         Guid id,
         string code,
         Guid? vendorId,
         string vendorCode,
         string vendorName,
         Guid? vendorBankId,
         Guid? vendorAddressId,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         DateTime? requestDate,
         DateTime? expectedPaymentDate,
         string currencyCode,
         string currencyName,
         decimal? exchangeRate,
         string? calculation,
         Guid? paymentMethodId,
         string paymentMethodName,
         string payer,
         int? status,
         string content,
         string note,
         decimal? totalRequestAmount,
         string? file,
        List<PaymentRequestDetailDto>? listPaymentRequestDetail)
        {
            Id = id;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorBankId = vendorBankId;
            VendorAddressId = vendorAddressId;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            RequestDate = requestDate;
            ExpectedPaymentDate = expectedPaymentDate;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            PaymentMethodId = paymentMethodId;
            PaymentMethodName = paymentMethodName;
            Payer = payer;
            Content = content;
            Note = note;
            Status = status;
            TotalRequestAmount = totalRequestAmount;
            File = file;
            ListPaymentRequestDetail = listPaymentRequestDetail;
        }
        public bool IsValidPaymentRequest(IPaymentRequestRepository _context)
        {
            ValidationResult = new PaymentRequestAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PaymentRequestEditCommand : PaymentRequestCommand
    {
        public PaymentRequestEditCommand(
         Guid id,
         string code,
         Guid? vendorId,
         string vendorCode,
         string vendorName,
         Guid? vendorBankId,
         Guid? vendorAddressId,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         DateTime? requestDate,
         DateTime? expectedPaymentDate,
         string currencyCode,
         string currencyName,
         decimal? exchangeRate,
         string? calculation,
         Guid? paymentMethodId,
         string paymentMethodName,
         string payer,
         int? status,
         string content,
         string note,
         Guid? approveBy,
         DateTime? approveDate,
         string? approveByName,
         string? approveComment,
         decimal? totalRequestAmount,
         string? file,
         List<PaymentRequestDetailDto>? listPaymentRequestDetail,
         List<DeletePaymentRequestDetailDto>? listDeleteDetail
         )
        {
            Id = id;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorBankId = vendorBankId;
            VendorAddressId = vendorAddressId;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            RequestDate = requestDate;
            ExpectedPaymentDate = expectedPaymentDate;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            PaymentMethodId = paymentMethodId;
            PaymentMethodName = paymentMethodName;
            Payer = payer;
            Content = content;
            Note = note;
            TotalRequestAmount = totalRequestAmount;
            Status = status;
            ApproveBy = approveBy;
            ApproveDate = approveDate;
            ApproveByName = approveByName;
            ApproveComment = approveComment;
            File = file;
            ListPaymentRequestDetail = listPaymentRequestDetail;
            ListDeleteDetail = listDeleteDetail;
        }
        public bool IsValidPaymentRequest(IPaymentRequestRepository _context)
        {
            ValidationResult = new PaymentRequestEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PaymentRequestDeleteCommand : PaymentRequestCommand
    {
        public PaymentRequestDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPaymentRequest(IPaymentRequestRepository _context)
        {
            ValidationResult = new PaymentRequestDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PaymentRequestConfirmPaymentCommand : PaymentRequestCommand
    {
        public PaymentRequestConfirmPaymentCommand(Guid id)
        {
            Id = id;
        }
    }
    public class PaymentRequestProcessCommand : PaymentRequestCommand
    {
        public PaymentRequestProcessCommand(
             Guid id,
             DateTime? approveDate,
             Guid? approveBy,
             string? approveByName,
             string? approveComment,
             int? status
          )
        {
            Id = id;
            ApproveDate = approveDate;
            ApproveBy = approveBy;
            ApproveByName = approveByName;
            ApproveComment = approveComment;
            Status = status;
        }
    }
   
}
