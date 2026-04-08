#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách hợp đồng
    /// </summary>
    public partial class ImportWarehouseProduct : Entity, IAggregateRoot
    {
        public ImportWarehouseProduct()
        {
            ImportWarehouseReceiptProducts = new HashSet<ImportWarehouseReceiptProduct>();
        }
        public Guid Id { get; set; }
        public Guid? PurchaseProductId { get; set; }
        public Guid? ImportWarehouseId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; } = null!;
        public string? Origin { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityImported { get; set; }
        public decimal? QuantityImportRequest { get; set; }
        public string? Note { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? ExpectedDeliveryId { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public string? SubUnitCode { get; set; }
        public string? SubUnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? SubQuantity { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public string? TextField6 { get; set; }
        public string? TextField7 { get; set; }
        public string? TextField8 { get; set; }
        public string? TextField9 { get; set; }
        public string? TextField10 { get; set; }
        public string? TextField11 { get; set; }
        public string? TextField12 { get; set; }
        public string? TextField13 { get; set; }
        public string? TextField14 { get; set; }
        public string? TextField15 { get; set; }
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public decimal? DecimalField6 { get; set; }
        public decimal? DecimalField7 { get; set; }
        public decimal? DecimalField8 { get; set; }
        public decimal? DecimalField9 { get; set; }
        public decimal? DecimalField10 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public int? IntField4 { get; set; }
        public int? IntField5 { get; set; }
        public bool? BoolField1 { get; set; }
        public bool? BoolField2 { get; set; }
        public bool? BoolField3 { get; set; }
        public bool? BoolField4 { get; set; }
        public bool? BoolField5 { get; set; }
        public string? SpecificationCode1 { get; set; }
        public string? SpecificationCode2 { get; set; }
        public string? SpecificationCode3 { get; set; }
        public string? SpecificationCode4 { get; set; }
        public string? SpecificationCode5 { get; set; }
        public string? SpecificationCode6 { get; set; }
        public string? SpecificationCode7 { get; set; }
        public string? SpecificationCode8 { get; set; }
        public string? SpecificationCode9 { get; set; }
        public string? SpecificationCode10 { get; set; }
        public virtual ExpectedDelivery ExpectedDelivery { get; set; }
        public virtual ImportWarehouse? ImportWarehouse { get; set; }
        public virtual PurchaseProduct? PurchaseProduct { get; set; }
        public virtual ICollection<ImportWarehouseReceiptProduct> ImportWarehouseReceiptProducts { get; set; }
    }
}
