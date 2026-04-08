using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class ReturnOrderProductRequest
    {
        public Guid? ReturnOrderId { get; set; }
        public Guid? PurchaseProductId { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string? ProductImage { get; set; }
        public decimal? QuantityReturn { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitName { get; set; }
        public string? UnitCode { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? UnitRatePo { get; set; }
        public Guid? GroupUnitId { get; set; }
        public string? UnitType { get; set; }
        public decimal? UnitPrice { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public decimal? TaxRate { get; set; }
        public string? Tax { get; set; }
        public Guid? ReasonReturnId { get; set; }
        public string? ReasonReturnName { get; set; }
        public int? DisplayOrder { get; set; }
    }
    public class AddReturnOrderProductRequest : ReturnOrderProductRequest
    {
    }
    public class EditReturnOrderProductRequest : ReturnOrderProductRequest
    {
        public Guid? Id { get; set; }
    }
    public class DeleteReturnOrderProductRequest
    {
        public Guid Id { get; set; }
    }
}
