namespace EA.Api.PO.ViewModels
{
    public class ReturnOrderRequest
    {
        public string? Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? OrderCode { get; set; }
        public Guid? OrderId { get; set; }
        
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public DateTime? ReturnDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsAuto { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<FileRequest>? Files { get; set; }
    }
    public class AddReturnOrderRequest : ReturnOrderRequest
    {
        public List<AddReturnOrderProductRequest>? ListDetail { get; set; }
    }
    public class EditReturnOrderRequest : ReturnOrderRequest
    {
        public string Id { get; set; }
        public List<EditReturnOrderProductRequest>? ListDetail { get; set; }
        public List<IdRequest>? ListDeleteDetail { get; set; }
    }
    public class ProcessReturnOrderRequest
    {
        public string Id { get; set; }
        public string? ApproveComment { get; set; }
        public int? Status { get; set; }
    }
    public class DuplicateReturnOrder
    {
        public Guid ReturnOrderId { get; set; }
        public string? Code { get; set; }
        public bool? IsAuto { get; set; }
        public string? ModuleCode { get; set; }
    }
    public class ValidateExcelReturnOrderDetail
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? QuantityReturn { get; set; }
        public int? UnitPrice { get; set; }
        public int? TaxCategoryId { get; set; }
        public int? ReasonReturnName { get; set; }


    }
}
