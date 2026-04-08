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
    public class ImportWarehouseReceiptCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? ImportWarehouseId { get; set; }
        public string Code { get; set; }

        public DateTime? ImportDate { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public decimal? TotalQuantityImport { get; set; }
        public int? Status { get; set; }
        public string Note { get; set; }
        //public Guid? ApproveBy { get; set; }
        //public DateTime? ApproveDate { get; set; }
        //public string ApproveByName { get; set; }
        //public string ApproveComment { get; set; }
        public List<ImportWarehouseReceiptProduct>? ListDetail { get; set; }
        public List<DeleteByIdDto>? ListDeleteDetail { get; set; } 

    }

    public class ImportWarehouseReceiptAddCommand : ImportWarehouseReceiptCommand
    {
        public ImportWarehouseReceiptAddCommand(
         Guid id,       
         string code,
         Guid? importWarehouseId,
         DateTime? importDate,
         Guid? employeeId,
         string? employeeCode,
         string? employeeName,
         int? status,
         string note,
         decimal? totalQuantityImport,
         List<ImportWarehouseReceiptProduct>? listDetail)
        {
            Id = id;
            Code = code;
            ImportWarehouseId = importWarehouseId;
            Note = note;
            Status = status;
            TotalQuantityImport = totalQuantityImport;
            ImportDate = importDate;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            ListDetail = listDetail;
        }
        public bool IsValidImportWarehouseReceipt(IImportWarehouseReceiptRepository _context)
        {
            ValidationResult = new ImportWarehouseReceiptAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ImportWarehouseReceiptEditCommand : ImportWarehouseReceiptCommand
    {
        public ImportWarehouseReceiptEditCommand(
         Guid id,        
         string code,
         Guid? importWarehouseId,
         DateTime? importDate,
         Guid? employeeId,
         string employeeCode,
         string? employeeName,
         int? status,
         string note,
         decimal? totalQuantityImport,
         List<ImportWarehouseReceiptProduct>? listDetail,
         List<DeleteByIdDto>? listDeleteDetail)
        {
            Id = id;
            Code = code;
            ImportWarehouseId = importWarehouseId;
            Note = note;
            Status = status;
            TotalQuantityImport = totalQuantityImport;
            ImportDate = importDate;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            ListDetail = listDetail;
            ListDeleteDetail = listDeleteDetail;
        }
        public bool IsValidImportWarehouseReceipt(IImportWarehouseReceiptRepository _context)
        {
            ValidationResult = new ImportWarehouseReceiptEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ImportWarehouseReceiptDeleteCommand : ImportWarehouseReceiptCommand
    {
        public ImportWarehouseReceiptDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidImportWarehouseReceipt(IImportWarehouseReceiptRepository _context)
        {
            ValidationResult = new ImportWarehouseReceiptDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
