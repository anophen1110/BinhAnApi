#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class Object : Entity, IAggregateRoot
    {
        public Object()
        {
            ObjectWorkProcess = new HashSet<ObjectWorkProcess>();
            ObjectAddresses = new HashSet<ObjectAddress>();
            ObjectBanks = new HashSet<ObjectBank>();
            ObjectContacts = new HashSet<ObjectContact>();
            PriceLists = new HashSet<PriceList>();
        }

        /// <summary>
        /// Loại khách hàng: 0_Cá nhân, 1_Doanh nghiệp
        /// </summary>
        public int? Type { get; set; }
        public int? Scope { get; set; }
        public bool? IsVendor { get; set; }
        public bool? IsEmployee { get; set; }
        public bool? IsCustomer { get; set; }
        public string Image { get; set; }
        public string Code { get; set; }
        public string? ShortName { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string Address { get; set; }
        /// <summary>
        /// Mã bưu chính
        /// </summary>
        public string ZipCode { get; set; }
        public string Website { get; set; }
        public string TaxCode { get; set; }
        public string BusinessSector { get; set; }
        public string CompanySize { get; set; }
        public decimal? Capital { get; set; }
        /// <summary>
        /// Ngày thành lập. Chỉ hiển thị khi Type = 1
        /// </summary>
        public DateTime? EstablishedDate { get; set; }
        public string Tags { get; set; }
        /// <summary>
        /// Trạng thái: 1-Sử dụng, 0-Không sử dụng
        /// </summary>
        public int? CalculatePayment { get; set; }
        public int? Status { get; set; }
        public Guid? GroupVendorId { get; set; }
        public string GroupVendorName { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string GroupEmployeeName { get; set; }
        public string GroupEmployee { get; set; }
        public string Note { get; set; }
        /// <summary>
        /// Giới tính. 0-Nam, 1-Nữ, 2-Khác. Chỉ hiện thị khi Type = 0
        /// </summary>
        public int? Gender { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        /// <summary>
        /// Số CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public string IdNumber { get; set; }
        /// <summary>
        /// Ngày cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public DateTime? DateOfIssuanceId { get; set; }
        /// <summary>
        /// Nơi cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public string PlaceOfIssuanceId { get; set; }
        /// <summary>
        /// Công nợ
        /// </summary>
        public decimal? Debt { get; set; }
        /// <summary>
        /// Hạn mức công nợ
        /// </summary>
        public decimal? DebtLimit { get; set; }
        /// <summary>
        /// Tiền tệ chính
        /// </summary>
        public string CurrencyCode { get; set; }
        /// <summary>
        /// Tiền tệ chính
        /// </summary>
        public string CurrencyName { get; set; }
        public Guid? AccountId { get; set; }
        public string AccountEmail { get; set; }
        public string AccountName { get; set; }
        public Guid? PaymentTermId { get; set; }
        public string PaymentTermName { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }
        public Guid? OrganizationId { get; set; }
        public Guid? DeliveryConditionId { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public string? MainService { get; set; }
        public string? DeliveryDateText { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public bool? IsManufacture { get; set; }
        public bool? IsCustomsAgency { get; set; }
        public bool? IsAgency { get; set; }
        public string? File { get; set; }
        public string? OldCustomerCode { get; set; }
        public virtual ICollection<ObjectAddress> ObjectAddresses { get; set; }
        public virtual ICollection<ObjectBank> ObjectBanks { get; set; }
        public virtual ICollection<ObjectContact> ObjectContacts { get; set; }
        public virtual ICollection<PriceList> PriceLists { get; set; }
        public virtual ICollection<ObjectWorkProcess> ObjectWorkProcess { get; set; }
    }
}