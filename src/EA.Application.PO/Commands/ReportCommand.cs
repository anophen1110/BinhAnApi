using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Application.PO.DTOs;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class ReportCommand : Command
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid? ReportTypeId { get; set; }
        public string? ContractTypeId { get; set; }
        public string? ContractTypeName { get; set; }
        public string? PurchaseTypeId { get; set; }
        public string? PurchaseTypeName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? EmployeePurchaseId { get; set; }
        public string? EmployeePurchaseCode { get; set; }
        public string? EmployeePurchaseName { get; set; }
        public string? CategoryRootId { get; set; }
        public string? CategoryRootName { get; set; }
        public string? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? CurrencyCode { get; set; }
        
        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }
        public DateTime? LoadDate { get; set; }
    }

    public class ReportAddCommand : ReportCommand
    {
        public ReportAddCommand(
            Guid id,
            string? name,
            Guid? reportTypeId,
            string? contractTypeId,
            string? contractTypeName,
            string? purchaseTypeId,
            string? purchaseTypeName,
            DateTime? fromDate,
            DateTime? toDate,
            string? vendorId,
            string? vendorCode,
            string? vendorName,
            string? employeePurchaseId,
            string? employeePurchaseCode,
            string? employeePurchaseName,
            string? categoryRootId,
            string? categoryRootName,
            string? productId,
            string? productCode,
            string? productName,
            string? currencyCode)
        {
            Id = id;
            Name = name;
            ReportTypeId = reportTypeId;
            ContractTypeId = contractTypeId;
            ContractTypeName = contractTypeName;
            PurchaseTypeId = purchaseTypeId;
            PurchaseTypeName = purchaseTypeName;
            FromDate = fromDate;
            ToDate = toDate;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            EmployeePurchaseId = employeePurchaseId;
            EmployeePurchaseCode = employeePurchaseCode;
            EmployeePurchaseName = employeePurchaseName;
            CategoryRootId = categoryRootId;
            CategoryRootName = categoryRootName;
            ProductId = productId;
            ProductCode = productCode;
            ProductName = productName;
            CurrencyCode = currencyCode;
        }
    }
    public class ReportEditCommand : ReportCommand
    {
        public ReportEditCommand(
            Guid id,
            string? name,
            Guid? reportTypeId,
            string? contractTypeId,
            string? contractTypeName,
            string? purchaseTypeId,
            string? purchaseTypeName,
            DateTime? fromDate,
            DateTime? toDate,
            string? vendorId,
            string? vendorCode,
            string? vendorName,
            string? employeePurchaseId,
            string? employeePurchaseCode,
            string? employeePurchaseName,
            string? categoryRootId,
            string? categoryRootName,
            string? productId,
            string? productCode,
            string? productName,
            string? currencyCode)
        {
            Id = id;
            Name = name;
            ReportTypeId = reportTypeId;
            ContractTypeId = contractTypeId;
            ContractTypeName = contractTypeName;
            PurchaseTypeId = purchaseTypeId;
            PurchaseTypeName = purchaseTypeName;
            FromDate = fromDate;
            ToDate = toDate;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            EmployeePurchaseId = employeePurchaseId;
            EmployeePurchaseCode = employeePurchaseCode;
            EmployeePurchaseName = employeePurchaseName;
            CategoryRootId = categoryRootId;
            CategoryRootName = categoryRootName;
            ProductId = productId;
            ProductCode = productCode;
            ProductName = productName;
            CurrencyCode = currencyCode;
        }
    }
    public class ReportDeleteCommand : ReportCommand
    {
        public ReportDeleteCommand(Guid id)
        {
            Id = id;
        }
    }

    public class RptLoadDataTHMHTMHVNCCCommand : Command
    {
        public RptLoadDataTHMHTMHVNCCCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataSCTMHCommand : Command
    {
        public RptLoadDataSCTMHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTHTHHDCommand : Command
    {
        public RptLoadDataTHTHHDCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTHTHDMHCommand : Command
    {
        public RptLoadDataTHTHDMHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTHMHTMHCommand : Command
    {
        public RptLoadDataTHMHTMHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTHMHTNCCCommand : Command
    {
        public RptLoadDataTHMHTNCCCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTHMHTMHVNVCommand : Command
    {
        public RptLoadDataTHMHTMHVNVCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTDTDTTDHCommand : Command
    {
        public RptLoadDataTDTDTTDHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataMHTLDCommand : Command
    {
        public RptLoadDataMHTLDCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTHDNTUTDHCommand : Command
    {
        public RptLoadDataTHDNTUTDHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTDDMHCommand : Command
    {
        public RptLoadDataTDDMHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
    public class RptLoadDataTDMHCommand : Command
    {
        public RptLoadDataTDMHCommand(Report report)
        {
            Report = report;
        }
        public Report Report { get; set; }
    }
}
