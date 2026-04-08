using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Consul;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.PO.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Commands
{
    public class AdvanceReimbursementCommand : Command
    {
        public Guid Id { get; set; }

        /// <summary>
        /// Số đề nghị
        /// </summary>
        public string Code { get; set; } = null!;

        public Guid? EmployeeId { get; set; }

        public string? EmployeeCode { get; set; }

        public string? EmployeeName { get; set; }

        public string? CurrencyCode { get; set; }

        public decimal? ExchangeRate { get; set; }

        public string? Calculation { get; set; }

        /// <summary>
        /// Tiền tạm ứng
        /// </summary>
        public decimal? AmountAdvance { get; set; }

        /// <summary>
        /// Ngày hoàn ứng
        /// </summary>
        public DateTime? Date { get; set; }

        /// <summary>
        /// Tiền hoàn ứng
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Lý do
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedByName { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedByName { get; set; }

        public string? File { get; set; }

        /// <summary>
        /// Mã trạng thái
        /// </summary>
        public string? CurrentProcessCode { get; set; }

        /// <summary>
        /// Tên trạng thái
        /// </summary>
        public string? CurrentProcessName { get; set; }

        /// <summary>
        /// Tên người xử lý
        /// </summary>
        public string? Approver { get; set; }

        /// <summary>
        /// LoginId của người xử lý
        /// </summary>
        public string? ApproverId { get; set; }

        /// <summary>
        /// LoginId ucra người có quyền nhìn thấy phiếu
        /// </summary>
        public string? WatcherId { get; set; }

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

        public bool? BitField1 { get; set; }

        public bool? BitField2 { get; set; }

        public bool? BitField3 { get; set; }
        /// <summary>
        /// Chuyển xử lý quy trình
        /// </summary>
        public bool? IsTransferProcess { get; set; }
        public bool? HasWorkflow { get; set; }
        public List<AdvanceReimbursementDetailDto>? Detail { get; set; }
    }
    public class AdvanceReimbursementAddCommand : AdvanceReimbursementCommand
    {
        public AdvanceReimbursementAddCommand(
            Guid id,
            string code,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            string? currencyCode,
            decimal? exchangeRate,
            string? calculation,
            decimal? amountAdvance,
            DateTime? date,
            decimal? amount,
            string? description,
            string? note,
            int? status,
            Guid? createdBy,
            DateTime? createdDate,
            string? createdByName,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? updatedByName,
            string? file,
            string? currentProcessCode,
            string? currentProcess,
            string? approver,
            string? approverId,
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
            List<AdvanceReimbursementDetailDto>? detail
          )
        {
            Id = id;
            Code = code;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            CurrencyCode = currencyCode;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            AmountAdvance = amountAdvance;
            Date = date;
            Amount = amount;
            Description = description;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            CreatedByName = createdByName;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
            File = file;
            CurrentProcessCode = currentProcessCode;
            CurrentProcessName = currentProcess;
            Approver = approver;
            ApproverId = approverId;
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
            Detail = detail;
        }
        public bool IsValidAdvanceReimbursement(IAdvanceReimbursementRepository _context)
        {
            ValidationResult = new AdvanceReimbursementAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class AdvanceReimbursementEditCommand : AdvanceReimbursementCommand
    {
        public AdvanceReimbursementEditCommand(
            Guid id,
            string code,
            Guid? employeeId,
            string? employeeCode,
            string? employeeName,
            string? currencyCode,
            decimal? exchangeRate,
            string? calculation,
            decimal? amountAdvance,
            DateTime? date,
            decimal? amount,
            string? description,
            string? note,
            int? status,
            Guid? createdBy,
            DateTime? createdDate,
            string? createdByName,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? updatedByName,
            string? file,
            string? currentProcessCode,
            string? currentProcess,
            string? approver,
            string? approverId,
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
            List<AdvanceReimbursementDetailDto>? detail
          )
        {
            Id = id;
            Code = code;
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            EmployeeName = employeeName;
            CurrencyCode = currencyCode;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            AmountAdvance = amountAdvance;
            Date = date;
            Amount = amount;
            Description = description;
            Note = note;
            Status = status;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            CreatedByName = createdByName;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
            File = file;
            CurrentProcessCode = currentProcessCode;
            CurrentProcessName = currentProcess;
            Approver = approver;
            ApproverId = approverId;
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
            Detail = detail;
        }
        public bool IsValidAdvanceReimbursement(IAdvanceReimbursementRepository _context)
        {
            ValidationResult = new AdvanceReimbursementEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class AdvanceReimbursementDeleteCommand : AdvanceReimbursementCommand
    {
        public AdvanceReimbursementDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidAdvanceReimbursement(IAdvanceReimbursementRepository _context)
        {
            ValidationResult = new AdvanceReimbursementDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class AdvanceReimbursementStatusCommand : AdvanceReimbursementCommand
    {
        public AdvanceReimbursementStatusCommand(Guid id, int status)
        {
            Id = id; Status = status;
        }
    }
}
