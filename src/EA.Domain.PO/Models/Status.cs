#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách trạng thái
    /// </summary>
    public partial class Status : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        /// <summary>
        /// Tên trạng thái
        /// </summary>
        public string StatusName { get; set; } = null!;
        public string? Description { get; set; }
        /// <summary>
        /// Loại hành động: 0-Chưa thực hiện, 1-Đang thực hiện, 2-Hoàn thành
        /// </summary>
        public int? ActivitiesType { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
