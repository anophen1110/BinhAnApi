#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ObjectBank : Entity, IAggregateRoot
    {
        public Guid ObjectId { get; set; }
        public string Name { get; set; }
        public string BankBranch { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng mặc định
        /// </summary>
        public bool? Default { get; set; }
        public int? Status { get; set; }
        public int? SortOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }
        public Guid? BankId { get; set; }
        public string? BankCode { get; set; }
        public string? BankShortName { get; set; }
        public string? SwiftCode { get; set; }
        public string? Address { get; set; }
        public virtual Bank Bank { get; set; }
        public virtual Object Object { get; set; }
    }
}