using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using MassTransit.Internals.GraphValidation;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PurchaseDiscountCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string PurchaseOrderCode { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string Note { get; set; }
        public int? Status { get; set; }
        public DateTime? DiscountDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string ApproveByName { get; set; }
        public string ApproveComment { get; set; }
        public string? File { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<PurchaseDiscountProductDto>? ListDetail { get; set; }
        public List<DeleteByIdDto>? ListDeleteDetail { get; set; }

    }

    public class PurchaseDiscountUploadFileCommand : PurchaseDiscountCommand
    {
        public PurchaseDiscountUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidPurchaseDiscount(IPurchaseDiscountRepository _context)
        {
            ValidationResult = new PurchaseDiscountUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseDiscountAddCommand : PurchaseDiscountCommand
    {
        public PurchaseDiscountAddCommand(
         Guid id,
         string code,
         Guid? vendorId,
         string? vendorCode, 
         string? vendorName,
         Guid? vendorAddressId,
         string purchaseOrderCode,
         Guid? purchaseOrderId,
         string currencyCode,
         string currencyName,
         decimal? exchangeRate,
         string? calculation,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         string note,
         int? status,
         DateTime? discountDate,
         string? file,  
         List<PurchaseDiscountProductDto>? listDetail)
        {
            Id = id;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorAddressId = vendorAddressId;
            PurchaseOrderCode = purchaseOrderCode;
            PurchaseOrderId = purchaseOrderId;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            Note = note;
            Status = status;
            File = file;
            DiscountDate = discountDate;
            ListDetail = listDetail;
        }
        public bool IsValidPurchaseDiscount(IPurchaseDiscountRepository _context)
        {
            ValidationResult = new PurchaseDiscountAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseDiscountEditCommand : PurchaseDiscountCommand
    {
        public PurchaseDiscountEditCommand(
         Guid id,
         string code,
         Guid? vendorId,
         string? vendorCode,
         string? vendorName,
         Guid? vendorAddressId,
         string purchaseOrderCode,
         Guid? purchaseOrderId,
         string currencyCode,
         string currencyName,
         decimal? exchangeRate,
         string? calculation,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         string note,
         int? status,
         DateTime? discountDate,
         string? file,
         List<PurchaseDiscountProductDto>? listDetail,
         List<DeleteByIdDto>? listDeleteDetail)
        {
            Id = id;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorAddressId = vendorAddressId;
            PurchaseOrderCode = purchaseOrderCode;
            PurchaseOrderId = purchaseOrderId;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            Note = note;
            Status = status;
            DiscountDate = discountDate;
            File = file;
            ListDetail = listDetail;
            ListDeleteDetail = listDeleteDetail;
        }
        public bool IsValidPurchaseDiscount(IPurchaseDiscountRepository _context)
        {
            ValidationResult = new PurchaseDiscountEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseDiscountDuplicateCommand : PurchaseDiscountCommand
    {
        public Guid PurchaseDiscountId { get; set; }
        public PurchaseDiscountDuplicateCommand(
            Guid id,
            Guid purchaseDiscountId,
            string code)
        {
            Id = id;
            Code = code;
            PurchaseDiscountId = purchaseDiscountId;
        }
        public bool IsValidPurchaseDiscount(IPurchaseDiscountRepository _context)
        {
            ValidationResult = new PurchaseDiscountDuplicateCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseDiscountDeleteCommand : PurchaseDiscountCommand
    {
        public PurchaseDiscountDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPurchaseDiscount(IPurchaseDiscountRepository _context)
        {
            ValidationResult = new PurchaseDiscountDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseDiscountProcessCommand : PurchaseDiscountCommand
    {
        public PurchaseDiscountProcessCommand(
             Guid id,
             string? approveComment,
             int? status
          )
        {
            Id = id;
            ApproveComment = approveComment;
            Status = status;
        }
    }
}
