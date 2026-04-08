using EA.Api.PO.ViewModels;
using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
    public class AddPurchaseRecommendRequest : WorkflowRequest
    {
        
    /// <summary>
    /// Số đề nghị
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// Ngày tạo
    /// </summary>
    public DateTime? Date { get; set; }
    public string? CurrencyCode { get; set; }

    public string? CurrencyName { get; set; }

    /// <summary>
    /// Quy trình duyệt
    /// </summary>
    public int? TypeWorkflow { get; set; }

    /// <summary>
    /// Trạng thái
    /// </summary>
    public int? Status { get; set; }

    public string? Note { get; set; }
    public bool IsAuto { get; set; }

    public string? ModuleCode { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? CreatedByName { get; set; }

    public string? UpdatedByName { get; set; }

    public List<FileRequest>? Files { get; set; }

    public List<PurchaseRecommendDetailRequest>? details { get; set; }
    }
    public class EditPurchaseRecommendRequest : AddPurchaseRecommendRequest
    {
        public string Id { get; set; }
        public List<DeletePurchaseRecommendDetailRequest>? deletes { get; set; }
    }
}
