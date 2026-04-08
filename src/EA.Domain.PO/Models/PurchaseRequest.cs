#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách đề nghị mua hàng
    /// </summary>
    public class DynamicObject : Entity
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
    public partial class PurchaseRequest : DynamicObject, IAggregateRoot
    {
        public PurchaseRequest()
        {
            PurchaseRequestDetails = new HashSet<PurchaseRequestDetail>();
            PurchaseRequestMappingOrders = new HashSet<PurchaseRequestMappingOrder>();
        }

        /// <summary>
        /// Số đề nghị
        /// </summary>
        public Guid OrganizationId { get; set; }
        public string Code { get; set; } = null!;
        public string? SourceType { get; set; }
        public Guid? RequestBy { get; set; }
        public string? RequestByName { get; set; }
        public string? RequestByEmail { get; set; }
        public string? RequestByPhone { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        //public Guid? ObjectId { get; set; }
        //public string ObjectCode { get; set; }
        //public string ObjectName { get; set; }
        public DateTime? RequestDate { get; set; }
        /// <summary>
        /// Mục đích đề nghị
        /// </summary>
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
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public Guid? PurchaseContentId { get; set; }
        public string? PurchaseContent { get; set; }
        public string? ObjectDeclareTax { get; set; }
        public Guid? DepartmentUseId { get; set; }
        public string? DepartmentUseCode { get; set; }
        public string? DepartmentUseName { get; set; }
        public Guid?   DepartmentId { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public int? SoStatus { get; set; }
        public string? Socode { get; set; }
        public int? TypeWorkflow { get; set; }
        public string? WatcherId { get; set; }
        /// <summary>
        /// Số lượng đề nghị
        /// </summary>
        public decimal? Quantity { get; set; }
        /// <summary>
        /// Số lượng duyệt
        /// </summary>
        public decimal? QuantityApproved { get; set; }
        public int? StatusPurchase { get; set; }
        public decimal? QuantityPurchase { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public string? File { get; set; }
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

        //public virtual Object Object { get; set; }
        public virtual PurchaseType? PurchaseTypeNavigation { get; set; }
        public virtual ICollection<PurchaseRequestDetail> PurchaseRequestDetails { get; set; }
        public virtual ICollection<PurchaseRequestMappingOrder> PurchaseRequestMappingOrders { get; set; } 

    }
}
