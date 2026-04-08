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
    public class ReceiptGoodCommand : Command
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = null!;

        public DateTime? Date { get; set; }

        public string? RequestImportWarehouseCode { get; set; }

        public string? DeliveryCondition { get; set; }

        public Guid? ShippingUnitId { get; set; }

        public string? ShippingUnitCode { get; set; }

        public string? ShippingUnitName { get; set; }

        public string? ShippingMethod { get; set; }

        public string? PackingMethod { get; set; }

        public string? DeparturePortCode { get; set; }

        public string? ArrivalPortCode { get; set; }

        public DateTime? Etd { get; set; }

        public DateTime? Eta { get; set; }

        public DateTime? Atd { get; set; }

        public DateTime? Ata { get; set; }

        public string? BillOfLadingNumber { get; set; }

        public int? DisplayOrder { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedByName { get; set; }

        public string? CreatedByName { get; set; }
    }
    public class ReceiptGoodAddCommand : ReceiptGoodCommand
    {
        public ReceiptGoodAddCommand(
            Guid id,
          string code,
DateTime? date,
string? requestImportWarehouseCode,
string? deliveryCondition,
Guid? shippingUnitId,
string? shippingUnitCode,
string? shippingUnitName,
string? shippingMethod,
string? packingMethod,
string? departurePortCode,
string? arrivalPortCode,
DateTime? etd,
DateTime? eta,
DateTime? atd,
DateTime? ata,
string? billOfLadingNumber,
int? displayOrder,
Guid? createdBy,
DateTime createdDate,
string? createdByName
          )
        {
            Code = code;
            Date = date;
            RequestImportWarehouseCode = requestImportWarehouseCode;
            DeliveryCondition = deliveryCondition;
            ShippingUnitId = shippingUnitId;
            ShippingUnitCode = shippingUnitCode;
            ShippingUnitName = shippingUnitName;
            ShippingMethod = shippingMethod;
            PackingMethod = packingMethod;
            DeparturePortCode = departurePortCode;
            ArrivalPortCode = arrivalPortCode;
            Etd = etd;
            Eta = eta;
            Atd = atd;
            Ata = ata;
            BillOfLadingNumber = billOfLadingNumber;
            DisplayOrder = displayOrder;
            CreatedDate = createdDate;
            CreatedBy = createdBy;
            CreatedByName = createdByName;
        }
        public bool IsValidReceiptGood(IReceiptGoodRepository _context)
        {
            ValidationResult = new ReceiptGoodAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class ReceiptGoodEditCommand : ReceiptGoodCommand
    {
        public ReceiptGoodEditCommand(
            Guid id,
           string code,
DateTime? date,
string? requestImportWarehouseCode,
string? deliveryCondition,
Guid? shippingUnitId,
string? shippingUnitCode,
string? shippingUnitName,
string? shippingMethod,
string? packingMethod,
string? departurePortCode,
string? arrivalPortCode,
DateTime? etd,
DateTime? eta,
DateTime? atd,
DateTime? ata,
string? billOfLadingNumber,
int? displayOrder,
Guid? updatedBy,
DateTime? updatedDate,
string? updatedByName
          )
        {
            Code = code;
            Date = date;
            RequestImportWarehouseCode = requestImportWarehouseCode;
            DeliveryCondition = deliveryCondition;
            ShippingUnitId = shippingUnitId;
            ShippingUnitCode = shippingUnitCode;
            ShippingUnitName = shippingUnitName;
            ShippingMethod = shippingMethod;
            PackingMethod = packingMethod;
            DeparturePortCode = departurePortCode;
            ArrivalPortCode = arrivalPortCode;
            Etd = etd;
            Eta = eta;
            Atd = atd;
            Ata = ata;
            BillOfLadingNumber = billOfLadingNumber;
            DisplayOrder = displayOrder;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
        }
        public bool IsValidReceiptGood(IReceiptGoodRepository _context)
        {
            ValidationResult = new ReceiptGoodEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class ReceiptGoodDeleteCommand : ReceiptGoodCommand
    {
        public ReceiptGoodDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidReceiptGood(IReceiptGoodRepository _context)
        {
            ValidationResult = new ReceiptGoodDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
