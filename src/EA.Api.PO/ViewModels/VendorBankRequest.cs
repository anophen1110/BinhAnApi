using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class VendorBankRequest
    {
        public Guid? VendorId { get; set; }
        public Guid? EmployeeId { get; set; }
        public Guid? BankId { get; set; }
        public string? BankShortName { get; set; }
        public string? BankName { get; set; }
        public string? BankCode { get; set; }
        public string? BankBranch { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }
        public bool? IsDefault { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
    }
    public class AddVendorBankRequest : VendorBankRequest
    {
    }
    public class EditVendorBankRequest : VendorBankRequest
    {
        public Guid Id { get; set; }
        
    }
}
