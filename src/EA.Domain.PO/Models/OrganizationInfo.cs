#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Thông tin tổ chức
    /// </summary>
    public partial class OrganizationInfo : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }
        public Guid VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public bool? MainOrganization { get; set; }
        public Guid? OrganizationId { get; set; }
        public string? Phone { get; set; }
        public string? Representative { get; set; }
        public int? Status { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }

        public virtual Vendor Vendor { get; set; } = null!;
    }
}
