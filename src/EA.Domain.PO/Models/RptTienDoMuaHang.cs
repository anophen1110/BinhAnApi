#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class RptTienDoMuaHang : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public string? ContractCode { get; set; }
        public string? PurchaseTypeName { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? CurrencyCode { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityImport { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public DateTime? ImportDate { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public int? ImportStatus { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
    public partial class RptTienDoMuaHangPaging
    {
        public Guid Id { get; set; }
        public Guid? ReportId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public DateTime? PurchaseOrderDate { get; set; }
        public string? ContractCode { get; set; }
        public string? PurchaseTypeName { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? CurrencyCode { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityImport { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public DateTime? ImportDate { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public int? ImportStatus { get; set; }
        public int? SortOrder { get; set; }
        //public int? ImportStatus
        //{
        //    get
        //    {
        //        double remaining = (Quantity ?? 0) - (QuantityImport ?? 0);
        //        return remaining <= 0 ? 2 : (remaining == Quantity ? 0 : 1);
        //    }
        //    set;
        //}
    }
}
