

using EA.Domain.PO.Models;
using System.Data.SqlTypes;

namespace EA.Application.PO.DTOs
{
    public class VendorAddressDto
    {
        public Guid Id { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ZipCode { get; set; }    
        public bool? BillingDefault { get; set; }
        public bool? ShippingDefault { get; set; }
        public string? Note { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }        
    }
}
