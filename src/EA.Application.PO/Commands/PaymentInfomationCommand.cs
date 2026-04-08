using Consul;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Commands
{
    public class PaymentInfomationCommand : Command
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? RecordId { get; set; }
        public string? RecordCode { get; set; }
        public string? TypeRecord { get; set; }
        public int? Type { get; set; }
        public DateTime? Date { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodCode { get; set; }
        public string? PaymentMethodName { get; set; }
        public Guid? AccBankReceiveId { get; set; }
        public string? AccBankReceiveName { get; set; }
        public string? AccBankReceiveNumber { get; set; }
        public Guid? BankId { get; set; }
        public string? BankCode { get; set; }
        public string? BankName { get; set; }
        public string? BankBranch { get; set; }
        public string? BankShortName { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        
        public string? CurrencyCode { get; set; }
        public string? Calculation { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Reason { get; set; }
        public decimal? Amount { get; set; }
        public int? Status { get; set; }
        public Guid? PaymentInfomationId { get; set; }
        public string? File { get; set; }
        public List<PaymentInfomationDto>? Child { get; set; }
    }

    public class PaymentInfomationAddCommand : PaymentInfomationCommand
    {
        public PaymentInfomationAddCommand(
            Guid id,
            string? code,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            Guid? recordId,
            string? recordCode,
            string? typeRecord,
            int? type,
            DateTime? date,
            Guid? paymentMethodId,
            string? paymentMethodCode,
            string? paymentMethodName,
            Guid? accBankReceiveId,
            string? accBankReceiveName,
            string? accBankReceiveNumber,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? bankBranch,
            string? bankShortName,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            string? currencyCode,
            string? calculation,
            decimal? exchangeRate,
            string? reason,
            decimal? amount,
            int? status,
            string? files,
            List<PaymentInfomationDto>? child
        )
        {
            Id= id;
            Code= code;
            VendorId= vendorId;
            VendorCode= vendorCode;
            VendorName= vendorName;
            RecordId= recordId;
            RecordCode= recordCode;
            TypeRecord= typeRecord;
            Type= type; 
            Date= date;
            PaymentMethodId= paymentMethodId;
            PaymentMethodCode= paymentMethodCode;
            PaymentMethodName= paymentMethodName;
            AccBankReceiveId= accBankReceiveId;
            AccBankReceiveName= accBankReceiveName;
            AccBankReceiveNumber= accBankReceiveNumber;
            BankId= bankId;
            BankCode= bankCode;
            BankName= bankName;
            BankBranch= bankBranch;
            BankShortName= bankShortName;
            EmployeeId= employeeId;
            EmployeeCode= employeeCode;
            EmployeeName= employeeName; 
            CurrencyCode= currencyCode;
            Calculation= calculation;
            ExchangeRate= exchangeRate;
            Reason= reason;
            Amount= amount;
            Status= status;
            File = files;
            Child= child;
        }
    }

    public class PaymentInfomationUploadFileCommand : PaymentInfomationCommand
    {
        public PaymentInfomationUploadFileCommand(
         Guid id,
         string? file
        )
        {
            Id = id;
            File = file;
        }
    }
    public class PaymentInfomationEditCommand : PaymentInfomationCommand
    {
        public PaymentInfomationEditCommand(
            Guid id,
            string? code,
            Guid? vendorId,
            string? vendorCode,
            string? vendorName,
            Guid? recordId,
            string? recordCode,
            string? typeRecord,
            int? type,
            DateTime? date,
            Guid? paymentMethodId,
            string? paymentMethodCode,
            string? paymentMethodName,
            Guid? accBankReceiveId,
            string? accBankReceiveName,
            string? accBankReceiveNumber,
            Guid? bankId,
            string? bankCode,
            string? bankName,
            string? bankBranch,
            string? bankShortName,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            string? currencyCode,
            string? calculation,
            decimal? exchangeRate,
            string? reason,
            decimal? amount,
            int? status,
            string? files,
            List<PaymentInfomationDto>? child
        )
        {
            Id= id;
            Code= code;
            VendorId= vendorId;
            VendorCode= vendorCode;
            VendorName= vendorName;
            RecordId= recordId;
            RecordCode= recordCode;
            TypeRecord= typeRecord;
            Type= type; 
            Date= date;
            PaymentMethodId= paymentMethodId;
            PaymentMethodCode= paymentMethodCode;
            PaymentMethodName= paymentMethodName;
            AccBankReceiveId= accBankReceiveId;
            AccBankReceiveName= accBankReceiveName;
            AccBankReceiveNumber= accBankReceiveNumber;
            BankId= bankId;
            BankCode= bankCode;
            BankName= bankName;
            BankBranch= bankBranch;
            BankShortName= bankShortName;
            EmployeeId= employeeId;
            EmployeeCode= employeeCode;
            EmployeeName= employeeName; 
            CurrencyCode= currencyCode;
            Calculation= calculation;
            ExchangeRate= exchangeRate;
            Reason= reason;
            Amount= amount;
            Status= status;
            File = files;
            Child= child;
        }
    }
    public class PaymentInfomationAddRangeCommand : Command
    {
        public PaymentInfomationAddRangeCommand(List<PaymentInfomationDto> list)
        {
            List= list;
        }
        public List<PaymentInfomationDto> List { get; set; }
    }
    public class PaymentInfomationEditRangeCommand : Command
    {
        public PaymentInfomationEditRangeCommand(
            Guid id,
            List<PaymentInfomationDto> list
            )
        {
            Id= id;
            List= list;
        }
        public List<PaymentInfomationDto> List { get; set; }
        public Guid Id { get; set; }
    }

    public class PaymentInfomationDeleteCommand : PaymentInfomationCommand
    {
        public PaymentInfomationDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValid(IPaymentInfomationRepository _context)
        {
            ValidationResult = new PaymentInfomationDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
