using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class ImportWarehouseReceiptProductRequest
    {
        public Guid? ImportWarehouseReceiptId { get; set; }
        public Guid? ImportWarehouseProductId { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public string? Origin { get; set; }
        public string? UnitType { get; set; }
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public int? DisplayOrder { get; set; }
        public string? Note { get; set; }
        public decimal? QuantityRequest { get; set; }
        public decimal? QuantityImport { get; set; }
    }
    public class AddImportWarehouseReceiptProductRequest : ImportWarehouseReceiptProductRequest
    {
    }
    public class EditImportWarehouseReceiptProductRequest : ImportWarehouseReceiptProductRequest
    {
        public Guid? Id { get; set; }
    }
    public class DeleteImportWarehouseReceiptProductRequest
    {
        public Guid Id { get; set; }
    }
}
