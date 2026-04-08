using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.MasterModels
{
    public class WorkflowProcessTicket
    {
        public Guid Id { get; set; }
        public string Data { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public bool? IsTransferProcess { get; set; }
        public string? Files { get; set; }
    }

    public class WorkflowProcess
    {
        public Guid? Id { get; set; }
        public Guid TicketId { get; set; }
        public List<WorkflowProcessTicket>? ListTicket { get; set; }
        public string? TicketInfo { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? WorkflowStateCode { get; set; }
        public string? WorkflowStateName { get; set; }
        public Guid? WorkflowDefinitionId { get; set; }
        public string? WorkflowDefinitionCode { get; set; }
        public Guid? WorkflowStateId { get; set; }
        public Guid? WorkflowTransitionId { get; set; }
        public string? Action { get; set; }
        public string? Comment { get; set; }
        public int? SortOrder { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Files { get; set; }
        /// <summary>
        /// Trạng thái quy trình
        /// </summary>
        public string? ProcessStatus { get; set; }
        /// <summary>
        /// Trạng thái thời hạn: còn hạn, sắp hết hạn, quá hạn
        /// </summary>
        public string? DeadlineStatus { get; set; }
        /// <summary>
        /// Thời gian còn lại của thời hạn
        /// </summary>
        public double? TimeLeft { get; set; }
        public double? Duration { get; set; }
        /// <summary>
        /// Đơn vị của thời hạn: minutes, hours, days, weeks, months, years
        /// </summary>
        public string? DurationUnit { get; set; }
        /// <summary>
        /// Chuyển xử lý quy trình
        /// </summary>
        public Boolean? IsTransferProcess { get; set; }
        /// <summary>
        /// Khởi tạo nhiều quy trình
        /// </summary>
        public Boolean? IsInitMultiProcess { get; set; }
        /// <summary>
        /// Người xử lý
        /// </summary>
        public string? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        /// <summary>
        /// Người theo dõi
        /// </summary>
        public string? WatcherId { get; set; }
        public string? WatcherName { get; set; }
        public string? Tenant { get; set; }
        public string? Product { get; set; }
        /// <summary>
        /// Số bình luận
        /// </summary>
        public int? NumberOfComments { get; set; }
        /// <summary>
        /// Danh sách người theo dõi
        /// </summary>
        public List<User>? ListWatcher { get; set; }
    }

    public class User
    {
        public string LoginID { get; set; }
        public string? LoginName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Photo { get; set; }
        public int? FullName { get; set; }
    }
}
