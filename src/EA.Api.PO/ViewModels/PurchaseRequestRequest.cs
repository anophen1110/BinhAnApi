namespace EA.Api.PO.ViewModels
{
    public class PurchaseRequestRequest : DynamicObjectRequest
    {
        public Guid OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? SourceType { get; set; }
        public Guid? RequestBy { get; set; }
        public string? RequestByName { get; set; }
        public string? RequestByEmail { get; set; }
        public string? RequestByPhone { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? RequestDate { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? Proposal { get; set; }
        public string? Note { get; set; }
        public string? Project { get; set; }
        public bool? DepartmentPurchaseConfirm { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public Guid? PurchaseContentId { get; set; }
        public string? PurchaseContent { get; set; }
        public string? ObjectDeclareTax { get; set; }
        public Guid? DepartmentUseId { get; set; }
        public string? DepartmentUseCode { get; set; }
        public string? DepartmentUseName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public int? SoStatus { get; set; }
        public string? Socode { get; set; }
        public int? Status { get; set; }
        public string? ModuleCode { get; set; }
        public string? SpecificationCode { get; set; }
        public bool? IsAuto { get; set; }
        public int? TypeWorkflow { get; set; }
        public string? WatchId { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public List<FileRequest>? Files { get; set; }

    }
    public class AddPurchaseRequestRequest : PurchaseRequestRequest
    {
        public List<AddPurchaseRequestDetailRequest>? ListDetail { get; set; }
        public List<AddRelatedRecordRequest>? ListRelatedRecord { get; set; }
    }
    public class EditPurchaseRequestRequest : PurchaseRequestRequest
    {
        public Guid Id { get; set; }
        public List<EditPurchaseRequestDetailRequest>? ListDetail { get; set; }
        public List<EditRelatedRecordRequest>? ListRelatedRecord { get; set; }
        public List<DeletePurchaseRequestDetailRequest>? ListDeleteDetail { get; set; }
        public List<DeleteRelatedRecordRequest>? ListDeleteRelatedRecord { get; set; }
    }
    public class ProcessPurchaseRequestRequest
    {
        public string Id { get; set; }
        public DateTime? ActionDate { get; set; }
        public Guid? ActionBy { get; set; }
        public string? ActionByName { get; set; }
        public string? ActionComment { get; set; }
        public string? ActionReason { get; set; }
        //Loại hành động của YC sửa hủy 1: sửa, 2: hủy
        public int? ActionType { get; set; }
        //Trạng thái của YC sửa hủy: 1 duyệt, 0 tạo yêu cầu
        public int? ActionStatus { get; set; } 
        //Loại xử lý 1: Xử lý phiếu, 2: Yêu cầu sửa hủy
        public int? Type { get; set; } 

        public bool? IsTransferProcess { get; set; }
    }
    public class DuplicatePurchaseRequest
    {
        public Guid PurchaseRequestId { get; set; }
        public string? Code { get; set; }
        public int? IsAuto { get; set; }
        public string? ModuleCode { get; set; }
    }
    public class CreatePORequest
    {
        public Guid Id { get; set; }
        public string ModuleCode { get; set; }
    }
    public class ApprovalPurchaseRequestRequest
    {
        public string Id { get; set; }
        public List<EditPurchaseRequestDetailRequest>? ListDetail { get; set; }
        public string? Code { get; set; }
        public string? TypeApproval { get; set; }
        public List<Guid>? Employee { get; set; }
    }
    public class AddExtPurchaseRequestRequest
    {
        public string Code { get; set; } = null!;
        public string? PurchaseTypeCode { get; set; }
        public Guid? RequestBy { get; set; }
        public string? RequestByName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Proposal { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public List<AddExtPurchaseRequestDetailRequest>? ListDetail { get; set; }
    }
    public class PurchaseRequestFilterQuery : FilterQuery
    {
        public bool? IsPurchaseDone { get; set; }
        public bool? FullControl { get; set; }
    }
    public class ValidateExcelPurchaseRequest
    {
        public IFormFile File { get; set; } = null!;
        public string SheetId { get; set; } = null!;
        public int HeaderRow { get; set; }
        public int? ProductCode { get; set; }
        public int? ProductName { get; set; }
        public int? UnitCode { get; set; }
        public int? UnitName { get; set; }
        public int? VendorCode { get; set; }
        public int? Quantity { get; set; }
        public int? UnitPrice { get; set; }
        public int? DeliveryDate { get; set; }
        public int? PriorityLevel { get; set; }
        public int? Note { get; set; }
    }
    public class UpdatePPCancelRequest
    {
        public Guid Id { get; set; }
        public int? StatusCancel { get; set; }
        public int? IsStatusCancel { get; set; }
        public string? Reason { get; set; }
        public string? ContentCancel { get; set; }
        public string? CommentCancel { get; set; }
        public Guid? UserIdCancel { get; set; }
        public string? UserNameCancel { get; set; }
        public Guid? DepartmentIdCancel { get; set; }
        public string? DepartmentNameCancel { get; set; }
    }
}
