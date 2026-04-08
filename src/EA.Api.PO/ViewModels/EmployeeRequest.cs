using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace EA.Api.PO.ViewModels
{
    public class EmployeeRequest
    {
        public bool? IsAuto { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsVendor { get; set; }
        public string? Code { get; set; }
        public Guid AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public string? Image { get; set; }
        public string? Phone { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        public int? Gender { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public string? TaxCode { get; set; }
        public string? GroupEmployee { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }

    }

    public class AddEmployeeRequest: EmployeeRequest
    {
        public List<AddGroupEmployeeMappingRequest>? Groups { get; set; }
        public List<AddVendorAddressRequest>? ListAddress { get; set; }
        public List<AddVendorBankRequest>? ListBank { get; set; }
        public List<AddVendorContactRequest>? ListContact { get; set; }
    }

    public class EmployeePagingRequest : FilterQuery
    {
        public int? Status { get; set; }
        public Guid? GroupId { get; set; }
    }

    public class EditEmployeeRequest : EmployeeRequest
    {
        public Guid Id { get; set; }
        public List<EditVendorAddressRequest>? ListAddress { get; set; }
        public List<EditVendorBankRequest>? ListBank { get; set; }
        public List<EditVendorContactRequest>? ListContact { get; set; }
        public List<EditGroupEmployeeMappingRequest>? Groups { get; set; }
        public List<DeleteGroupEmployeeMappingRequest>? Deletes { get; set; }
    }

}
