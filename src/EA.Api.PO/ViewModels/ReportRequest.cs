using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System.Net;
using System.Numerics;

namespace EA.Api.PO.ViewModels
{
    public class GetDataStore
    {
        public string JData { get; set; }
        public string NameStoreProcedure { get; set; }
    }

    public class GetDataStore2
    {
        public string JData { get; set; }
        public string S { get; set; }
        public string N { get; set; }
    }
    public class OptionData
    {
        public Guid? OrganizationId { get; set; }
        public Guid? ActionBy { get; set; }
        public string? ActionByName { get; set; }
        public DateTime? ActionDate { get; set; }
    }
    public class ReportRequest
    {
        public Guid? Id { get; set; }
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
    public class EditReportRequest : ReportRequest
    {
        public Guid Id { get; set; }
    }   
    public class ReportDetailExportRequest : FilterQuery
    {
        public string? CategoryRootId { get; set; }
        public string? ProductCode { get; set; }
        public List<HeaderColumnRequest> Header { get; set; }
        public List<FooterColumnRequest> Footer { get; set; }
        public Guid Id { set; get; }
        public string TypeReport { get; set; }  
    }
    public class ReportUpdateDetailRequest
    {
        public string TypeReport { get; set; }
        public Guid Id { set; get; }
    }
    
    public class ReportDetailFilterQueryRequest : FilterQuery
    {
        public string TypeReport { get; set; }
    }

    public class ReportLoadNowRequest : FilterQuery
    {
        public string TypeReport { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? ReportId { get; set; }
        public Guid? ReportTypeId { get; set; }
        public Guid? ProductId { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? SubUnitCode { get; set; }
        public string? PurchaseType { get; set; }
        public string? Vendor { get; set; }
        public string? Product { get; set; }
        public string? PurchaseEmployee { get; set; }
        public int? Type { get; set; }
        public List<string>? Project { get; set; }
        public string? Data { get; set; }
        public string? OrganizationId { get; set; }
        public int? Year { get; set; }
        public string? Months { get; set; }
    }
}
