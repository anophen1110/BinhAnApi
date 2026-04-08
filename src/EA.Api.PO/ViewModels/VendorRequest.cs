using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using System.Data.SqlTypes;

namespace EA.Api.PO.ViewModels
{
  public class VendorRequest
    {
        public int? Type { get; set; }
        public bool? IsCustomer { get; set; }
        public bool? IsVendor { get; set; }
        public bool? IsEmployee { get; set; }
        public string? Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? ShortName { get; set; }
        public string? Image { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Fax { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public string? Address { get; set; }
        /// <summary>
        /// Mã bưu chính
        /// </summary>
        public string? ZipCode { get; set; }
        public string? Website { get; set; }
        public string? TaxCode { get; set; }
        public string? BusinessSector { get; set; }
        public string? CompanySize { get; set; }
        public decimal? Capital { get; set; }
        /// <summary>
        /// Ngày thành lập. Chỉ hiển thị khi Type = 1
        /// </summary>
        public DateTime? EstablishedDate { get; set; }
        public string? Tags { get; set; }
        /// <summary>
        /// Trạng thái: 1-Sử dụng, 0-Không sử dụng
        /// </summary>
        public int? Status { get; set; }
        public Guid? GroupVendorId { get; set; }
        public string? GroupVendorName { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string? GroupEmployeeName { get; set; }
        public string? Note { get; set; }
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
        public string? IdNumber { get; set; }
        /// <summary>
        /// Ngày cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public DateTime? DateOfIssuanceId { get; set; }
        /// <summary>
        /// Nơi cấp CMT/CCCD.  Chỉ hiện thị khi Type = 0
        /// </summary>
        public string? PlaceOfIssuanceId { get; set; }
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
        public string? CurrencyCode { get; set; }
        /// <summary>
        /// Tiền tệ chính
        /// </summary>
        public string? CurrencyName { get; set; }
        public Guid? PaymentTermId { get; set; }
        public string? PaymentTermName { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public string? ModuleCode { get; set; }
        public int? IsAuto { get; set; }
    }
    public class AddVendorRequest : VendorRequest
    {
        public List<AddVendorAddressRequest>? ListAddress { get; set; }
        public List<AddVendorContactRequest>? ListContact { get; set; }
        public List<AddVendorBankRequest>? ListBank { get; set; }
    }

    public class AddVendorManyRequest 
    {
        public List<VendorRequest> Vendor { get; set; } = new List<VendorRequest>();
        public List<AddVendorAddressRequest>? ListAddress { get; set; } = new List<AddVendorAddressRequest>();
        public List<AddVendorContactRequest>? ListContact { get; set; } = new List<AddVendorContactRequest>();
        public List<AddVendorBankRequest>? ListBank { get; set; } = new List<AddVendorBankRequest>(); 
    }
    public class EditVendorRequest : AddVendorRequest
    {
        public string Id { get; set; }
        public List<EditVendorAddressRequest>? ListAddress { get; set; }
        public List<EditVendorContactRequest>? ListContact { get; set; }
        public List<EditVendorBankRequest>? ListBank { get; set; }
        public List<IdRequest>? ListDeleteAddress { get; set; }
        public List<IdRequest>? ListDeleteContactInfo { get; set; }
        public List<IdRequest>? ListDeleteBank { get; set; }
    }
    public class VendorFilterQuery: FilterQuery
    {
        public bool? WithEmployee { get; set;}
    }
}
