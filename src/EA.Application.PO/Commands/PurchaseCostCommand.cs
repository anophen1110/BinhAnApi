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
    public class PurchaseCostCommand : Command
    {

        public Guid Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Guid CostId { get; set; }

        public string? CostCode { get; set; }

        public string? CostName { get; set; }

        public decimal? AmountCost { get; set; }

        public decimal? AmountCostQd { get; set; }

        public string? CurrencyCode { get; set; }

        public string? Calculation { get; set; }

        public decimal? ExchangeRate { get; set; }

        public Guid? TaxId { get; set; }

        public string? Tax { get; set; }
        public decimal? TaxRate { get; set; }

        public decimal? AmountTax { get; set; }

        public string? CustomsDeclarationNumber { get; set; }

        public string? BillOfLadingNumber { get; set; }

        public string? InvoiceCode { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string? InvoiceForm { get; set; }

        public string? InvoiceSymbol { get; set; }

        public Guid? ServiceProviderId { get; set; }

        public string? ServiceProviderCode { get; set; }

        public string? ServiceProviderName { get; set; }

        public Guid? ShippingUnitId { get; set; }

        public string? ShippingUnitCode { get; set; }

        public string? ShippingUnitName { get; set; }

        public DateTime? ShippingDate { get; set; }

        public string? Note { get; set; }

        public int? DisplayOrder { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? CreatedBy { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedByName { get; set; }

        public string? CreatedByName { get; set; }
    }
    public class PurchaseCostAddCommand : PurchaseCostCommand
    {
        public PurchaseCostAddCommand(
            Guid id,
            Guid costId,
            string? costCode,
            string? costName,
            decimal? amountCost,
            decimal? amountCostQd,
            string? currencyCode,
            string? calculation,
            decimal? exchangeRate,
            Guid? taxId,
            string? tax,
            decimal? taxRate,
            decimal? amountTax,
            string? customsDeclarationNumber,
            string? billOfLadingNumber,
            string? invoiceCode,
            DateTime? invoiceDate,
            string? invoiceForm,
            string? invoiceSymbol,
            Guid? serviceProviderId,
            string? serviceProviderCode,
            string? serviceProviderName,
            Guid? shippingUnitId,
            string? shippingUnitCode,
            string? shippingUnitName,
            DateTime? shippingDate,
            string? note,
            int? displayOrder,
            DateTime createdDate,
            Guid? createdBy,
            string? createdByName
        )
        {
            Id = id;
            CostId = costId;
            CostCode = costCode;
            CostName = costName;
            AmountCost = amountCost;
            AmountCostQd = amountCostQd;
            CurrencyCode = currencyCode;
            Calculation = calculation;
            ExchangeRate = exchangeRate;
            TaxId = taxId;
            Tax = tax;
            TaxRate = taxRate;
            AmountTax = amountTax;
            CustomsDeclarationNumber = customsDeclarationNumber;
            BillOfLadingNumber = billOfLadingNumber;
            InvoiceCode = invoiceCode;
            InvoiceDate = invoiceDate;
            InvoiceForm = invoiceForm;
            InvoiceSymbol = invoiceSymbol;
            ServiceProviderId = serviceProviderId;
            ServiceProviderCode = serviceProviderCode;
            ServiceProviderName = serviceProviderName;
            ShippingUnitId = shippingUnitId;
            ShippingUnitCode = shippingUnitCode;
            ShippingUnitName = shippingUnitName;
            ShippingDate = shippingDate;
            Note = note;
            DisplayOrder = displayOrder;
            CreatedDate = createdDate;
            CreatedBy = createdBy;
            CreatedByName = createdByName;
        }
        public bool IsValidPurchaseCost(IPurchaseCostRepository _context)
        {
            ValidationResult = new PurchaseCostAddCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseCostEditCommand : PurchaseCostCommand
    {
        public PurchaseCostEditCommand(
            Guid id,
            Guid costId,
            string? costCode,
            string? costName,
            decimal? amountCost,
            decimal? amountCostQd,
            string? currencyCode,
            string? calculation,
            decimal? exchangeRate,
            Guid? taxId,
            string? tax,
            decimal? taxRate,
            decimal? amountTax,
            string? customsDeclarationNumber,
            string? billOfLadingNumber,
            string? invoiceCode,
            DateTime? invoiceDate,
            string? invoiceForm,
            string? invoiceSymbol,
            Guid? serviceProviderId,
            string? serviceProviderCode,
            string? serviceProviderName,
            Guid? shippingUnitId,
            string? shippingUnitCode,
            string? shippingUnitName,
            DateTime? shippingDate,
            string? note,
            int? displayOrder,
            Guid? updatedBy,
            DateTime? updatedDate,
            string? updatedByName
        )
        {
            Id = id;
            CostId = costId;
            CostCode = costCode;
            CostName = costName;
            AmountCost = amountCost;
            AmountCostQd = amountCostQd;
            CurrencyCode = currencyCode;
            Calculation = calculation;
            ExchangeRate = exchangeRate;
            TaxId = taxId;
            Tax = tax;
            TaxRate = taxRate;
            AmountTax = amountTax;
            CustomsDeclarationNumber = customsDeclarationNumber;
            BillOfLadingNumber = billOfLadingNumber;
            InvoiceCode = invoiceCode;
            InvoiceDate = invoiceDate;
            InvoiceForm = invoiceForm;
            InvoiceSymbol = invoiceSymbol;
            ServiceProviderId = serviceProviderId;
            ServiceProviderCode = serviceProviderCode;
            ServiceProviderName = serviceProviderName;
            ShippingUnitId = shippingUnitId;
            ShippingUnitCode = shippingUnitCode;
            ShippingUnitName = shippingUnitName;
            ShippingDate = shippingDate;
            Note = note;
            DisplayOrder = displayOrder;
            UpdatedBy = updatedBy;
            UpdatedDate = updatedDate;
            UpdatedByName = updatedByName;
        }
        public bool IsValidPurchaseCost(IPurchaseCostRepository _context)
        {
            ValidationResult = new PurchaseCostEditCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
    public class PurchaseCostDeleteCommand : PurchaseCostCommand
    {
        public PurchaseCostDeleteCommand(Guid id)
        {
            Id = id;
        }
        public bool IsValidPurchaseCost(IPurchaseCostRepository _context)
        {
            ValidationResult = new PurchaseCostDeleteCommandValidation(_context).Validate(this);
            return ValidationResult.IsValid;
        }
    }
}
