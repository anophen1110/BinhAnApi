#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách hợp đồng
    /// </summary>
    public partial class PurchaseContract : DynamicObject, IAggregateRoot
    {
        public PurchaseContract()
        {
            PurchaseOrders = new HashSet<PurchaseOrder>();
            PurchaseProducts = new HashSet<PurchaseProduct>();
            OrderMappingContracts = new HashSet<OrderMappingContract>();
        }
        public Guid OrganizationId { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public int? Type { get; set; }
        public Guid? ParentId { get; set; }
        public string? ParentCode { get; set; }
        public string? AbstractText { get; set; }
        public Guid? ContractTypeId { get; set; }
        public string? ContractTypeCode { get; set; }
        public string? ContractTypeName { get; set; }
        /// <summary>
        /// Ngày ký hợp đồng
        /// </summary>
        public DateTime? SignDate { get; set; }
        /// <summary>
        /// Thời gian bắt đầu hiệu lực
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// Thời gian kết thúc hiệu lực
        /// </summary>
        public DateTime? EndDate { get; set; }
        public int? ValidityStatus { get; set; }
        public string? TaxCode { get; set; }
        /// <summary>
        /// Hạn giao hàng
        /// </summary>
        public DateTime? DeliveryDate { get; set; }
        /// <summary>
        /// Hạn thanh toán
        /// </summary>
        public DateTime? PaymentDate { get; set; }

        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCode { get; set; }
        public Guid? VendorContactId { get; set; }
        public string? VendorContactName { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? VendorAddress { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public string? CurrencyName { get; set; }
        public string? CurrencyCode { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string? GroupEmployeeCode { get; set; }
        public string? GroupEmployeeName { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? Note { get; set; }
        /// <summary>
        /// 0- Nháp, 1-Đã xác nhận, 2-Huỷ
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? ContractTermId { get; set; }
        public string? ContractTermName { get; set; }
        public string? ContractTermContent { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? PaymentTermId { get; set; }
        public string? PaymentTermName { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? FromOrder { get; set; }
        public DateTime? FromOrderStartDate { get; set; }
        public DateTime? FromOrderEndDate { get; set; }
        public decimal? ValueLiquidation { get; set; }
        public DateTime? LiquidationDate { get; set; }
        public string? LiquidationReason { get; set; }
        public bool? IsBeforeUsingSoftware { get; set; }
        public decimal? ValueImplemented { get; set; }
        public decimal? ValuePaid { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? File { get; set; }
        /// <summary>
        /// Đại diện bên bán
        /// </summary>
        public string? RepresentedSale { get; set; }
        public Guid? RepresentedSaleId { get; set; }
        /// <summary>
        /// Đại diện bên mua
        /// </summary>
        public string? RepresentedPurchase { get; set; }
        public Guid? RepresentedPurchaseId { get; set; }
        public bool? IsCreatedByPurchaseOrder { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? PurchaseForm { get; set; }
        public Guid? ObjectDeclareTax { get; set; }
        public string? ObjectDeclareTaxName { get; set; }
        public Guid? PaymentUnitId { get; set; }
        public string? PaymentUnitName { get; set; }
        public string? AccountNumber { get; set; }
        public Guid? BankId { get; set; }
        public string? BankCode { get; set; }
        public string? BankName { get; set; }
        public string? BankBranch { get; set; }
        public string? Module { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public string? TextField6 { get; set; }
        public string? TextField7 { get; set; }
        public string? TextField8 { get; set; }
        public string? TextField9 { get; set; }
        public string? TextField10 { get; set; }
        public string? TextField11 { get; set; }
        public string? TextField12 { get; set; }
        public string? TextField13 { get; set; }
        public string? TextField14 { get; set; }
        public string? TextField15 { get; set; }
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public decimal? DecimalField6 { get; set; }
        public decimal? DecimalField7 { get; set; }
        public decimal? DecimalField8 { get; set; }
        public decimal? DecimalField9 { get; set; }
        public decimal? DecimalField10 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public int? IntField4 { get; set; }
        public int? IntField5 { get; set; }
        public bool? BoolField1 { get; set; }
        public bool? BoolField2 { get; set; }
        public bool? BoolField3 { get; set; }
        public bool? BoolField4 { get; set; }
        public bool? BoolField5 { get; set; }
        public DateTime? DateField1 { get; set; }
        public DateTime? DateField2 { get; set; }
        public DateTime? DateField3 { get; set; }
        public DateTime? DateField4 { get; set; }
        public DateTime? DateField5 { get; set; }

        public virtual ContractType? ContractType { get; set; }
        public virtual Terms? Terms { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual PaymentTerm? PaymentTerm { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; }
        public virtual ICollection<PurchaseProduct> PurchaseProducts { get; set; }
        public virtual ICollection<OrderMappingContract> OrderMappingContracts { get; set; }
    }
    public partial class PurchaseContractPaging : PurchaseContract
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public string? AbstractText { get; set; }
        public Guid? ContractTypeId { get; set; }
        public string? ContractTypeCode { get; set; }
        public string? ContractTypeName { get; set; }
        /// <summary>
        /// Ngày ký hợp đồng
        /// </summary>
        public DateTime? SignDate { get; set; }
        /// <summary>
        /// Thời gian bắt đầu hiệu lực
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// Thời gian kết thúc hiệu lực
        /// </summary>
        public DateTime? EndDate { get; set; }
        public int? ValidityStatus { get; set; }
        public string? TaxCode { get; set; }
        /// <summary>
        /// Hạn giao hàng
        /// </summary>
        public DateTime? DeliveryDate { get; set; }
        /// <summary>
        /// Hạn thanh toán
        /// </summary>
        public DateTime? PaymentDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? VendorCode { get; set; }
        public string? Vendor { get; set; }

        public Guid? VendorContactId { get; set; }
        public string? VendorContactName { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? VendorAddress { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public string? CurrencyName { get; set; }
        public string? CurrencyCode { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string? GroupEmployeeCode { get; set; }
        public string? GroupEmployeeName { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? Note { get; set; }
        /// <summary>
        /// 0- Nháp, 1-Đã xác nhận, 2-Huỷ
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? ContractTermId { get; set; }
        public string? ContractTermName { get; set; }
        public string? ContractTermContent { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? PaymentTermId { get; set; }
        public string? PaymentTermName { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? FromOrder { get; set; }
        public DateTime? FromOrderStartDate { get; set; }
        public DateTime? FromOrderEndDate { get; set; }
        public decimal? ValueLiquidation { get; set; }
        public DateTime? LiquidationDate { get; set; }
        public string? LiquidationReason { get; set; }
        public bool? IsBeforeUsingSoftware { get; set; }
        public decimal? ValueImplemented { get; set; }
        public decimal? ValuePaid { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public string? File { get; set; }
        /// <summary>
        /// Đại diện bên bán
        /// </summary>
        public string? RepresentedSale { get; set; }
        public Guid? RepresentedSaleId { get; set; }
        /// <summary>
        /// Đại diện bên mua
        /// </summary>
        public string? RepresentedPurchase { get; set; }
        public Guid? RepresentedPurchaseId { get; set; }
        public bool? IsCreatedByPurchaseOrder { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? Module { get; set; }
    }
}
