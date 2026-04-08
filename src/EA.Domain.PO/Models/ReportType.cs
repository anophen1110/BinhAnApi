#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ReportType : Entity, IAggregateRoot
    {
        public ReportType()
        {
            Reports = new HashSet<Report>();
        }

        public Guid Id { get; set; }
        public string? Code { get; set; }
        /// <summary>
        /// Tên bãi đỗ xe
        /// </summary>
        public string? Name { get; set; }
        public string? Description { get; set; }
        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual ICollection<Report> Reports { get; set; }
    }
}
