using EA.Application.PO.DTOs;

namespace EA.Api.PO.ViewModels
{
    public class RequestAquoteRequest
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
        public int? IsAuto { get; set; }
        public List<FileRequest> Files { get; set; }
        public List<RequestAquoteProductDto> Details { get; set; }
    }
}
