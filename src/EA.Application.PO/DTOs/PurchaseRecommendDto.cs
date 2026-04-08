using EA.Application.PO.DTOs;
using EA.Domain.po.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.po.DTOs
{
    public class PurchaseRecommendDto : WorkflowDto
    {
    public Guid? Id { get; set; }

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

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? CreatedByName { get; set; }

    public string? UpdatedByName { get; set; }

    public List<FileDto>? Files { get; set; }
        public List<PurchaseRecommendDetailDto> Details { get; set; }
    }
}
