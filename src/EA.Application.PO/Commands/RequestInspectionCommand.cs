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
    public class RequestInspectionCommand : Command
    {
        public Guid Id { get; set; }

        public Guid OrganizationId { get; set; }

        /// <summary>
        /// Số phiếu
        /// </summary>
        public string Code { get; set; } = null!;

        /// <summary>
        /// Số đơn mua hàng
        /// </summary>
        public Guid? PurchaseOrderId { get; set; }

        /// <summary>
        /// Loại phiếu, 0: Nhập mua
        /// </summary>
        public int? Type { get; set; }

        /// <summary>
        /// Người yêu cầu
        /// </summary>
        public Guid? RequestEmployeeId { get; set; }

        public string? RequestEmployeeCode { get; set; }

        public string? RequestEmployeeName { get; set; }

        /// <summary>
        /// Đối tượng
        /// </summary>
        public Guid? ObjectId { get; set; }

        public string? ObjectCode { get; set; }

        public string? ObjectName { get; set; }

        /// <summary>
        /// Ngày yêu cầu
        /// </summary>
        public DateTime? RequestDate { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// Người giao hàng
        /// </summary>
        public string? DeliveryEmployee { get; set; }

        /// <summary>
        /// Số hóa đơn
        /// </summary>
        public string? InvoiceNumber { get; set; }

        /// <summary>
        /// Ngày hóa đơn
        /// </summary>
        public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Kho nhập
        /// </summary>
        public Guid? WarehouseId { get; set; }

        public string? WarehouseCode { get; set; }

        public string? WarehouseName { get; set; }

        /// <summary>
        /// Tiền tệ
        /// </summary>
        public string? CurrencyCode { get; set; }

        /// <summary>
        /// Tỉ giá
        /// </summary>
        public decimal? ExchangeRate { get; set; }

        public string? Calculation { get; set; }

        /// <summary>
        /// Số tờ khai
        /// </summary>
        public string? DeclarationNumber { get; set; }

        /// <summary>
        /// Mức độ ưu tiên
        /// </summary>
        public int? Priority { get; set; }

        /// <summary>
        /// Đối tượng kê khai thuế
        /// </summary>
        public string? ObjectDeclareTax { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Kiểm tra tất cả
        /// </summary>
        public bool? CheckAll { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public Guid? UpdatedBy { get; set; }

        public string? CreatedByName { get; set; }

        public string? UpdatedByName { get; set; }
        public string? File { get; set; }
        public List<RequestInspectionDetailDto> Details { get; set; }
    }
    public class RequestInspectionAddCommand : RequestInspectionCommand
    {
        public RequestInspectionAddCommand(
            Guid id,
            Guid organizationId,
            string code,
            Guid? purchaseOrderId,
            int? type,
            Guid? requestEmployeeId,
            string? requestEmployeeCode,
            string? requestEmployeeName,
            Guid? objectId,
            string? objectCode,
            string? objectName,
            DateTime? requestDate,
            int? status,
            string? deliveryEmployee,
            string? invoiceNumber,
            DateTime? invoiceDate,
            Guid? warehouseId,
            string? warehouseCode,
            string? warehouseName,
            string? currencyCode,
            decimal? exchangeRate,
            string? calculation,
            string? declarationNumber,
            int? priority,
            string? objectDeclareTax,
            string? note,
            bool? checkAll,
            string? file,
            List<RequestInspectionDetailDto> details
          )
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            PurchaseOrderId = purchaseOrderId;
            Type = type;
            RequestEmployeeId = requestEmployeeId;
            RequestEmployeeCode = requestEmployeeCode;
            RequestEmployeeName = requestEmployeeName;
            ObjectId = objectId;
            ObjectCode = objectCode;
            ObjectName = objectName;
            RequestDate = requestDate;
            Status = status;
            DeliveryEmployee = deliveryEmployee;
            InvoiceNumber = invoiceNumber;
            InvoiceDate = invoiceDate;
            WarehouseId = warehouseId;
            WarehouseCode = warehouseCode;
            WarehouseName = warehouseName;
            CurrencyCode = currencyCode;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            DeclarationNumber = declarationNumber;
            Priority = priority;
            ObjectDeclareTax = objectDeclareTax;
            Note = note;
            CheckAll = checkAll;
            Details = details;
            File= file;
        }
        public bool IsValidRequestInspection(IRequestInspectionRepository _context)
        {
            ValidationResult = new RequestInspectionAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class RequestInspectionEditCommand : RequestInspectionCommand
    {
        public RequestInspectionEditCommand(
            Guid id,
            Guid organizationId,
            string code,
            Guid? purchaseOrderId,
            int? type,
            Guid? requestEmployeeId,
            string? requestEmployeeCode,
            string? requestEmployeeName,
            Guid? objectId,
            string? objectCode,
            string? objectName,
            DateTime? requestDate,
            int? status,
            string? deliveryEmployee,
            string? invoiceNumber,
            DateTime? invoiceDate,
            Guid? warehouseId,
            string? warehouseCode,
            string? warehouseName,
            string? currencyCode,
            decimal? exchangeRate,
            string? calculation,
            string? declarationNumber,
            int? priority,
            string? objectDeclareTax,
            string? note,
            bool? checkAll,
            string? file,
            List<RequestInspectionDetailDto> details
          )
        {
            Id = id;
            OrganizationId = organizationId;
            Code = code;
            PurchaseOrderId = purchaseOrderId;
            Type = type;
            RequestEmployeeId = requestEmployeeId;
            RequestEmployeeCode = requestEmployeeCode;
            RequestEmployeeName = requestEmployeeName;
            ObjectId = objectId;
            ObjectCode = objectCode;
            ObjectName = objectName;
            RequestDate = requestDate;
            Status = status;
            DeliveryEmployee = deliveryEmployee;
            InvoiceNumber = invoiceNumber;
            InvoiceDate = invoiceDate;
            WarehouseId = warehouseId;
            WarehouseCode = warehouseCode;
            WarehouseName = warehouseName;
            CurrencyCode = currencyCode;
            ExchangeRate = exchangeRate;
            Calculation = calculation;
            DeclarationNumber = declarationNumber;
            Priority = priority;
            ObjectDeclareTax = objectDeclareTax;
            Note = note;
            CheckAll = checkAll;
            Details = details;
            File= file;
        }
        public bool IsValidRequestInspection(IRequestInspectionRepository _context, Guid id)
        {
            ValidationResult = new RequestInspectionEditCommandValidation(_context, id).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class RequestInspectionDeleteCommand : RequestInspectionCommand
    {
        public RequestInspectionDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidRequestInspection(IRequestInspectionRepository _context)
        {
            ValidationResult = new RequestInspectionDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
