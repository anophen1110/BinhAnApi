

namespace EA.Application.PO.DTOs
{
    public class RequestAquoteDto
    {
        public Guid? Id { get; set; }
        public string? Code { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? DepartmentName { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
        public DateTime? CompletionConfirmationDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? RequestDeadlineDate { get; set; }
        public List<RequestAquoteProductDto>? Details { get; set; }
        public List<FileDto>? Files { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
