#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Rpt_ChiTietMuaHangTheoNam : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public string? SectorCode { get; set; }
        public string? SectorName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? StringValue { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}