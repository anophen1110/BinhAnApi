using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class PurchaseContractCommand : DynamicObjectCommand
    {

        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public string Code { get; set; } = null!;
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
        public List<PurchaseProductDto>? ListPurchaseContractDetail { get; set; }
        public TermsDto? ContractTerm { get; set; }

    }

    public class PurchaseContractUploadFileCommand : PurchaseContractCommand
    {
        public PurchaseContractUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidPurchaseContract(IPurchaseContractRepository _context)
        {
            ValidationResult = new PurchaseContractUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseContractEditAPartCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? ContractTermId { get; set; }
        public string? ContractTermName { get; set; }
        public string? ContractTermContent { get; set; }
        public PurchaseContractEditAPartCommand(Guid id, Guid? contractTermId, string? contractTermName, string? contractTermContent)
        {
            Id = id;
            ContractTermId = contractTermId;
            ContractTermName = contractTermName;
            ContractTermContent = contractTermContent;
        }
    }

    public class PurchaseContractAddCommand : PurchaseContractCommand
    {
        public PurchaseContractAddCommand(
            Guid id,
            Guid organizationId,
            string code,
            string? name,
            int? type,
            Guid? parentId,
            string? parentCode,
            string? abstractText,
            Guid? contractTypeId,
            string? contractTypeCode,
            string? contractTypeName,
            DateTime? signDate,
            DateTime? startDate,
            DateTime? endDate,
            string? taxCode,
            DateTime? deliveryDate,
            DateTime? paymentDate,
            Guid? vendorId,
            string? vendorName,
            string? vendorCode,
            Guid? vendorContactId,
            string? vendorContactName,
            Guid? vendorAddressId,
            string? vendorAddress,
            int? discountType,
            decimal? discountPercent,
            string? currencyName,
            string? currency,
            Guid? groupEmployeeId,
            string? groupEmployeeCode,
            string? groupEmployeeName,
            Guid? purchaseEmployeeId,
            string? purchaseEmployeeCode,
            string? purchaseEmployeeName,
            string? deliveryAddress,
            string? note,
            int? status,
            Guid? contractTermId,
            string? contractTermName,
            string? contractTermContent,
            Guid? paymentTermId,
            string? paymentTermName,
            Guid? paymentMethodId,
            string? paymentMethodName,
            string? fromOrder,
            DateTime? fromOrderStartDate,
            DateTime? fromOrderEndDate,
            bool? isBeforeUsingSoftware,
            decimal? valueImplemented,
            decimal? valuePaid,
            decimal? exchangeRate,
            string? calculation,
            decimal? totalAmount,
            string? file,
            string? representedSale,
            Guid? representedSaleId,
            string? representedPurchase,
            Guid? representedPurchaseId,
            int? purchaseForm,
            Guid? objectDeclareTax,
            string? objectDeclareTaxName,
            Guid? paymentUnitId,
            string? paymentUnitName,
            string? accountNumber,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? bankBranch,
            string? module,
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
            List<PurchaseProductDto>? listPurchaseContractDetail,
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
            OrganizationId = organizationId;
            Code = code;
            Name = name;
            Type = type;
            ParentId = parentId;
            ParentCode = parentCode;
            AbstractText = abstractText;
            ContractTypeId = contractTypeId;
            ContractTypeCode = contractTypeCode;
            ContractTypeName = contractTypeName;
            SignDate = signDate;
            StartDate = startDate;
            EndDate = endDate;
            TaxCode = taxCode;
            DeliveryDate = deliveryDate;
            PaymentDate = paymentDate;
            VendorId = vendorId;
            VendorName = vendorName;
            VendorCode = vendorCode;
            VendorContactId = vendorContactId;
            VendorContactName = vendorContactName;
            VendorAddressId = vendorAddressId;
            VendorAddress = vendorAddress;
            DiscountType = discountType;
            DiscountPercent = discountPercent;
            CurrencyName = currencyName;
            CurrencyCode = currency;
            GroupEmployeeId = groupEmployeeId;
            GroupEmployeeCode = groupEmployeeCode;
            GroupEmployeeName = groupEmployeeName;
            PurchaseEmployeeId = purchaseEmployeeId;
            PurchaseEmployeeCode = purchaseEmployeeCode;
            PurchaseEmployeeName = purchaseEmployeeName;
            DeliveryAddress = deliveryAddress;
            Note = note;
            Status = status;
            ContractTermId = contractTermId;
            ContractTermName = contractTermName;
            ContractTermContent = contractTermContent;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            PaymentMethodId = paymentMethodId;
            PaymentMethodName = paymentMethodName;
            FromOrder = fromOrder;
            FromOrderStartDate = fromOrderStartDate;
            FromOrderEndDate = fromOrderEndDate;
            IsBeforeUsingSoftware = isBeforeUsingSoftware;
            ValueImplemented = valueImplemented;
            ValuePaid = valuePaid;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            TotalAmount = totalAmount;
            File = file;
            RepresentedSale = representedSale;
            RepresentedSaleId = representedSaleId;
            RepresentedPurchase = representedPurchase;
            RepresentedPurchaseId = representedPurchaseId;
            PurchaseForm = purchaseForm;
            ObjectDeclareTax = objectDeclareTax;
            ObjectDeclareTaxName = objectDeclareTaxName;
            PaymentUnitId = paymentUnitId;
            PaymentUnitName = paymentUnitName;
            AccountNumber = accountNumber;
            BankId = bankId;
            BankCode = bankCode;
            BankName = bankName;
            BankBranch = bankBranch;
            Module = module;
            TextField1 = textField1;
            TextField2 = textField2;
            TextField3 = textField3;
            TextField4 = textField4;
            TextField5 = textField5;
            TextField6 = textField6;
            TextField7 = textField7;
            TextField8 = textField8;
            TextField9 = textField9;
            TextField10 = textField10;
            TextField11 = textField11;
            TextField12 = textField12;
            TextField13 = textField13;
            TextField14 = textField14;
            TextField15 = textField15;
            DecimalField1 = decimalField1;
            DecimalField2 = decimalField2;
            DecimalField3 = decimalField3;
            DecimalField4 = decimalField4;
            DecimalField5 = decimalField5;
            DecimalField6 = decimalField6;
            DecimalField7 = decimalField7;
            DecimalField8 = decimalField8;
            DecimalField9 = decimalField9;
            DecimalField10 = decimalField10;
            IntField1 = intField1;
            IntField2 = intField2;
            IntField3 = intField3;
            IntField4 = intField4;
            IntField5 = intField5;
            BoolField1 = boolField1;
            BoolField2 = boolField2;
            BoolField3 = boolField3;
            BoolField4 = boolField4;
            BoolField5 = boolField5;
            DateField1 = dateField1;
            DateField2 = dateField2;
            DateField3 = dateField3;
            DateField4 = dateField4;
            DateField5 = dateField5;
            ListPurchaseContractDetail = listPurchaseContractDetail;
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
        }
        public bool IsValidPurchaseContract(IPurchaseContractRepository _context)
        {
            ValidationResult = new PurchaseContractAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class LiquidationContractCommand : PurchaseContractCommand
    {
        public LiquidationContractCommand(Guid id, string? reason, DateTime? date, decimal? value)
        {
            Id = id;
            LiquidationReason = reason;
            LiquidationDate = date;
            ValueLiquidation = value;
        }
    }

    public class PurchaseContractEditCommand : PurchaseContractCommand
    {
        public PurchaseContractEditCommand(
            Guid id,
            string code,
            string? name,
            int? type,
            Guid? parentId,
            string? parentCode,
            string? abstractText,
            Guid? contractTypeId,
            string? contractTypeCode,
            string? contractTypeName,
            DateTime? signDate,
            DateTime? startDate,
            DateTime? endDate,
            string? taxCode,
            DateTime? deliveryDate,
            DateTime? paymentDate,
            Guid? vendorId,
            string? vendorName,
            string? vendorCode,
            Guid? vendorContactId,
            string? vendorContactName,
            Guid? vendorAddressId,
            string? vendorAddress,
            int? discountType,
            decimal? discountPercent,
            string? currencyName,
            string? currency,
            Guid? groupEmployeeId,
            string? groupEmployeeCode,
            string? groupEmployeeName,
            Guid? purchaseEmployeeId,
            string? purchaseEmployeeCode,
            string? purchaseEmployeeName,
            string? deliveryAddress,
            string? note,
            int? status,
            Guid? contractTermId,
            string? contractTermName,
            string? contractTermContent,
            Guid? paymentTermId,
            string? paymentTermName,
            Guid? paymentMethodId,
            string? paymentMethodName,
            string? fromOrder,
            DateTime? fromOrderStartDate,
            DateTime? fromOrderEndDate,
            bool? isBeforeUsingSoftware,
            decimal? valueImplemented,
            decimal? valuePaid,
            decimal? exchangeRate,
            string? calculation,
            decimal? totalAmount,
            string? file,
            string? representedSale,
            Guid? representedSaleId,
            string? representedPurchase,
            Guid? representedPurchaseId,
            int? purchaseForm,
            Guid? objectDeclareTax,
            string? objectDeclareTaxName,
            Guid? paymentUnitId,
            string? paymentUnitName,
            string? accountNumber,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? bankBranch,
            string? module,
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
            List<PurchaseProductDto>? listDetail,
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
            Code = code;
            Name = name;
            Type = type;
            ParentId = parentId;
            ParentCode = parentCode;
            AbstractText = abstractText;
            ContractTypeId = contractTypeId;
            ContractTypeCode = contractTypeCode;
            ContractTypeName = contractTypeName;
            SignDate = signDate;
            StartDate = startDate;
            EndDate = endDate;
            TaxCode = taxCode;
            DeliveryDate = deliveryDate;
            PaymentDate = paymentDate;
            VendorId = vendorId;
            VendorName = vendorName;
            VendorCode = vendorCode;
            VendorContactId = vendorContactId;
            VendorContactName = vendorContactName;
            VendorAddressId = vendorAddressId;
            VendorAddress = vendorAddress;
            DiscountType = discountType;
            DiscountPercent = discountPercent;
            CurrencyName = currencyName;
            CurrencyCode = currency;
            GroupEmployeeId = groupEmployeeId;
            GroupEmployeeCode = groupEmployeeCode;
            GroupEmployeeName = groupEmployeeName;
            PurchaseEmployeeId = purchaseEmployeeId;
            PurchaseEmployeeCode = purchaseEmployeeCode;
            PurchaseEmployeeName = purchaseEmployeeName;
            DeliveryAddress = deliveryAddress;
            Note = note;
            Status = status;
            ContractTermId = contractTermId;
            ContractTermName = contractTermName;
            ContractTermContent = contractTermContent;
            PaymentTermId = paymentTermId;
            PaymentTermName = paymentTermName;
            PaymentMethodId = paymentMethodId;
            PaymentMethodName = paymentMethodName;
            FromOrder = fromOrder;
            FromOrderStartDate = fromOrderStartDate;
            FromOrderEndDate = fromOrderEndDate;
            IsBeforeUsingSoftware = isBeforeUsingSoftware;
            ValueImplemented = valueImplemented;
            ValuePaid = valuePaid;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            TotalAmount = totalAmount;
            File = file;
            RepresentedSale = representedSale;
            RepresentedSaleId = representedSaleId;
            RepresentedPurchase = representedPurchase;
            RepresentedPurchaseId = representedPurchaseId;
            PurchaseForm = purchaseForm;
            ObjectDeclareTax = objectDeclareTax;
            ObjectDeclareTaxName = objectDeclareTaxName;
            PaymentUnitId = paymentUnitId;
            PaymentUnitName = paymentUnitName;
            AccountNumber = accountNumber;
            BankId = bankId;
            BankCode = bankCode;
            BankName = bankName;
            BankBranch = bankBranch;
            Module = module;
            TextField1 = textField1;
            TextField2 = textField2;
            TextField3 = textField3;
            TextField4 = textField4;
            TextField5 = textField5;
            TextField6 = textField6;
            TextField7 = textField7;
            TextField8 = textField8;
            TextField9 = textField9;
            TextField10 = textField10;
            TextField11 = textField11;
            TextField12 = textField12;
            TextField13 = textField13;
            TextField14 = textField14;
            TextField15 = textField15;
            DecimalField1 = decimalField1;
            DecimalField2 = decimalField2;
            DecimalField3 = decimalField3;
            DecimalField4 = decimalField4;
            DecimalField5 = decimalField5;
            DecimalField6 = decimalField6;
            DecimalField7 = decimalField7;
            DecimalField8 = decimalField8;
            DecimalField9 = decimalField9;
            DecimalField10 = decimalField10;
            IntField1 = intField1;
            IntField2 = intField2;
            IntField3 = intField3;
            IntField4 = intField4;
            IntField5 = intField5;
            BoolField1 = boolField1;
            BoolField2 = boolField2;
            BoolField3 = boolField3;
            BoolField4 = boolField4;
            BoolField5 = boolField5;
            DateField1 = dateField1;
            DateField2 = dateField2;
            DateField3 = dateField3;
            DateField4 = dateField4;
            DateField5 = dateField5;
            ListPurchaseContractDetail = listDetail;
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
        }
        public bool IsValidPurchaseContract(IPurchaseContractRepository _context)
        {
            ValidationResult = new PurchaseContractEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseContractProcessCommand : PurchaseContractCommand
    {
        public PurchaseContractProcessCommand(
             Guid id,
             int? status,
             string approveComment
          )
        {
            Id = id;
            Status = status;
            ApproveComment = approveComment;
        }
    }
    public class PurchaseContractDeleteCommand : PurchaseContractCommand
    {
        public PurchaseContractDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPurchaseContract(IPurchaseContractRepository _context, IPurchaseOrderRepository purchaseOrderRepository)
        {
            ValidationResult = new PurchaseContractDeleteCommandValidation(_context, purchaseOrderRepository).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
