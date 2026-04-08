#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Bảng chi tiết giá
    /// </summary>
    public partial class ExpectedDelivery : Entity, IAggregateRoot
    {
        public ExpectedDelivery()
        {
            ImportWarehouseProducts = new HashSet<ImportWarehouseProduct>();
        }
        public Guid PurchaseProductId { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public decimal? QuantityExpected { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? CreatedByName { get; set; }
        public virtual PurchaseProduct PurchaseProduct { get; set; } = null!;
        public virtual ICollection<ImportWarehouseProduct> ImportWarehouseProducts { get; set; }

    }
}
