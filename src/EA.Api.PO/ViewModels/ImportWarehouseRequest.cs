using EA.Application.PO.DTOs;

namespace EA.Api.PO.ViewModels
{
    public class ImportWarehouseRequest: DynamicObjectRequest
    {
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? OrderCode { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? Description { get; set; }
        public string? Reason { get; set; }
        public Guid? ReasonId { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public Guid? DeliveryMethodId { get; set; }
        public string? DeliveryMethodName { get; set; }
        public Guid? ShippingMethodId { get; set; }
        public string? ShippingMethodName { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public int? ReceiptStatus { get; set; }
        public int? Status { get; set; }
        public string? Note { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsAuto { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<FileRequest>? Files { get; set; }
        public string? Socode { get; set; }
        public string? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectCode { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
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
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Action { get; set; }
        public bool? IsStore { get; set; }
    }
    public class AddImportWarehouseProductRequest : ImportWarehouseProductDto
    {
        public Guid? Id { get; set; }
    }
    public class EditImportWarehouseProductRequest : ImportWarehouseProductDto
    {
        public Guid? Id { get; set; }
    }
    public class AddImportWarehouseRequest : ImportWarehouseRequest
    {
        public List<AddImportWarehouseProductRequest>? ListDetail { get; set; }
    }
    public class DeleteImportWarehouseProductRequest
    {
        public Guid Id { get; set; }
    }
    public class EditImportWarehouseRequest : ImportWarehouseRequest
    {
        public string Id { get; set; }
        public List<EditImportWarehouseProductRequest>? ListDetail { get; set; }
        public List<DeleteImportWarehouseProductRequest>? ListDeleteDetail { get; set; }
        public List<EditMediaRequest>? ListAtt { get; set; }
        public List<IdRequest>? ListDeleteAtt { get; set; }
    }
    public class ProcessImportWarehouseRequest
    {
        public string Id { get; set; }
        public string? ApproveComment { get; set; }
        public int? Status { get; set; }
    }
    public class ValidateImportWarehouseDetail
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? QuantityRequest { get; set; }
        public int? ExpectedDate { get; set; }
        public int? Note { get; set; }
    }
}
