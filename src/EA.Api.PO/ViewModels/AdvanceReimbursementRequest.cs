using Microsoft.AspNetCore.Mvc;

namespace EA.Api.PO.ViewModels
{
    public class AdvanceReimbursementRequest : WorkflowRequest
    {
        /// <summary>
        /// Số đề nghị
        /// </summary>
        public string Code { get; set; } = null!;

        public Guid? EmployeeId { get; set; }

        public string? EmployeeCode { get; set; }

        public string? EmployeeName { get; set; }

        public string? CurrencyCode { get; set; }

        public decimal? ExchangeRate { get; set; }

        public string? Calculation { get; set; }

        /// <summary>
        /// Tiền tạm ứng
        /// </summary>
        public decimal? AmountAdvance { get; set; }

        /// <summary>
        /// Ngày hoàn ứng
        /// </summary>
        public DateTime? Date { get; set; }

        /// <summary>
        /// Tiền hoàn ứng
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Lý do
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedByName { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedByName { get; set; }

        public string? File { get; set; }

        /// <summary>
        /// Mã trạng thái
        /// </summary>
        public string? CurrentProcessCode { get; set; }

        /// <summary>
        /// Tên trạng thái
        /// </summary>
        public string? CurrentProcessName { get; set; }

        /// <summary>
        /// Tên người xử lý
        /// </summary>
        public string? Approver { get; set; }

        /// <summary>
        /// LoginId của người xử lý
        /// </summary>
        public string? ApproverId { get; set; }

        /// <summary>
        /// LoginId ucra người có quyền nhìn thấy phiếu
        /// </summary>
        public string? WatcherId { get; set; }

        /// <summary>
        /// Lý do chọn NCC
        /// </summary>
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

        public decimal? DecimalField1 { get; set; }

        public decimal? DecimalField2 { get; set; }

        public decimal? DecimalField3 { get; set; }

        public decimal? DecimalField4 { get; set; }

        public decimal? DecimalField5 { get; set; }

        public int? IntField1 { get; set; }

        public int? IntField2 { get; set; }

        public int? IntField3 { get; set; }

        public bool? BitField1 { get; set; }

        public bool? BitField2 { get; set; }

        public bool? BitField3 { get; set; }

        public List<FileRequest>? Files { get; set; }

        public List<EditAdvanceReimbursementDetailRequest>? Detail { get; set; }
    }
    public class AddAdvanceReimbursementRequest : AdvanceReimbursementRequest
    {
        public string? ModuleCode { get; set; }
        public bool? IsAuto { get; set; }
    }
    public class EditAdvanceReimbursementRequest : AddAdvanceReimbursementRequest
    {
        public Guid Id { get; set; }
    }
    public class ListBoxAdvanceReimbursementRequest : ListBoxRequest
    {
        [FromQuery(Name = "$status")]
        public int? Status { get; set; }
    }
    public class UpdateAdvanceReimbursementStatusRequest
    {
        public Guid Id { get; set; }
        public int Status { get; set; }
    }
}
