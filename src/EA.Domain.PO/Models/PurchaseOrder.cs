#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách đơn hàng
    /// </summary>
    public partial class PurchaseOrder : DynamicObject, IAggregateRoot
    {
        public PurchaseOrder()
        {
            PurchaseOrderServiceAdds = new HashSet<PurchaseOrderServiceAdd>();
            PurchaseProducts = new HashSet<PurchaseProduct>();
            PaymentRequestDetails = new HashSet<PaymentRequestDetail>();
            OrderPaids = new HashSet<OrderPaid>();
            OrderInvoices = new HashSet<OrderInvoice>();
            PurchaseRequestMappingOrders = new HashSet<PurchaseRequestMappingOrder>();
            PurchaseDiscounts = new HashSet<PurchaseDiscount>();
            AdvanceRequestDetails = new HashSet<AdvanceRequestDetail>();
            OrderMappingContracts = new HashSet<OrderMappingContract>();
            PaymentPlans = new HashSet<PaymentPlan>();
            PurchaseCosts = new HashSet<PurchaseCost>();
            ReceiptGoods = new HashSet<ReceiptGood>();
            RequestInspections = new HashSet<RequestInspection>();
        }

        public Guid Id { get; set; }
        public string Code { get; set; } = null!;
        public Guid OrganizationId { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public Guid? VendorAddressId { get; set; }

        //public Guid? ObjectId { get; set; }
        //public string ObjectCode { get; set; }
        //public string ObjectName { get; set; }
        //public Guid? ObjectAddressId { get; set; }
        //public string ObjectAddress { get; set; }
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? FromContractStartDate { get; set; }
        public DateTime? FromContractEndDate { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        /// <summary>
        /// Ngày đặt hàng
        /// </summary>
        public DateTime? PurchaseDate { get; set; }
        /// <summary>
        /// Trạng thái: 0-Nháp, 1-Đã xác nhận, 2-Hủy
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? PaymentTermId { get; set; }
        public string? PaymentTermName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        /// <summary>
        /// 0: Chưa thanh toán, 1 - thanh toán một phần, 2- đã thanh toán
        /// </summary>
        public int? PaymentStatus { get; set; }
        /// <summary>
        /// Kho
        /// </summary>
        public Guid? WarehouseId { get; set; }
        /// <summary>
        /// Kho
        /// </summary>
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        /// <summary>
        /// Ngày nhận hàng dự kiến
        /// </summary>
        public DateTime? ExpectedDate { get; set; }
        public Guid? ShippingMethodId { get; set; }
        public string? ShippingMethodName { get; set; }
        public string? DeliveryMethodName { get; set; }
        public Guid? DeliveryMethodId { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? DeliveryCountry { get; set; }
        public string? DeliveryProvince { get; set; }
        public string? DeliveryDistrict { get; set; }
        public string? DeliveryWard { get; set; }
        /// <summary>
        /// Trạng thái nhận hàng: 0-Chờ nhập kho, 1-Nhập kho 1 phần, 2-Đã nhập kho
        /// </summary>
        public int? ReceiptStatus { get; set; }
        public string? Note { get; set; }
        public string? File { get; set; }
        /// <summary>
        /// Điều khoản thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string? GroupEmployeeCode { get; set; }
        public string? GroupEmployeeName { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public Guid? PriceListId { get; set; }
        public string? PriceListName { get; set; }
        public int? CreatedByType { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public decimal? TotalAmount { get; set; }
        public bool? IsCreatedContract { get; set; }
        public bool? IsCreatedByContract { get; set; }
        public Guid? PurchaseTermsId { get; set; }
        public string? PurchaseTermsName { get; set; }
        public string? PurchaseTermsContent { get; set; }
        public Guid? PurchaseContent { get; set; }
        public string? WatcherId { get; set; }
        public string? DeliveryCondition { get; set; }
        public string? ObjectDeclareTaxName { get; set; }
        public string? ObjectDeclareTax { get; set; }
        public string? AddressShipping { get; set; }
        public Guid? EmployeeContactId { get; set; }
        public string? EmployeeContactCode { get; set; }
        public string? EmployeeContactName { get; set; }
        public string? InvoiceNumber { get; set; }
        public bool? HasInvoice { get; set; }
        public int? ImportWarehouseForm { get; set; }
        public int? DebtDay { get; set; }
        public int? PurchaseForm { get; set; }
        public int? TypeWorkflow { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? DateCancel { get; set; }
        public Guid? UserIdCancel { get; set; }
        public string? UserNameCancel { get; set; }
        public Guid? DepartmentIdCancel { get; set; }
        public string? DepartmentNameCancel { get; set; }
        public int? StatusCancel { get; set; }
        public int? IsStatusCancel { get; set; }
        public string? Reason { get; set; }
        public string? ContentCancel { get; set; }
        public string? CommentCancel { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public string? Tax { get; set; }
        public decimal? TaxRate { get; set; }
        public string? PaymentTermContent { get; set; }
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
        public decimal? AmountPayment { get; set; }
        public virtual PurchaseContract? Contract { get; set; }
        public virtual DeliveryMethod? DeliveryMethod { get; set; }
        public virtual GroupEmployee? GroupEmployee { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual PurchaseType? PurchaseTypeNavigation { get; set; }
        public virtual ShippingMethod? ShippingMethod { get; set; }


        //public virtual Object Object { get; set; }
        //public virtual ObjectAddress ObjectAddressNavigation { get; set; }

        public virtual Terms? Terms { get; set; }
        public virtual ICollection<RequestInspection> RequestInspections { get; set; }
        public virtual ICollection<PurchaseRequestMappingOrder> PurchaseRequestMappingOrders { get; set; }
        public virtual ICollection<PurchaseOrderServiceAdd> PurchaseOrderServiceAdds { get; set; }
        public virtual ICollection<PurchaseProduct> PurchaseProducts { get; set; }
        public virtual ICollection<PaymentRequestDetail> PaymentRequestDetails { get; set; }
        public virtual ICollection<OrderInvoice> OrderInvoices { get; set; }
        public virtual ICollection<OrderPaid> OrderPaids { get; set; }
        public virtual ICollection<PurchaseDiscount> PurchaseDiscounts { get; set; }
        public virtual ICollection<AdvanceRequestDetail> AdvanceRequestDetails { get; set; }
        public virtual ICollection<OrderMappingContract> OrderMappingContracts { get; set; }
        public virtual ICollection<PaymentPlan> PaymentPlans { get; set; }
        public virtual ICollection<PurchaseCost> PurchaseCosts { get; set; }
        public virtual ICollection<ReceiptGood> ReceiptGoods { get; set; }
    }
}
