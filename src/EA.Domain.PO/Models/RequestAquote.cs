#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Yêu cầu báo giá
    /// </summary>
    public partial class RequestAquote : Entity, IAggregateRoot
    {
        public RequestAquote()
        {
            RequestAquoteProducts = new HashSet<RequestAquoteProduct>();
        }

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
        public string? File { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual ICollection<RequestAquoteProduct> RequestAquoteProducts { get; set; }
    }
}
