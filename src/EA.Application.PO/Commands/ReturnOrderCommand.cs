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
    public class ReturnOrderCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? OrderCode { get; set; }
        public Guid? OrderId { get; set; }
        
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public DateTime? ReturnDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? File { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<ReturnOrderProduct>? ListDetail { get; set; }
        public List<DeleteByIdDto>? ListDeleteDetail { get; set; }

    }

    public class ReturnOrderUploadFileCommand : ReturnOrderCommand
    {
        public ReturnOrderUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidReturnOrder(IReturnOrderRepository _context)
        {
            ValidationResult = new ReturnOrderUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReturnOrderAddCommand : ReturnOrderCommand
    {
        public ReturnOrderAddCommand(
         Guid id,
         string code,
         Guid? vendorId,
         string? vendorCode,
         string? vendorName,
         Guid? vendorAddressId,
         string? orderCode,
         Guid? orderId,
         string currencyCode,
         string currencyName,
         decimal? exchangeRate,
         string? calculation,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         string note,
         int? status,
         Guid? warehouseId,
         string warehouseCode,
         string warehouseName,
         DateTime? returnDate,
         string? file,
         List<ReturnOrderProduct>? listDetail)
        {
            Id = id;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorAddressId = vendorAddressId;
            OrderCode = orderCode;
            OrderId = orderId;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            Note = note;
            Status = status;
            WarehouseId = warehouseId;
            WarehouseCode = warehouseCode;
            WarehouseName = warehouseName;
            ReturnDate = returnDate;
            File = file;
            ListDetail = listDetail;
        }
        public bool IsValidReturnOrder(IReturnOrderRepository _context)
        {
            ValidationResult = new ReturnOrderAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReturnOrderEditCommand : ReturnOrderCommand
    {
        public ReturnOrderEditCommand(
         Guid id,
         string code,
         Guid? vendorId,
         string? vendorCode,
         string? vendorName,
         Guid? vendorAddressId,
         string? orderCode,
         Guid? orderId,
         string? currencyCode,
         string? currencyName,
         decimal? exchangeRate,
         string? calculation,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         string note,
         int? status,
         Guid? warehouseId,
         string warehouseCode,
         string warehouseName,
         DateTime? returnDate,
         string? file,
         List<ReturnOrderProduct>? listDetail,
         List<DeleteByIdDto>? listDeleteDetail)
        {
            Id = id;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorAddressId = vendorAddressId;
            OrderCode = orderCode;
            OrderId = orderId;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            Note = note;
            Status = status;
            WarehouseId = warehouseId;
            WarehouseCode = warehouseCode;
            WarehouseName = warehouseName;
            ReturnDate = returnDate;
            File = file;
            ListDetail = listDetail;
            ListDeleteDetail = listDeleteDetail;
        }
        public bool IsValidReturnOrder(IReturnOrderRepository _context)
        {
            ValidationResult = new ReturnOrderEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReturnOrderDuplicateCommand : ReturnOrderCommand
    {
        public Guid ReturnOrderId { get; set; }
        public ReturnOrderDuplicateCommand(
            Guid id,
            Guid returnOrderId,
            string code)
        {
            Id = id;
            Code = code;
            ReturnOrderId = returnOrderId;
        }
        public bool IsValidReturnOrder(IReturnOrderRepository _context)
        {
            ValidationResult = new ReturnOrderDuplicateCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReturnOrderDeleteCommand : ReturnOrderCommand
    {
        public ReturnOrderDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidReturnOrder(IReturnOrderRepository _context)
        {
            ValidationResult = new ReturnOrderDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ReturnOrderProcessCommand : ReturnOrderCommand
    {
        public ReturnOrderProcessCommand(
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
