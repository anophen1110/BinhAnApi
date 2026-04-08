using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PurchaseOrderCommand : DynamicObjectCommand
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid OrganizationId { get; set; }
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
        public decimal? TotalAmount { get; set; }
        public string? File { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public Guid? PurchaseTermsId { get; set; }
        public string? PurchaseTermsName { get; set; }
        public string? PurchaseTermsContent { get; set; }
        public string? ContractMappingOrderDetail { get; set; }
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
        public string? DateCancel { get; set; }
        public Guid? UserIdCancel { get; set; }
        public string? UserNameCancel { get; set; }
        public Guid? DepartmentIdCancel { get; set; }
        public string? DepartmentNameCancel { get; set; }
        public int? StatusCancel { get; set; }
        public int? IsStatusCancel { get; set; }
        public string? Reason { get; set; }
        public string? ContentCancel { get; set; }
        public string? CommentCancel { get; set; }
        public Boolean? IsTransferProcess { get; set; }
        public Boolean? HasWorkflow { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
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
        public List<OrderInvoiceDto>? ListInvoice { get; set; }
        public List<OrderPaidDto>? ListPaid { get; set; }
        public List<PurchaseProductDto>? Details { get; set; }
        public List<PurchaseOrderServiceAddDto>? ListServiceAdd { get; set; }
        public List<ExpectedDeliveryDto>? ListExpectedDelivery { get; set; }
        public List<PaymentPlanDto>? ListPaymentPlan { get; set; }
        public List<PurchaseCostDto>? ListPurchaseCost { get; set; }
        public List<ReceiptGoodDto>? ListReceiptGood { get; set; }
    }

    public class PurchaseOrderUploadFileCommand : PurchaseOrderCommand
    {
        public PurchaseOrderUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidPurchaseOrder(IPurchaseOrderRepository _context)
        {
            ValidationResult = new PurchaseOrderUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class POApproveCommand : PurchaseOrderCommand
    {
        public POApproveCommand(Guid id, int status, string comment)
        {
            Id = id; Status = status ; ApproveComment = comment; 
        }
    }

    public class ReceiptStatusCommand : PurchaseOrderCommand
    {
        public ReceiptStatusCommand(Guid id, int receiptStatus)
        {
            Id = id; ReceiptStatus = receiptStatus;
        }
    }


    public class PurchaseOrderAddCommand : PurchaseOrderCommand
    {
        public PurchaseOrderAddCommand(
            Guid id,
            Guid organizationId,
            string code,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            string? vendorAddress,
            Guid? vendorAddressId,
            Guid? contractId,
            string? contractCode,
            DateTime? paymentDate,
            DateTime? fromContractStartDate,
            DateTime? fromContractEndDate,
            Guid? purchaseTypeId,
            string? purchaseType,
            int? discountType,
            decimal? discountPercent,
            DateTime? purchaseDate,
            int? status,
            Guid? paymentTermId,
            string? paymentTermName,
            string? paymentTermContent,
            Guid?   taxCategoryId,
            string? tax,
            decimal? taxRate,
            string? currency,
            string? currencyName,
            decimal? exchangeRate,
            string? calculation,
            int? paymentStatus,
            Guid? warehouseId,
            string? warehouseCode,
            string? warehouseName,
            DateTime? expectedDate,
            Guid? shippingMethodId,
            string? shippingMethodName,
            string? deliveryMethodName,
            Guid? deliveryMethodId,
            string? deliveryAddress,
            string? deliveryCountry,
            string? deliveryProvince,
            string? deliveryDistrict,
            string? deliveryWard,
            int? receiptStatus,
            string? note,
            Guid? paymentMethodId,
            string? paymentMethodName,
            Guid? groupEmployeeId,
            string? groupEmployeeCode,
            string? groupEmployeeName,
            Guid? purchaseEmployeeId,
            string? purchaseEmployeeCode,
            string? purchaseEmployeeName,
            Guid? priceListId,
            string? priceListName,
            DateTime? approveDate,
            Guid? approveBy,
            string? approveByName,
            string? approveComment,
            decimal? totalAmount,
            string? file,
            Guid? purchaseTermsId,
            string? purchaseTermsName,
            string? purchaseTermsContent,
            string? cMODetail,
            Guid? purchaseContent,
            string? watcherId,
            string? deliveryCondition,
            string? objectDeclareTaxName,
            string? objectDeclareTax,
            string? addressShipping,
            Guid? employeeContactId,
            string? employeeContactCode,
            string? employeeContactName,
            string? invoiceNumber,
            bool? hasInvoice,
            int? importWarehouseForm,
            int? debtDay,
            int? purchaseForm,
            int? typeWorkflow,
            DateTime? invoiceDate,
            DateTime? deliveryDate,
            Boolean? isTransferProcess,
            Boolean? hasWorkflow,
            string? textField1,
            string? textField2,
            string? textField3,
            string? textField4,
            string? textField5,
            string? textField6,
            string? textField7,
            string? textField8,
            string? textField9,
            string? textField10,
            string? textField11,
            string? textField12,
            string? textField13,
            string? textField14,
            string? textField15,
            decimal? decimalField1,
            decimal? decimalField2,
            decimal? decimalField3,
            decimal? decimalField4,
            decimal? decimalField5,
            decimal? decimalField6,
            decimal? decimalField7,
            decimal? decimalField8,
            decimal? decimalField9,
            decimal? decimalField10,
            int? intField1,
            int? intField2,
            int? intField3,
            int? intField4,
            int? intField5,
            bool? boolField1,
            bool? boolField2,
            bool? boolField3,
            bool? boolField4,
            bool? boolField5,
            DateTime? dateField1,
            DateTime? dateField2,
            DateTime? dateField3,
            DateTime? dateField4,
            DateTime? dateField5,
            DateTime? createdDate,
            List<OrderInvoiceDto>? listInvoice,
            List<OrderPaidDto>? listPaid,
            List<PurchaseProductDto>? listDetail,
            List<PurchaseOrderServiceAddDto>? listServiceAdd,
            List<ExpectedDeliveryDto>? listExpectedDelivery,
            List<PaymentPlanDto>? listPaymentPlan,
            List<PurchaseCostDto>? listPurchaseCost,
            List<ReceiptGoodDto>? listReceiptGood,
            string? dataOption1,
string? dataOption2,
string? dataOption3,
string? dataOption4,
string? dataOption5,
string? dataOption6,
string? dataOption7,
string? dataOption8,
string? dataOption9,
string? dataOption10,
string? dataOption11,
string? dataOption12,
string? dataOption13,
string? dataOption14,
string? dataOption15,
string? dataOption16,
string? dataOption17,
string? dataOption18,
string? dataOption19,
string? dataOption20,
string? dataOption21,
string? dataOption22,
string? dataOption23,
string? dataOption24,
string? dataOption25,
string? dataOption26,
string? dataOption27,
string? dataOption28,
string? dataOption29,
string? dataOption30,
string? dataOption31,
string? dataOption32,
string? dataOption33,
string? dataOption34,
string? dataOption35,
string? dataOption36,
string? dataOption37,
string? dataOption38,
string? dataOption39,
string? dataOption40,
string? dataOption41,
string? dataOption42,
string? dataOption43,
string? dataOption44,
string? dataOption45,
string? dataOption46,
string? dataOption47,
string? dataOption48,
string? dataOption49,
string? dataOption50,
string? dataOption51,
string? dataOption52,
string? dataOption53,
string? dataOption54,
string? dataOption55,
string? dataOption56,
string? dataOption57,
string? dataOption58,
string? dataOption59,
string? dataOption60,
string? dataOption61,
string? dataOption62,
string? dataOption63,
string? dataOption64,
string? dataOption65,
string? dataOption66,
string? dataOption67,
string? dataOption68,
string? dataOption69,
string? dataOption70,
string? dataOption71,
string? dataOption72,
string? dataOption73,
string? dataOption74,
string? dataOption75,
string? dataOption76,
string? dataOption77,
string? dataOption78,
string? dataOption79,
string? dataOption80,
string? dataOption81,
string? dataOption82,
string? dataOption83,
string? dataOption84,
string? dataOption85,
string? dataOption86,
string? dataOption87,
string? dataOption88,
string? dataOption89,
string? dataOption90,
string? dataOption91,
string? dataOption92,
string? dataOption93,
string? dataOption94,
string? dataOption95,
string? dataOption96,
string? dataOption97,
string? dataOption98,
string? dataOption99,
string? dataOption100
            )
        {
            Id = id;
            OrganizationId= organizationId;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorAddress= vendorAddress;
            VendorAddressId = vendorAddressId;
            ContractId = contractId;
            ContractCode = contractCode;
            PaymentDate= paymentDate;
            FromContractStartDate= fromContractStartDate;
            FromContractEndDate= fromContractEndDate;
            PurchaseTypeId = purchaseTypeId;
            PurchaseType = purchaseType;
            DiscountType= discountType;
            DiscountPercent = discountPercent;
            PurchaseDate = purchaseDate;
            Status = status;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            CurrencyCode = currency;
            CurrencyName = currencyName;
            ExchangeRate= exchangeRate;
            Calculation = calculation;
            PaymentStatus = paymentStatus;
            WarehouseId = warehouseId;
            WarehouseCode = warehouseCode;
            WarehouseName = warehouseName;
            ExpectedDate = expectedDate;
            ShippingMethodId = shippingMethodId;
            ShippingMethodName = shippingMethodName;
            DeliveryMethodName = deliveryMethodName;
            DeliveryMethodId = deliveryMethodId;
            DeliveryAddress = deliveryAddress;
            DeliveryCountry = deliveryCountry;
            DeliveryProvince = deliveryProvince;
            DeliveryDistrict = deliveryDistrict;
            DeliveryWard = deliveryWard;
            ReceiptStatus = receiptStatus;
            Note = note;
            PaymentMethodId = paymentMethodId;
            PaymentMethodName = paymentMethodName;
            GroupEmployeeId = groupEmployeeId;
            GroupEmployeeCode = groupEmployeeCode;
            GroupEmployeeName = groupEmployeeName;
            PurchaseEmployeeId = purchaseEmployeeId;
            PurchaseEmployeeCode = purchaseEmployeeCode;
            PurchaseEmployeeName = purchaseEmployeeName;
            ApproveDate = approveDate;
            ApproveBy = approveBy;
            ApproveByName = approveByName;
            ApproveComment = approveComment;
            File = file;
            Details = listDetail;
            ListServiceAdd = listServiceAdd;
            PriceListName= priceListName;
            PriceListId= priceListId;
            ListInvoice = listInvoice;
            ListPaid= listPaid;
            TotalAmount= totalAmount;
            PurchaseTermsId = purchaseTermsId;
            PurchaseTermsName = purchaseTermsName;
            PurchaseTermsContent= purchaseTermsContent;
            ListExpectedDelivery = listExpectedDelivery;
            ContractMappingOrderDetail = cMODetail;
            ListPaymentPlan = listPaymentPlan;
            ListPurchaseCost = listPurchaseCost;
            ListReceiptGood = listReceiptGood;
            PurchaseContent = purchaseContent;
            WatcherId= watcherId;
            DeliveryCondition= deliveryCondition;
            ObjectDeclareTax = objectDeclareTax;
            ObjectDeclareTaxName = objectDeclareTaxName;
            AddressShipping = addressShipping;
            EmployeeContactId= employeeContactId;
            EmployeeContactCode= employeeContactCode;
            EmployeeContactName= employeeContactName;
            InvoiceNumber= invoiceNumber;
            HasInvoice= hasInvoice;
            ImportWarehouseForm= importWarehouseForm;
            DebtDay= debtDay;
            PurchaseForm= purchaseForm;
            TypeWorkflow= typeWorkflow;
            InvoiceDate= invoiceDate;
            DeliveryDate= deliveryDate;
            TextField1= textField1;
            TextField2= textField2;
            TextField3= textField3;
            TextField4= textField4;
            TextField5= textField5;
            TextField6= textField6;
            TextField7= textField7;
            TextField8= textField8;
            TextField9= textField9;
            TextField10= textField10;
            TextField11= textField11;
            TextField12= textField12;
            TextField13= textField13;
            TextField14= textField14;
            TextField15= textField15;
            DecimalField1= decimalField1;
            DecimalField2= decimalField2;
            DecimalField3= decimalField3;
            DecimalField4= decimalField4;
            DecimalField5= decimalField5;
            DecimalField6= decimalField6;
            DecimalField7= decimalField7;
            DecimalField8= decimalField8;
            DecimalField9= decimalField9;
            DecimalField10= decimalField10;
            IntField1= intField1;
            IntField2= intField2;
            IntField3= intField3;
            IntField4= intField4;
            IntField5= intField5;
            BoolField1= boolField1;
            BoolField2= boolField2;
            BoolField3= boolField3;
            BoolField4= boolField4;
            BoolField5= boolField5;
            DateField1= dateField1;
            DateField2= dateField2;
            DateField3= dateField3;
            DateField4= dateField4;
            DateField5= dateField5;
            HasWorkflow = hasWorkflow;
            IsTransferProcess= isTransferProcess;
            CreatedDate= createdDate;
            DataOption1 = dataOption1;
            DataOption2 = dataOption2;
            DataOption3 = dataOption3;
            DataOption4 = dataOption4;
            DataOption5 = dataOption5;
            DataOption6 = dataOption6;
            DataOption7 = dataOption7;
            DataOption8 = dataOption8;
            DataOption9 = dataOption9;
            DataOption10 = dataOption10;
            DataOption11 = dataOption11;
            DataOption12 = dataOption12;
            DataOption13 = dataOption13;
            DataOption14 = dataOption14;
            DataOption15 = dataOption15;
            DataOption16 = dataOption16;
            DataOption17 = dataOption17;
            DataOption18 = dataOption18;
            DataOption19 = dataOption19;
            DataOption20 = dataOption20;
            DataOption21 = dataOption21;
            DataOption22 = dataOption22;
            DataOption23 = dataOption23;
            DataOption24 = dataOption24;
            DataOption25 = dataOption25;
            DataOption26 = dataOption26;
            DataOption27 = dataOption27;
            DataOption28 = dataOption28;
            DataOption29 = dataOption29;
            DataOption30 = dataOption30;
            DataOption31 = dataOption31;
            DataOption32 = dataOption32;
            DataOption33 = dataOption33;
            DataOption34 = dataOption34;
            DataOption35 = dataOption35;
            DataOption36 = dataOption36;
            DataOption37 = dataOption37;
            DataOption38 = dataOption38;
            DataOption39 = dataOption39;
            DataOption40 = dataOption40;
            DataOption41 = dataOption41;
            DataOption42 = dataOption42;
            DataOption43 = dataOption43;
            DataOption44 = dataOption44;
            DataOption45 = dataOption45;
            DataOption46 = dataOption46;
            DataOption47 = dataOption47;
            DataOption48 = dataOption48;
            DataOption49 = dataOption49;
            DataOption50 = dataOption50;
            DataOption51 = dataOption51;
            DataOption52 = dataOption52;
            DataOption53 = dataOption53;
            DataOption54 = dataOption54;
            DataOption55 = dataOption55;
            DataOption56 = dataOption56;
            DataOption57 = dataOption57;
            DataOption58 = dataOption58;
            DataOption59 = dataOption59;
            DataOption60 = dataOption60;
            DataOption61 = dataOption61;
            DataOption62 = dataOption62;
            DataOption63 = dataOption63;
            DataOption64 = dataOption64;
            DataOption65 = dataOption65;
            DataOption66 = dataOption66;
            DataOption67 = dataOption67;
            DataOption68 = dataOption68;
            DataOption69 = dataOption69;
            DataOption70 = dataOption70;
            DataOption71 = dataOption71;
            DataOption72 = dataOption72;
            DataOption73 = dataOption73;
            DataOption74 = dataOption74;
            DataOption75 = dataOption75;
            DataOption76 = dataOption76;
            DataOption77 = dataOption77;
            DataOption78 = dataOption78;
            DataOption79 = dataOption79;
            DataOption80 = dataOption80;
            DataOption81 = dataOption81;
            DataOption82 = dataOption82;
            DataOption83 = dataOption83;
            DataOption84 = dataOption84;
            DataOption85 = dataOption85;
            DataOption86 = dataOption86;
            DataOption87 = dataOption87;
            DataOption88 = dataOption88;
            DataOption89 = dataOption89;
            DataOption90 = dataOption90;
            DataOption91 = dataOption91;
            DataOption92 = dataOption92;
            DataOption93 = dataOption93;
            DataOption94 = dataOption94;
            DataOption95 = dataOption95;
            DataOption96 = dataOption96;
            DataOption97 = dataOption97;
            DataOption98 = dataOption98;
            DataOption99 = dataOption99;
            DataOption100 = dataOption100;
            PaymentTermContent = paymentTermContent;
            TaxCategoryId = taxCategoryId;
            Tax = tax;
            TaxRate = taxRate;
        }
        public bool IsValidPurchaseOrder(IPurchaseOrderRepository _context)
        {
            ValidationResult = new PurchaseOrderAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class PurchaseOrderEditCommand : PurchaseOrderCommand
    {
        public PurchaseOrderEditCommand(
             Guid id,
            Guid organizationId,
            string code,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            string? vendorAddress,
            Guid? vendorAddressId,
            Guid? contractId,
            string? contractCode,
            DateTime? paymentDate,
            DateTime? fromContractStartDate,
            DateTime? fromContractEndDate,
            Guid? purchaseTypeId,
            string? purchaseType,
            int? discountType,
            decimal? discountPercent,
            DateTime? purchaseDate,
            int? status,
            Guid? paymentTermId,
            string? paymentTermName,
            string? paymentTermContent,
            Guid? taxCategoryId,
            string? tax,
            decimal? taxRate,
            string? currency,
            string? currencyName,
            decimal? exchangeRate,
            string? calculation,
            int? paymentStatus,
            Guid? warehouseId,
            string? warehouseCode,
            string? warehouseName,
            DateTime? expectedDate,
            Guid? shippingMethodId,
            string? shippingMethodName,
            string? deliveryMethodName,
            Guid? deliveryMethodId,
            string? deliveryAddress,
            string? deliveryCountry,
            string? deliveryProvince,
            string? deliveryDistrict,
            string? deliveryWard,
            int? receiptStatus,
            string? note,
            Guid? paymentMethodId,
            string? paymentMethodName,
            Guid? groupEmployeeId,
            string? groupEmployeeCode,
            string? groupEmployeeName,
            Guid? purchaseEmployeeId,
            string? purchaseEmployeeCode,
            string? purchaseEmployeeName,
            Guid? priceListId,
            string? priceListName,
            DateTime? approveDate,
            Guid? approveBy,
            string? approveByName,
            string? approveComment,
            decimal? totalAmount,
            string? file,
            Guid? purchaseTermsId,
            string? purchaseTermsName,
            string? purchaseTermsContent,
            string? cMODetail,
            Guid? purchaseContent,
            string? watcherId,
            string? deliveryCondition,
            string? objectDeclareTaxName,
            string? objectDeclareTax,
            string? addressShipping,
            Guid? employeeContactId,
            string? employeeContactCode,
            string? employeeContactName,
            string? invoiceNumber,
            bool? hasInvoice,
            int? importWarehouseForm,
            int? debtDay,
            int? purchaseForm,
            int? typeWorkflow,
            DateTime? invoiceDate,
            DateTime? deliveryDate,
            Boolean? isTransferProcess,
            string? textField1,
            string? textField2,
            string? textField3,
            string? textField4,
            string? textField5,
            string? textField6,
            string? textField7,
            string? textField8,
            string? textField9,
            string? textField10,
            string? textField11,
            string? textField12,
            string? textField13,
            string? textField14,
            string? textField15,
            decimal? decimalField1,
            decimal? decimalField2,
            decimal? decimalField3,
            decimal? decimalField4,
            decimal? decimalField5,
            decimal? decimalField6,
            decimal? decimalField7,
            decimal? decimalField8,
            decimal? decimalField9,
            decimal? decimalField10,
            int? intField1,
            int? intField2,
            int? intField3,
            int? intField4,
            int? intField5,
            bool? boolField1,
            bool? boolField2,
            bool? boolField3,
            bool? boolField4,
            bool? boolField5,
            DateTime? dateField1,
            DateTime? dateField2,
            DateTime? dateField3,
            DateTime? dateField4,
            DateTime? dateField5,
            DateTime? updatedDate,
            List<OrderInvoiceDto>? listInvoice,
            List<OrderPaidDto>? listPaid,
            List<PurchaseProductDto>? listDetail,
            List<PurchaseOrderServiceAddDto>? listServiceAdd,
            List<ExpectedDeliveryDto>? listExpectedDelivery,
            List<PaymentPlanDto>? listPaymentPlan,
            List<PurchaseCostDto>? listPurchaseCost,
            List<ReceiptGoodDto>? listReceiptGood,
            string? dataOption1,
string? dataOption2,
string? dataOption3,
string? dataOption4,
string? dataOption5,
string? dataOption6,
string? dataOption7,
string? dataOption8,
string? dataOption9,
string? dataOption10,
string? dataOption11,
string? dataOption12,
string? dataOption13,
string? dataOption14,
string? dataOption15,
string? dataOption16,
string? dataOption17,
string? dataOption18,
string? dataOption19,
string? dataOption20,
string? dataOption21,
string? dataOption22,
string? dataOption23,
string? dataOption24,
string? dataOption25,
string? dataOption26,
string? dataOption27,
string? dataOption28,
string? dataOption29,
string? dataOption30,
string? dataOption31,
string? dataOption32,
string? dataOption33,
string? dataOption34,
string? dataOption35,
string? dataOption36,
string? dataOption37,
string? dataOption38,
string? dataOption39,
string? dataOption40,
string? dataOption41,
string? dataOption42,
string? dataOption43,
string? dataOption44,
string? dataOption45,
string? dataOption46,
string? dataOption47,
string? dataOption48,
string? dataOption49,
string? dataOption50,
string? dataOption51,
string? dataOption52,
string? dataOption53,
string? dataOption54,
string? dataOption55,
string? dataOption56,
string? dataOption57,
string? dataOption58,
string? dataOption59,
string? dataOption60,
string? dataOption61,
string? dataOption62,
string? dataOption63,
string? dataOption64,
string? dataOption65,
string? dataOption66,
string? dataOption67,
string? dataOption68,
string? dataOption69,
string? dataOption70,
string? dataOption71,
string? dataOption72,
string? dataOption73,
string? dataOption74,
string? dataOption75,
string? dataOption76,
string? dataOption77,
string? dataOption78,
string? dataOption79,
string? dataOption80,
string? dataOption81,
string? dataOption82,
string? dataOption83,
string? dataOption84,
string? dataOption85,
string? dataOption86,
string? dataOption87,
string? dataOption88,
string? dataOption89,
string? dataOption90,
string? dataOption91,
string? dataOption92,
string? dataOption93,
string? dataOption94,
string? dataOption95,
string? dataOption96,
string? dataOption97,
string? dataOption98,
string? dataOption99,
string? dataOption100)
        {
            Id = id;
            OrganizationId= organizationId;
            Code = code;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorAddress= vendorAddress;
            VendorAddressId = vendorAddressId;
            ContractId = contractId;
            ContractCode = contractCode;
            PaymentDate= paymentDate;
            FromContractStartDate= fromContractStartDate;
            FromContractEndDate= fromContractEndDate;
            PurchaseTypeId = purchaseTypeId;
            PurchaseType = purchaseType;
            DiscountType= discountType;
            DiscountPercent = discountPercent;
            PurchaseDate = purchaseDate;
            Status = status;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            CurrencyCode = currency;
            CurrencyName = currencyName;
            ExchangeRate= exchangeRate;
            Calculation = calculation;
            PaymentStatus = paymentStatus;
            WarehouseId = warehouseId;
            WarehouseCode = warehouseCode;
            WarehouseName = warehouseName;
            ExpectedDate = expectedDate;
            ShippingMethodId = shippingMethodId;
            ShippingMethodName = shippingMethodName;
            DeliveryMethodName = deliveryMethodName;
            DeliveryMethodId = deliveryMethodId;
            DeliveryAddress = deliveryAddress;
            DeliveryCountry = deliveryCountry;
            DeliveryProvince = deliveryProvince;
            DeliveryDistrict = deliveryDistrict;
            DeliveryWard = deliveryWard;
            ReceiptStatus = receiptStatus;
            Note = note;
            PaymentMethodId = paymentMethodId;
            PaymentMethodName = paymentMethodName;
            GroupEmployeeId = groupEmployeeId;
            GroupEmployeeCode = groupEmployeeCode;
            GroupEmployeeName = groupEmployeeName;
            PurchaseEmployeeId = purchaseEmployeeId;
            PurchaseEmployeeCode = purchaseEmployeeCode;
            PurchaseEmployeeName = purchaseEmployeeName;
            ApproveDate = approveDate;
            ApproveBy = approveBy;
            ApproveByName = approveByName;
            ApproveComment = approveComment;
            File = file;
            Details = listDetail;
            ListServiceAdd = listServiceAdd;
            PriceListName= priceListName;
            PriceListId= priceListId;
            ListInvoice = listInvoice;
            ListPaid= listPaid;
            TotalAmount= totalAmount;
            PurchaseTermsId = purchaseTermsId;
            PurchaseTermsName = purchaseTermsName;
            PurchaseTermsContent= purchaseTermsContent;
            ListExpectedDelivery = listExpectedDelivery;
            ContractMappingOrderDetail = cMODetail;
            ListPaymentPlan = listPaymentPlan;
            ListPurchaseCost = listPurchaseCost;
            ListReceiptGood = listReceiptGood; 
            PurchaseContent = purchaseContent;
            WatcherId= watcherId;
            DeliveryCondition= deliveryCondition;
            ObjectDeclareTax = objectDeclareTax;
            ObjectDeclareTaxName = objectDeclareTaxName;
            AddressShipping = addressShipping;
            EmployeeContactId= employeeContactId;
            EmployeeContactCode= employeeContactCode;
            EmployeeContactName= employeeContactName;
            InvoiceNumber= invoiceNumber;
            HasInvoice= hasInvoice;
            ImportWarehouseForm= importWarehouseForm;
            DebtDay= debtDay;
            PurchaseForm= purchaseForm;
            TypeWorkflow= typeWorkflow;
            InvoiceDate= invoiceDate;
            DeliveryDate= deliveryDate;
            TextField1= textField1;
            TextField2= textField2;
            TextField3= textField3;
            TextField4= textField4;
            TextField5= textField5;
            TextField6= textField6;
            TextField7= textField7;
            TextField8= textField8;
            TextField9= textField9;
            TextField10= textField10;
            TextField11= textField11;
            TextField12= textField12;
            TextField13= textField13;
            TextField14= textField14;
            TextField15= textField15;
            DecimalField1= decimalField1;
            DecimalField2= decimalField2;
            DecimalField3= decimalField3;
            DecimalField4= decimalField4;
            DecimalField5= decimalField5;
            DecimalField6= decimalField6;
            DecimalField7= decimalField7;
            DecimalField8= decimalField8;
            DecimalField9= decimalField9;
            DecimalField10= decimalField10;
            IntField1= intField1;
            IntField2= intField2;
            IntField3= intField3;
            IntField4= intField4;
            IntField5= intField5;
            BoolField1= boolField1;
            BoolField2= boolField2;
            BoolField3= boolField3;
            BoolField4= boolField4;
            BoolField5= boolField5;
            DateField1= dateField1;
            DateField2= dateField2;
            DateField3= dateField3;
            DateField4= dateField4;
            DateField5= dateField5;
            IsTransferProcess= isTransferProcess;
            UpdatedDate= updatedDate;
            DataOption1 = dataOption1;
            DataOption2 = dataOption2;
            DataOption3 = dataOption3;
            DataOption4 = dataOption4;
            DataOption5 = dataOption5;
            DataOption6 = dataOption6;
            DataOption7 = dataOption7;
            DataOption8 = dataOption8;
            DataOption9 = dataOption9;
            DataOption10 = dataOption10;
            DataOption11 = dataOption11;
            DataOption12 = dataOption12;
            DataOption13 = dataOption13;
            DataOption14 = dataOption14;
            DataOption15 = dataOption15;
            DataOption16 = dataOption16;
            DataOption17 = dataOption17;
            DataOption18 = dataOption18;
            DataOption19 = dataOption19;
            DataOption20 = dataOption20;
            DataOption21 = dataOption21;
            DataOption22 = dataOption22;
            DataOption23 = dataOption23;
            DataOption24 = dataOption24;
            DataOption25 = dataOption25;
            DataOption26 = dataOption26;
            DataOption27 = dataOption27;
            DataOption28 = dataOption28;
            DataOption29 = dataOption29;
            DataOption30 = dataOption30;
            DataOption31 = dataOption31;
            DataOption32 = dataOption32;
            DataOption33 = dataOption33;
            DataOption34 = dataOption34;
            DataOption35 = dataOption35;
            DataOption36 = dataOption36;
            DataOption37 = dataOption37;
            DataOption38 = dataOption38;
            DataOption39 = dataOption39;
            DataOption40 = dataOption40;
            DataOption41 = dataOption41;
            DataOption42 = dataOption42;
            DataOption43 = dataOption43;
            DataOption44 = dataOption44;
            DataOption45 = dataOption45;
            DataOption46 = dataOption46;
            DataOption47 = dataOption47;
            DataOption48 = dataOption48;
            DataOption49 = dataOption49;
            DataOption50 = dataOption50;
            DataOption51 = dataOption51;
            DataOption52 = dataOption52;
            DataOption53 = dataOption53;
            DataOption54 = dataOption54;
            DataOption55 = dataOption55;
            DataOption56 = dataOption56;
            DataOption57 = dataOption57;
            DataOption58 = dataOption58;
            DataOption59 = dataOption59;
            DataOption60 = dataOption60;
            DataOption61 = dataOption61;
            DataOption62 = dataOption62;
            DataOption63 = dataOption63;
            DataOption64 = dataOption64;
            DataOption65 = dataOption65;
            DataOption66 = dataOption66;
            DataOption67 = dataOption67;
            DataOption68 = dataOption68;
            DataOption69 = dataOption69;
            DataOption70 = dataOption70;
            DataOption71 = dataOption71;
            DataOption72 = dataOption72;
            DataOption73 = dataOption73;
            DataOption74 = dataOption74;
            DataOption75 = dataOption75;
            DataOption76 = dataOption76;
            DataOption77 = dataOption77;
            DataOption78 = dataOption78;
            DataOption79 = dataOption79;
            DataOption80 = dataOption80;
            DataOption81 = dataOption81;
            DataOption82 = dataOption82;
            DataOption83 = dataOption83;
            DataOption84 = dataOption84;
            DataOption85 = dataOption85;
            DataOption86 = dataOption86;
            DataOption87 = dataOption87;
            DataOption88 = dataOption88;
            DataOption89 = dataOption89;
            DataOption90 = dataOption90;
            DataOption91 = dataOption91;
            DataOption92 = dataOption92;
            DataOption93 = dataOption93;
            DataOption94 = dataOption94;
            DataOption95 = dataOption95;
            DataOption96 = dataOption96;
            DataOption97 = dataOption97;
            DataOption98 = dataOption98;
            DataOption99 = dataOption99;
            DataOption100 = dataOption100;
            PaymentTermContent = paymentTermContent;
            TaxCategoryId = taxCategoryId;
            Tax = tax;
            TaxRate = taxRate;
        }
        public bool IsValidPurchaseOrder(IPurchaseOrderRepository _context, Guid id)
        {
            ValidationResult = new PurchaseOrderEditCommandValidation(_context, id).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseOrderEditRangeInvoiceCommand : PurchaseOrderCommand
    {
        public PurchaseOrderEditRangeInvoiceCommand(
             Guid id,
            List<OrderInvoiceDto>? listInvoice)
        {
            Id = id;
            ListInvoice = listInvoice;
        }
    }

    public class PurchaseOrderDeleteCommand : PurchaseOrderCommand
    {
        public PurchaseOrderDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPurchaseOrder(IPurchaseOrderRepository _context)
        {
            ValidationResult = new PurchaseOrderDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class POCancelCommand : PurchaseOrderCommand
    {
        public POCancelCommand(Guid id, int? statusCancel, int? isStatusCancel, string? reason, string? contentCancel, string? commentCancel, Guid? userIdCancel, string? userNameCancel, Guid? departmentIdCancel, string? departmentNameCancel)
        {
            Id = id;
            StatusCancel = statusCancel;
            IsStatusCancel = isStatusCancel;
            Reason = reason;
            ContentCancel = contentCancel;
            CommentCancel = commentCancel;
            UserIdCancel = userIdCancel;
            UserNameCancel = userNameCancel;
            DepartmentIdCancel = departmentIdCancel;
            DepartmentNameCancel = departmentNameCancel;
        }
    }
}
