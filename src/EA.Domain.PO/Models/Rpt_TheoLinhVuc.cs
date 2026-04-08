#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Rpt_TheoLinhVuc : Entity, IAggregateRoot
    {
        public Guid? ReportId { get; set; }
        public string? SectorCode { get; set; }
        public string? SectorName { get; set; }
        public decimal? TotalAmount1 { get; set; }
        public decimal? TotalAmount2 { get; set; }
        public decimal? TotalAmountQd { get; set; }
        public decimal? Rate1 { get; set; }
        public decimal? Rate2 { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? SortOrder { get; set; }
        public virtual Report? Report { get; set; }
    }
}