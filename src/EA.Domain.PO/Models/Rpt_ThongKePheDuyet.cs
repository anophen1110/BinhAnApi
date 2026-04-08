#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Rpt_ThongKePheDuyet : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public int? TypeRecord { get; set; }
        public Guid? RecordId { get; set; }
        public string? RecordCode { get; set; }
        public DateTime? RecordDate { get; set; }
        public int? Type { get; set; }
        public string? PurchaseType { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectName { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? DateSentApproval { get; set; }
        public DateTime? DateCompleteApproval { get; set; }
        public string? Status { get; set; }
        public string? ApprovalContent { get; set; }
        public decimal? AverageApprovalTime { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}
