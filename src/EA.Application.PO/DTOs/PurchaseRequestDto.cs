using EA.NetDevPack.Domain;
using EA.NetDevPack.Utilities;

namespace EA.Application.PO.DTOs
{
    public class DynamicObjectDto: WorkflowDto
    {
        public string? DataOption1 { get; set; }
        public string? DataOption2 { get; set; }
        public string? DataOption3 { get; set; }
        public string? DataOption4 { get; set; }
        public string? DataOption5 { get; set; }
        public string? DataOption6 { get; set; }
        public string? DataOption7 { get; set; }
        public string? DataOption8 { get; set; }
        public string? DataOption9 { get; set; }
        public string? DataOption10 { get; set; }
        public string? DataOption11 { get; set; }
        public string? DataOption12 { get; set; }
        public string? DataOption13 { get; set; }
        public string? DataOption14 { get; set; }
        public string? DataOption15 { get; set; }
        public string? DataOption16 { get; set; }
        public string? DataOption17 { get; set; }
        public string? DataOption18 { get; set; }
        public string? DataOption19 { get; set; }
        public string? DataOption20 { get; set; }
        public string? DataOption21 { get; set; }
        public string? DataOption22 { get; set; }
        public string? DataOption23 { get; set; }
        public string? DataOption24 { get; set; }
        public string? DataOption25 { get; set; }
        public string? DataOption26 { get; set; }
        public string? DataOption27 { get; set; }
        public string? DataOption28 { get; set; }
        public string? DataOption29 { get; set; }
        public string? DataOption30 { get; set; }
        public string? DataOption31 { get; set; }
        public string? DataOption32 { get; set; }
        public string? DataOption33 { get; set; }
        public string? DataOption34 { get; set; }
        public string? DataOption35 { get; set; }
        public string? DataOption36 { get; set; }
        public string? DataOption37 { get; set; }
        public string? DataOption38 { get; set; }
        public string? DataOption39 { get; set; }
        public string? DataOption40 { get; set; }
        public string? DataOption41 { get; set; }
        public string? DataOption42 { get; set; }
        public string? DataOption43 { get; set; }
        public string? DataOption44 { get; set; }
        public string? DataOption45 { get; set; }
        public string? DataOption46 { get; set; }
        public string? DataOption47 { get; set; }
        public string? DataOption48 { get; set; }
        public string? DataOption49 { get; set; }
        public string? DataOption50 { get; set; }
        public string? DataOption51 { get; set; }
        public string? DataOption52 { get; set; }
        public string? DataOption53 { get; set; }
        public string? DataOption54 { get; set; }
        public string? DataOption55 { get; set; }
        public string? DataOption56 { get; set; }
        public string? DataOption57 { get; set; }
        public string? DataOption58 { get; set; }
        public string? DataOption59 { get; set; }
        public string? DataOption60 { get; set; }
        public string? DataOption61 { get; set; }
        public string? DataOption62 { get; set; }
        public string? DataOption63 { get; set; }
        public string? DataOption64 { get; set; }
        public string? DataOption65 { get; set; }
        public string? DataOption66 { get; set; }
        public string? DataOption67 { get; set; }
        public string? DataOption68 { get; set; }
        public string? DataOption69 { get; set; }
        public string? DataOption70 { get; set; }
        public string? DataOption71 { get; set; }
        public string? DataOption72 { get; set; }
        public string? DataOption73 { get; set; }
        public string? DataOption74 { get; set; }
        public string? DataOption75 { get; set; }
        public string? DataOption76 { get; set; }
        public string? DataOption77 { get; set; }
        public string? DataOption78 { get; set; }
        public string? DataOption79 { get; set; }
        public string? DataOption80 { get; set; }
        public string? DataOption81 { get; set; }
        public string? DataOption82 { get; set; }
        public string? DataOption83 { get; set; }
        public string? DataOption84 { get; set; }
        public string? DataOption85 { get; set; }
        public string? DataOption86 { get; set; }
        public string? DataOption87 { get; set; }
        public string? DataOption88 { get; set; }
        public string? DataOption89 { get; set; }
        public string? DataOption90 { get; set; }
        public string? DataOption91 { get; set; }
        public string? DataOption92 { get; set; }
        public string? DataOption93 { get; set; }
        public string? DataOption94 { get; set; }
        public string? DataOption95 { get; set; }
        public string? DataOption96 { get; set; }
        public string? DataOption97 { get; set; }
        public string? DataOption98 { get; set; }
        public string? DataOption99 { get; set; }
        public string? DataOption100 { get; set; }
    }
    public class PurchaseRequestDto : DynamicObjectDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public Guid OrganizationId { get; set; }
        public string? SourceType { get; set; }
        public Guid? RequestBy { get; set; }
        public string? RequestByName { get; set; }
        public string? RequestByEmail { get; set; }
        public string? RequestByPhone { get; set; }
        public DateTime? RequestDate { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Employee { get; set; }
        public string? EmployeeImage { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? RequestDateString
        {
            get
            {
                if (RequestDate != null)
                    return Convert.ToDateTime(RequestDate).ToString("dd/MM/yyyy HH:mm");
                else
                    return "";
            }
        }
        public string? ExportDay { get; set; }
        public string? ExportMonth { get; set; }
        public string? ExportYear { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? Proposal { get; set; }
        public string? Note { get; set; }
        public string? Project { get; set; }
        public bool? DepartmentPurchaseConfirm { get; set; }
        public bool? IsTransferProcess { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public string? Description { get; set; }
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
        public decimal? Quantity { get; set; }
        public decimal? QuantityApproved { get; set; }
        public string? QuantityString => FormatNumber.AddPeriod((decimal?)Quantity, 2) ?? "";
        public string? QuantityApprovedString => FormatNumber.AddPeriod((decimal?)QuantityApproved, 2) ?? "";

        public int? StatusPurchase { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public decimal? QuantityRemaining { get; set; }
        public int? TypeWorkflow { get; set; }
        public string? WatchId { get; set; }
        public bool? HasWorkflow { get; set; }
        public List<FileDto>? Files { get; set; }
        public DateTime? DateCancel { get; set; }
        public Guid? UserIdCancel { get; set; }
        public string? UserNameCancel { get; set; }
        public Guid? DepartmentIdCancel { get; set; }
        public string? DepartmentNameCancel { get; set; }
        public int? StatusCancel { get; set; }
        public int? IsStatusCancel { get; set; }
        public string? Reason { get; set; }
        public string? ContentCancel { get; set; }
        public string? CommentCancel { get; set; }
        public ICollection<PurchaseRequestDetailDto>? PurchaseRequestDetail { get; set; }
        public ICollection<RelatedRecordDto>? RelatedRecord { get; set; }
        public ICollection<PurchaseRequestMappingOrderDto>? PurchaseRequestMappingOrder { get; set; }
    }
    public class PurchaseRequestValidateDto
    {
        public UInt32 Row { get; set; }
        public bool IsValid
        {
            get
            {
                return Errors.Count == 0;
            }
        }
        public List<string> Errors { get; set; } = new List<string>();
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public decimal? UnitRate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorId { get; set; }
        public string? Quantity { get; set; }
        public string? UnitPrice { get; set; }
        public string? DeliveryDate { get; set; }
        public string? PriorityLevel { get; set; }
        public string? Note { get; set; }
        public string? UnitType { get; set; }
    }
}
