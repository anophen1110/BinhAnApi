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

namespace EA.Application.PO.Commands
{
    public class ExpectedDeliveryCommand : Command
    {
        public Guid Id { get; set; }
        public Guid PurchaseProductId { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public decimal? QuantityExpected { get; set; }
        public string? Note { get; set; }
    }

    public class ExpectedDeliveryAddCommand : ExpectedDeliveryCommand
    {
        public ExpectedDeliveryAddCommand(
            Guid id,
            Guid purchaseProductId,
            decimal? quantityExpected,
            DateTime? expectedDate,
            string? note)
        {
            Id = id;
            PurchaseProductId = purchaseProductId;
            QuantityExpected= quantityExpected;
            ExpectedDate = expectedDate;
            Note = note;
        }
        public bool IsValidExpectedDelivery(IExpectedDeliveryRepository _context)
        {
            ValidationResult = new ExpectedDeliveryAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }

    public class ExpectedDeliveryEditCommand : ExpectedDeliveryCommand
    {
        public ExpectedDeliveryEditCommand(
            Guid id,
            Guid purchaseProductId,
            decimal? quantityExpected,
            DateTime? expectedDate,
            string? note)
        {
            Id = id;
            PurchaseProductId = purchaseProductId;
            QuantityExpected= quantityExpected;
            ExpectedDate = expectedDate;
            Note = note;
        }
        public bool IsValidExpectedDelivery(IExpectedDeliveryRepository _context)
        {
            ValidationResult = new ExpectedDeliveryEditCommandValidation(_context, Id).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class ExpectedDeliveryAddRangeCommand : Command
    {
        public ExpectedDeliveryAddRangeCommand(List<Guid> listGuidPurchaseProduct, List<ExpectedDeliveryDto>? list)
        {
            List= list;
            ListGuidPurchaseProduct= listGuidPurchaseProduct;
        }
        public List<ExpectedDeliveryDto>? List { get; set; }
        public List<Guid> ListGuidPurchaseProduct { get; set; }
    }

    public class ExpectedDeliveryDeleteCommand : ExpectedDeliveryCommand
    {
        public ExpectedDeliveryDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidExpectedDelivery(IExpectedDeliveryRepository _context)
        {
            ValidationResult = new ExpectedDeliveryDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
