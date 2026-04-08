

namespace EA.Application.PO.DTOs
{
    public class ObjectContactDto
    {
        public Guid Id { get; set; }
        public Guid? ObjectId { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        public int? Gender { get; set; }
        public string? Facebook { get; set; }
        public string? Department { get; set; }
        public string? Tags { get; set; }
        public string? Address { get; set; }
        public string Name { get; set; } = null!;
        public string? JobTitle { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Note { get; set; }
        public bool? Default { get; set; }
        /// <summary>
        /// Trạng thái: 1-Sử dụng, 0-Không sử dụng
        /// </summary>
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
