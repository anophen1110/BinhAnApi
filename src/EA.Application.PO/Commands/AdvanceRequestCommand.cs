using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Application.PO.DTOs;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace EA.Application.PO.Commands
{
    public class AdvanceRequestCommand : DynamicObjectCommand
    {
        public Guid Id { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Code { get; set; } = null!;
        /// <summary>
        /// 0: tạm ứng, 1: thanh toán
        /// </summary>
        public int? Type { get; set; }
        public int? TypeAdvanceRequest { get; set; }
        public int? PurchaseForm { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? AdvanceDate { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorBankId { get; set; }
        public string? VendorBankName { get; set; }
        public string? VendorBankNumber { get; set; }
        public string? VendorBankOwner { get; set; }
        public string? DeclarationNumber { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public int? Status { get; set; }
        public int? PaymentStatus { get; set; }

        public string? Reason { get; set; }
        public string? Note { get; set; }
        public Guid? ObjectDeclareTax { get; set; }
        public string? ObjectDeclareTaxName { get; set; }
        public int? IsWarehouse { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public decimal? TotalAmountRequest { get; set; }
        public decimal? TotalAmountRequestQd { get; set; }
        public decimal? TotalAmountAdvance { get; set; }
        public decimal? TotalAmountAdvanceQd { get; set; }
        public string? WatcherId { get; set; }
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
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public bool? BitField1 { get; set; }
        public bool? BitField2 { get; set; }
        public bool? BitField3 { get; set; }
        /// <summary>
        /// Chuyển xử lý quy trình
        /// </summary>
        public bool? IsTransferProcess { get; set; }
        public bool? HasWorkflow { get; set; }
        public string? File { get; set; }
        public Boolean? IsUploadFile { get; set; }
        public Guid? PositionId { get; set; }
        public string? PositionName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Voucher { get; set; }
        public int? AdvanceType { get; set; }
        public int? Form { get; set; }
        public int? TypeVoucher { get; set; }
        public int? PayStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? AmountPaid { get; set; }
 
        public decimal? AmountPaidQd { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public List<AdvanceRequestDetailDto>? ListDetailAdd { get; set; }
        public List<AdvanceRequestDetailDto>? ListDetailEdit { get; set; }
        public List<AdvanceRequestAttachDto>? ListAttach { get; set; }
        public List<AdvanceRequestDeductionDto>? ListDeduction { get; set; }
        public List<AdvanceRequestInvoiceDto>? ListInvoice { get; set; }
    }

    public class AdvanceRequestUploadFileCommand : AdvanceRequestCommand
    {
        public AdvanceRequestUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
        public bool IsValidAdvanceRequest(IAdvanceRequestRepository _context)
        {
            ValidationResult = new AdvanceRequestUploadFileCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class AdvanceRequestApproveCommand : AdvanceRequestCommand
    {
        public AdvanceRequestApproveCommand(Guid id, int status, string comment)
        {
            Id = id; 
            Status = status; 
            ApproveComment = comment;
        }
    }
    public class AdvanceRequestStatusCommand : AdvanceRequestCommand
    {
        public AdvanceRequestStatusCommand(Guid id, int status, int? paymentStatus)
        {
            Id = id; Status = status; PaymentStatus = paymentStatus;
        }
    }

    public class AdvanceRequestUpdateAmountPaymentCommand : AdvanceRequestCommand
    {
        public AdvanceRequestUpdateAmountPaymentCommand(Guid id, decimal? amountPaid, decimal? amountPaidQd, DateTime? paymentDate, int? paymentStatus)
        {
            Id = id; AmountPaid = amountPaid; AmountPaidQd = amountPaidQd; PaymentDate = paymentDate; PaymentStatus = paymentStatus;
        }
    }

    public class AdvanceRequestAddCommand : AdvanceRequestCommand
    {
        public bool IsAuto { get; set; }
        public AdvanceRequestAddCommand(
            Guid id,
            Guid? organizationId,
            string code,
            int? type,
            int? typeAdvanceRequest,
            int? purchaseForm,
            DateTime? requestDate,
            DateTime? advanceDate,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            Guid? vendorBankId,
            string? vendorBankName,
            string? vendorBankNumber,
            string? vendorBankOwner,
            string? declarationNumber,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            string? currency,
            decimal? exchangeRate,
            string? calculation,
            Guid? paymentMethodId,
            string? paymentMethodCode,
            string? paymentMethodName,
            int? status,
            string? reason,
            string? note,
            Guid? objectDeclareTax,
            string? objectDeclareTaxName,
            int? isWarehouse,
            decimal? totalAmountRequest,
            decimal? totalAmountRequestQd,
            decimal? totalAmountAdvance,
            decimal? totalAmountAdvanceQd,
            string? watcherId,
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
            decimal? decimalField1,
            decimal? decimalField2,
            decimal? decimalField3,
            decimal? decimalField4,
            decimal? decimalField5,
            int? intField1,
            int? intField2,
            int? intField3,
            bool? bitField1,
            bool? bitField2,
            bool? bitField3,
            bool? isTransferProcess,
            bool? hasWorkflow,
            string? file,
            Guid? positionId,
            string? positionName,
            Guid? departmentId,
            string? departmentName,
            string? voucher,
            int? advanceType,
            int? form,
            int? typeVoucher,
            int? payStatus,
            bool isAuto,
            DateTime? deliveryDate,
            List<AdvanceRequestDetailDto>? details,
            List<AdvanceRequestAttachDto>? listAttach,
            List<AdvanceRequestDeductionDto>? listDeduction,
            List<AdvanceRequestInvoiceDto>? listInvoice,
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
            Type = type;
            TypeAdvanceRequest = typeAdvanceRequest;
            PurchaseForm = purchaseForm;
            RequestDate = requestDate;
            AdvanceDate = advanceDate;
            VendorId = vendorId;
            VendorCode= vendorCode;
            VendorName = vendorName;
            VendorBankId = vendorBankId;
            VendorBankName = vendorBankName;
            VendorBankNumber = vendorBankNumber;
            VendorBankOwner = vendorBankOwner;
            DeclarationNumber = declarationNumber;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            CurrencyCode= currency;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            PaymentMethodId = paymentMethodId;
            PaymentMethodCode = paymentMethodCode;
            PaymentMethodName = paymentMethodName;
            Status = status;
            Reason = reason;
            Note = note;
            ObjectDeclareTax = objectDeclareTax;
            ObjectDeclareTaxName = objectDeclareTaxName;
            IsWarehouse =isWarehouse;
            TotalAmountRequest = totalAmountRequest;
            TotalAmountRequestQd = totalAmountRequestQd;
            TotalAmountAdvance = totalAmountAdvance;
            TotalAmountAdvanceQd = totalAmountAdvanceQd;
            WatcherId = watcherId;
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
            DecimalField1 = decimalField1;
            DecimalField2 = decimalField2;
            DecimalField3 = decimalField3;
            DecimalField4 = decimalField4;
            DecimalField5 = decimalField5;
            IntField1 = intField1;
            IntField2 = intField2;
            IntField3 = intField3;
            BitField1 = bitField1;
            BitField2 = bitField2;
            BitField3 = bitField3;
            IsTransferProcess = isTransferProcess;
            HasWorkflow = hasWorkflow;
            File = file;
            PositionId = positionId;
            PositionId = positionId;
            PositionName = positionName;
            DepartmentId = departmentId;
            DepartmentName = departmentName;
            Voucher = voucher;
            AdvanceType = advanceType;
            Form = form;
            TypeVoucher = typeVoucher;
            ListDetailAdd = details;
            ListAttach = listAttach;
            ListDeduction = listDeduction;
            ListInvoice = listInvoice;
            PayStatus = payStatus;
            IsAuto = isAuto;
            DeliveryDate = deliveryDate;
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
        public bool IsValidAdvanceRequest(IAdvanceRequestRepository _context)
        {
            ValidationResult = new AdvanceRequestAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class AdvanceRequestEditCommand : AdvanceRequestCommand
    {
        public AdvanceRequestEditCommand(
            Guid id,
            Guid? organizationId,
            string code,
            int? type,
            int? typeAdvanceRequest,
            int? purchaseForm,
            DateTime? requestDate,
            DateTime? advanceDate,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            Guid? vendorBankId,
            string? vendorBankName,
            string? vendorBankNumber,
            string? vendorBankOwner,
            string? declarationNumber,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            string? currency,
            decimal? exchangeRate,
            string? calculation,
            Guid? paymentMethodId,
            string? paymentMethodCode,
            string? paymentMethodName,
            int? status,
            string? reason,
            string? note,
            Guid? objectDeclareTax,
            string? objectDeclareTaxName,
            int? isWarehouse,
            decimal? totalAmountRequest,
            decimal? totalAmountRequestQd,
            decimal? totalAmountAdvance,
            decimal? totalAmountAdvanceQd,
            string? watcherId,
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
            decimal? decimalField1,
            decimal? decimalField2,
            decimal? decimalField3,
            decimal? decimalField4,
            decimal? decimalField5,
            int? intField1,
            int? intField2,
            int? intField3,
            bool? bitField1,
            bool? bitField2,
            bool? bitField3,
            bool? isTransferProcess,
            bool? hasWorkflow,
            string? file,
            Guid? positionId,
            string? positionName,
            Guid? departmentId,
            string? departmentName,
            string? voucher,
            int? advanceType,
            int? form,
            int? typeVoucher,
            int? payStatus,
            DateTime? deliveryDate,
            List<AdvanceRequestDetailDto>? listAdd,
            List<AdvanceRequestDetailDto>? listEdit,
            List<AdvanceRequestAttachDto>? listAttach,
            List<AdvanceRequestDeductionDto>? listDeduction,
            List<AdvanceRequestInvoiceDto>? listInvoice,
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
            Type = type;
            TypeAdvanceRequest = typeAdvanceRequest;
            PurchaseForm = purchaseForm;
            RequestDate = requestDate;
            AdvanceDate = advanceDate;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            VendorBankId = vendorBankId;
            VendorBankName = vendorBankName;
            VendorBankNumber = vendorBankNumber;
            VendorBankOwner = vendorBankOwner;
            DeclarationNumber = declarationNumber;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            CurrencyCode = currency;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            PaymentMethodId = paymentMethodId;
            PaymentMethodCode = paymentMethodCode;
            PaymentMethodName = paymentMethodName;  
            Status = status;
            Reason = reason;
            Note = note;
            ObjectDeclareTax = objectDeclareTax;
            ObjectDeclareTaxName = objectDeclareTaxName;
            IsWarehouse = isWarehouse;
            TotalAmountRequest = totalAmountRequest;
            TotalAmountRequestQd = totalAmountRequestQd;
            TotalAmountAdvance = totalAmountAdvance;
            TotalAmountAdvanceQd = totalAmountAdvanceQd;
            WatcherId = watcherId;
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
            DecimalField1 = decimalField1;
            DecimalField2 = decimalField2;
            DecimalField3 = decimalField3;
            DecimalField4 = decimalField4;
            DecimalField5 = decimalField5;
            IntField1 = intField1;
            IntField2 = intField2;
            IntField3 = intField3;
            BitField1 = bitField1;
            BitField2 = bitField2;
            BitField3 = bitField3;
            IsTransferProcess = isTransferProcess;
            HasWorkflow = hasWorkflow;
            File = file;
            PositionId = positionId;
            PositionName = positionName;
            DepartmentId = departmentId;
            DepartmentName = departmentName;
            Voucher = voucher;
            AdvanceType = advanceType;
            Form = form;
            TypeVoucher = typeVoucher;
            ListDetailAdd = listAdd;
            ListDetailEdit = listEdit;
            ListAttach = listAttach;
            ListDeduction = listDeduction;
            ListInvoice = listInvoice;
            PayStatus = payStatus;
            DeliveryDate = deliveryDate;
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
        public bool IsValidAdvanceRequest(IAdvanceRequestRepository _context)
        {
            ValidationResult = new AdvanceRequestEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class AdvanceRequestDeleteCommand : AdvanceRequestCommand
    {
        public AdvanceRequestDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidAdvanceRequest(IAdvanceRequestRepository _context)
        {
            ValidationResult = new AdvanceRequestDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class UpdateAdvancePayCommand : AdvanceRequestCommand
    {
        public List<Guid> ListId { get; set; }

        public UpdateAdvancePayCommand(List<Guid> listId, int status)
        {
            ListId = listId;
            Status = status;
        }
    }

    public class UpdateAdvancePayStatusCommand : AdvanceRequestCommand
    {
        public UpdateAdvancePayStatusCommand(List<Guid> listId)
        {
            ListId = listId;
        }
        public List<Guid> ListId { get; set; }
    }
}
