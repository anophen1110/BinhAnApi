using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class ObjectBankRequest
    {
        public Guid? Id { get; set; }
        public Guid? ObjectId { get; set; }
        public Guid? BankId { get; set; }
        public string? BankShortName { get; set; }
        public string? Name { get; set; }
        public string? BankName { get; set; }
        public string? BankCode { get; set; }
        public string? BankBranch { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }
        public string? SwiftCode { get; set; }
        public string? Address { get; set; }
        public bool? Default { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
    }
    public class AddObjectBankRequest : ObjectBankRequest
    {
    }
    public class EditObjectBankRequest : ObjectBankRequest
    {
        public Guid Id { get; set; }
        
    }
    public class ObjectBankEditByObjectRequest
    {
        public Guid ObjectId { get; set; }
        public List<ObjectBankRequest> ListBank { get; set; }
    }
}
