namespace EA.Api.PO.ViewModels
{
    public class PurchaseDiscountRequest
    {
        public string? Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? PurchaseOrderCode { get; set; }
        public Guid? PurchaseOrderId { get; set; }
        
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public DateTime? DiscountDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? ModuleCode { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsAuto { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<FileRequest>? Files { get; set; }
    }
    public class AddPurchaseDiscountRequest : PurchaseDiscountRequest
    {
        public List<AddPurchaseDiscountProductRequest>? ListDetail { get; set; }
    }
    public class EditPurchaseDiscountRequest : PurchaseDiscountRequest
    {
        public string Id { get; set; }
        public List<EditPurchaseDiscountProductRequest>? ListDetail { get; set; }
        public List<IdRequest>? ListDeleteDetail { get; set; }
    }
    public class ProcessPurchaseDiscountRequest
    {
        public string Id { get; set; }
        public string? ApproveComment { get; set; }
        public int? Status { get; set; }
    }
    public class DuplicatePurchaseDiscount
    {
        public Guid PurchaseDiscountId { get; set; }
        public string? Code { get; set; }
        public bool? IsAuto { get; set; }
        public string? ModuleCode { get; set; }
    }
    public class ValidateExcelPurchaseDiscountDetail
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? Quantity { get; set; }
        public int? UnitPrice { get; set; }
        public int? TaxCategoryId { get; set; }
        public int? ReasonDiscount { get; set; }


    }


}
