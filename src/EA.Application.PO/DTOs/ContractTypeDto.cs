

using EA.Domain.PO.Models;
using System.Data.SqlTypes;

namespace EA.Application.PO.DTOs
{
    public class ContractTypeDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public bool? CheckBoxA { get; set; }
        public bool? CheckBoxB { get; set; }
        public Guid? OrganizationId { get; set; }
    }
}
