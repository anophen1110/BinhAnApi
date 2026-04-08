using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Consul;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using EA.Application.po.Commands.Validations;
using EA.Application.PO.DTOs;
using EA.Domain.po.Interfaces;
using EA.Domain.po.Models;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;

namespace EA.Application.po.Commands
{
    public class PurchaseRecommendCommand : Command
    {
        public Guid Id { get; set; }

        /// <summary>
        /// Số đề nghị
        /// </summary>
        public string Code { get; set; } = null!;

        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime? Date { get; set; }

        public string? CurrencyCode { get; set; }

        public string? CurrencyName { get; set; }

        /// <summary>
        /// Quy trình duyệt
        /// </summary>
        public int? TypeWorkflow { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }

        public string? Note { get; set; }

        public Guid? OrganizationId { get; set; }
        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? CreatedByName { get; set; }

        public string? UpdatedByName { get; set; }

        public string? File { get; set; }
        /// <summary>
        /// Chuyển xử lý quy trình
        /// </summary>
        public bool? IsTransferProcess { get; set; }
        public bool? HasWorkflow { get; set; }

        public List<PurchaseRecommendDetailDto>? PurchaseRecommendDetail { get; set; }
        public List<DeleteByIdDto>? DeletePurchaseRecommendDetail { get; set; }
    }
    public class PurchaseRecommendAddCommand : PurchaseRecommendCommand
    {
        public PurchaseRecommendAddCommand(
             Guid id,
            string code,
            DateTime? date,
            string? currencyCode,
            string? currencyName,
            int? typeWorkflow,
            int? status,
            string? note,
            Guid? organizationId,
            string? file,
            Guid? createdBy,
            DateTime? createdDate,
            string? createdByName,
            bool? isTransferProcess,
            bool? hasWorkflow,
            List<PurchaseRecommendDetailDto>? details
          )
        {
            Id = id;
            Code = code;
            Date = date;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            TypeWorkflow = typeWorkflow;
            Status = status;
            Note = note;
            OrganizationId = organizationId;
            File = file;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            CreatedByName = createdByName;
            IsTransferProcess = isTransferProcess;
            HasWorkflow = hasWorkflow;
            PurchaseRecommendDetail = details;
        }
        public bool IsValidPurchaseRecommend(IPurchaseRecommendRepository _context)
        {
            ValidationResult = new PurchaseRecommendAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseRecommendEditCommand : PurchaseRecommendCommand
    {
        public PurchaseRecommendEditCommand(
           Guid id,
            string code,
            DateTime? date,
            string? currencyCode,
            string? currencyName,
            int? typeWorkflow,
            int? status,
            string? note,
            Guid? organizationId,
            string? file,
            Guid? createdBy,
            DateTime? createdDate,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? createdByName,
            string? updatedByName,
            bool? isTransferProcess,
            bool? hasWorkflow,
            List<PurchaseRecommendDetailDto>? details,
            List<DeleteByIdDto>? deleteDetails
          )
        {
            Id = id;
            Code = code;
            Date = date;
            CurrencyCode = currencyCode;
            CurrencyName = currencyName;
            TypeWorkflow = typeWorkflow;
            Status = status;
            Note = note;
            OrganizationId = organizationId;
            File = file;
            CreatedBy = createdBy;
            CreatedDate = createdDate;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            CreatedByName = createdByName;
            UpdatedByName = updatedByName; 
            IsTransferProcess = isTransferProcess;
            HasWorkflow = hasWorkflow;
            PurchaseRecommendDetail = details;
            DeletePurchaseRecommendDetail = deleteDetails;
        }
        public bool IsValidPurchaseRecommend(IPurchaseRecommendRepository _context)
        {
            ValidationResult = new PurchaseRecommendEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseRecommendDeleteCommand : PurchaseRecommendCommand
    {
        public PurchaseRecommendDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPurchaseRecommend(IPurchaseRecommendRepository _context)
        {
            ValidationResult = new PurchaseRecommendDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
