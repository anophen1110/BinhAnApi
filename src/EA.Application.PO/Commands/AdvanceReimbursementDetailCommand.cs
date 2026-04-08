using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Consul;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.PO.Commands.Validations;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class AdvanceReimbursementDetailCommand : Command
    {
        public Guid Id { get; set; }
        public Guid? AdvanceRequestId { get; set; }

        public string? AdvanceRequestCode { get; set; }

        public Guid? VendorId { get; set; }

        public string? VendorCode { get; set; }

        public string? VendorName { get; set; }

        public Guid? BankId { get; set; }

        public string? BankCode { get; set; }

        public string? BankName { get; set; }

        public string? AccountNumber { get; set; }

        public string? AccountName { get; set; }

        public Guid? PaymentMethodId { get; set; }

        public string? PurchaseOrderCode { get; set; }

        public string? InvoiceNumber { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string? Description { get; set; }

        public decimal? AmountAdvance { get; set; }

        public decimal? Amount { get; set; }

        public decimal? AmountVariance { get; set; }

        public string? Note { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedByName { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedByName { get; set; }

        /// <summary>
        /// Lý do chọn NCC
        /// </summary>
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
    }
    public class AdvanceReimbursementDetailAddCommand : AdvanceReimbursementDetailCommand
    {
        public AdvanceReimbursementDetailAddCommand(
            Guid id,
            Guid? advanceRequestId,
            string? advanceRequestCode,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? accountNumber,
            string? accountName,
            Guid? paymentMethodId,
            string? purchaseOrderCode,
            string? invoiceNumber,
            DateTime? invoiceDate,
            string? description,
            decimal? amountAdvance,
            decimal? amount,
            decimal? amountVariance,
            string? note,
            Guid? createdBy,
            DateTime? createdDate,
            string? createdByName,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? updatedByName,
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
            int? intField3
          )
        {
            Id = id;
            AdvanceRequestId = advanceRequestId;
            AdvanceRequestCode = advanceRequestCode;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            BankId = bankId;
            BankCode = bankCode;
            BankName = bankName;
            AccountNumber = accountNumber;
            AccountName = accountName;
            PaymentMethodId = paymentMethodId;
            PurchaseOrderCode = purchaseOrderCode;
            InvoiceNumber = invoiceNumber;
            InvoiceDate = invoiceDate;
            Description = description;
            AmountAdvance = amountAdvance;
            Amount = amount;
            AmountVariance = amountVariance;
            Note = note;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            CreatedByName = createdByName;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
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
        }
        public bool IsValidAdvanceReimbursementDetail(IAdvanceReimbursementDetailRepository _context)
        {
            ValidationResult = new AdvanceReimbursementDetailAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class AdvanceReimbursementDetailEditCommand : AdvanceReimbursementDetailCommand
    {
        public AdvanceReimbursementDetailEditCommand(
            Guid id,
            Guid? advanceRequestId,
            string? advanceRequestCode,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? accountNumber,
            string? accountName,
            Guid? paymentMethodId,
            string? purchaseOrderCode,
            string? invoiceNumber,
            DateTime? invoiceDate,
            string? description,
            decimal? amountAdvance,
            decimal? amount,
            decimal? amountVariance,
            string? note,
            Guid? createdBy,
            DateTime? createdDate,
            string? createdByName,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? updatedByName,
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
            int? intField3
          )
        {
            Id = id;
            AdvanceRequestId = advanceRequestId;
            AdvanceRequestCode = advanceRequestCode;
            VendorId = vendorId;
            VendorCode = vendorCode;
            VendorName = vendorName;
            BankId = bankId;
            BankCode = bankCode;
            BankName = bankName;
            AccountNumber = accountNumber;
            AccountName = accountName;
            PaymentMethodId = paymentMethodId;
            PurchaseOrderCode = purchaseOrderCode;
            InvoiceNumber = invoiceNumber;
            InvoiceDate = invoiceDate;
            Description = description;
            AmountAdvance = amountAdvance;
            Amount = amount;
            AmountVariance = amountVariance;
            Note = note;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            CreatedByName = createdByName;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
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
        }
        public bool IsValidAdvanceReimbursementDetail(IAdvanceReimbursementDetailRepository _context)
        {
            ValidationResult = new AdvanceReimbursementDetailEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class AdvanceReimbursementDetailDeleteCommand : AdvanceReimbursementDetailCommand
    {
        public AdvanceReimbursementDetailDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidAdvanceReimbursementDetail(IAdvanceReimbursementDetailRepository _context)
        {
            ValidationResult = new AdvanceReimbursementDetailDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
