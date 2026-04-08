
namespace EA.Application.PO.DTOs
{
    public class ObjectBankDto
    {
        public Guid Id { get; set; }
        public Guid? ObjectId { get; set; }
        public Guid? BankId { get; set; }
        public string? Name { get; set; }
        public string? BankName { get; set; }
        public string? BankCode { get; set; }
        public string? BankBranch { get; set; }
        public string? BankShortName { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }
        public string? SwiftCode { get; set; }
        public string? Address { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public bool? Default { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }
}
