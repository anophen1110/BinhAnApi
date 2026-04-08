#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ImportWarehouseReceiptProduct : Entity, IAggregateRoot
    {
        public Guid? ImportWarehouseReceiptId { get; set; }
        public Guid? ImportWarehouseProductId { get; set; }
        public Guid? ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Origin { get; set; }
        public string UnitType { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string UnitCode { get; set; }
        public string UnitName { get; set; }
        public int? DisplayOrder { get; set; }
        public string Note { get; set; }
        public decimal? QuantityImport { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }

        public virtual ImportWarehouseProduct ImportWarehouseProduct { get; set; }
        public virtual ImportWarehouseReceipt ImportWarehouseReceipt { get; set; }
    }
}
