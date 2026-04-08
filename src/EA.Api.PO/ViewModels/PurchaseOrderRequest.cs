using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlTypes;

namespace EA.Api.PO.ViewModels
{
    public class PurchaseOrderRequest: DynamicObjectRequest
    {
        public Guid? Id { get; set; }
        public string? Code { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid? PurchaseTermsId { get; set; }
        public string? PurchaseTermsName { get; set; }
        public string? PurchaseTermsContent { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public Guid? VendorAddressId { get; set; }
        public Guid? ContractId { get; set; }
        public string? ContractCode { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? FromContractStartDate { get; set; }
        public DateTime? FromContractEndDate { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public string? PurchaseType { get; set; }
        public int? DiscountType { get; set; }
        public decimal? DiscountPercent { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public int? Status { get; set; }
        public Guid? PaymentTermId { get; set; }
        public string? PaymentTermName { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public string? Tax { get; set; }
        public decimal? TaxRate { get; set; }
        public string? PaymentTermContent { get; set; }

        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public int? PaymentStatus { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public Guid? ShippingMethodId { get; set; }
        public string? ShippingMethodName { get; set; }
        public Guid? DeliveryMethodId { get; set; }
        public string? DeliveryMethodName { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? DeliveryCountry { get; set; }
        public string? DeliveryProvince { get; set; }
        public string? DeliveryDistrict { get; set; }
        public string? DeliveryWard { get; set; }
        public int? ReceiptStatus { get; set; }
        public string? Note { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? GroupEmployeeId { get; set; }
        public string? GroupEmployeeCode { get; set; }
        public string? GroupEmployeeName { get; set; }
        public Guid? PurchaseEmployeeId { get; set; }
        public string? PurchaseEmployeeCode { get; set; }
        public string? PurchaseEmployeeName { get; set; }
        public Guid? PriceListId { get; set; }
        public string? PriceListName { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? ModuleCode { get; set; }
        public int? IsAuto { get; set; }
        public string? PurchaseRequestCode { get; set; }
        public string? ContractMappingOrderDetail { get; set; }
        public decimal? TotalAmount { get; set; }
        public Boolean? IsTransferProcess { get; set; }
        public Boolean? HasWorkflow { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public Guid? PurchaseContent { get; set; }
        public string? WatcherId { get; set; }
        public string? DeliveryCondition { get; set; }
        public string? ObjectDeclareTax { get; set; }
        public string? ObjectDeclareTaxName { get; set; }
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
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<FilePermissionRequest>? Files { get; set; }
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
        public List<EditPurchaseOrderDetailRequest>? Details { get; set; }
        public List<EditPurchaseOrderServiceAddRequestt>? ListServiceAdd { get; set; }
        public List<AddOrderPaidRequest>? ListOrderPaid { get; set; }
        public List<AddOrderInvoiceRequest>? ListOrderInvoice { get; set; }
        public List<ExpectedDeliveryDto>? ListExpectedDelivery { get; set; }
        public List<PaymentPlanDto>? ListPaymentPlan { get; set; }
        public List<PurchaseCostDto>? ListPurchaseCost { get; set; }
        public List<ReceiptGoodDto>? ListReceiptGoods { get; set; }
    }
    public class AddPurchaseOrderRequest : PurchaseOrderRequest
    {
        public string? ModuleCode { get; set; }
        public int? IsAuto { get; set; }
    }
    public class EditPurchaseOrderRequest : PurchaseOrderRequest
    {
        
    }
    public class ProcessPurchaseOrderRequest
    {
        public Guid Id { get; set; }
        public string? ApproveComment { get; set; }
        public int Status { get; set; }
    }
    public class GetItemRequest
    {
        public Guid Id { get; set; }
        public string? Screen { get; set; }
        public string? CultureName { get; set; }
    }
    public class PurchaseProductRequest
    {
        [FromQuery(Name = "$notCancel")]
        public int? NotCancel { get; set; }
        [FromQuery(Name = "$purchaseRequestCode")]
        public string? PurchaseRequestCode { get; set; }
        public PurchaseProductParams ToBaseQuery() => new PurchaseProductParams
        {
            NotCancel = NotCancel,
            PurchaseRequestCode = PurchaseRequestCode
        };
    }

    public class PurchaseOrderPagingRequest : FilterQuery
    {
        public Boolean? IsCombobox { get; set; }
    }

    public class POGetListBoxRq
    {
        public string? VendorCode { get; set; }
        public Guid? VendorId { get; set; }
        public Guid? PurchaseTypeId { get; set; }
        public Guid? OrganizationId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Code { get; set; }
        public string? CurrencyCode { get; set; }
        public string? Currency { get; set; }
        public int? Status { get; set; }
        public int? RequestPaymentStatus { get; set; }
        public int? PaymentStatus { get; set; }
        public int? ReceiptStatus { get; set; }
        public int? PageSize { get; set; }
        public string? Keyword { get; set; }
        public string? TypeScreen { get; set; }
        public string? ObjectDeclareTax { get; set; }
        public int? PurchaseForm { get; set; }
        public int? TypeCheck { get; set; }
        public string? TypeRequest { get; set; }
    }

    public class UpdateReceiptStatusRequest
    {
        public Guid Id { get; set; }
        public int ReceiptStatus { get; set; }
    }

    public class UpdatePOCancelRequest
    {
        public Guid Id { get; set; }
        public int? StatusCancel { get; set; }
        public int? IsStatusCancel { get; set; }
        public string? Reason { get; set; }
        public string? ContentCancel { get; set; }
        public string? CommentCancel { get; set; }
        public Guid? UserIdCancel { get; set; }
        public string? UserNameCancel { get; set; }
        public Guid? DepartmentIdCancel { get; set; }
        public string? DepartmentNameCancel { get; set; }
    }
}
