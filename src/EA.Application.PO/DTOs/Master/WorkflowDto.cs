using EA.Domain.PO.Models;
namespace EA.Application.PO.DTOs
{
    public class WorkflowDto
    {
        /// <summary>
        /// Trạng thái quy trình, CurrentProcessCode = "Handle" là trạng thái nháp, "End" là kết thúc
        /// </summary>       
        public string? CurrentProcessCode { get; set; }
        public string? CurrentProcess { get; set; }
        /// <summary>
        /// Người phê duyệt quy trình
        /// </summary>
        public string? ApproverId { get; set; }
        public string? Approver { get; set; }

        /// <summary>
        /// Trạng thái thời hạn: còn hạn, sắp hết hạn, quá hạn
        /// </summary>
        public string? DeadlineStatus { get; set; }
        /// <summary>
        /// Thời gian còn lại của thời hạn
        /// </summary>
        public double? TimeLeft { get; set; }
        public double? Duration { get; set; }
        public string? DurationUnit { get; set; }
        /// <summary>
        /// Có quyền xử lý (phê duyệt) hay không
        /// </summary>
        public Boolean? HasPermissionApprove { get; set; }
        /// <summary>
        /// Số bình luận
        /// </summary>
        public int? NumberOfComments { get; set; }
    }
}
