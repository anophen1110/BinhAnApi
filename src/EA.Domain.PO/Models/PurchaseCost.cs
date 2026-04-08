using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public partial class PurchaseCost : Entity, IAggregateRoot
    {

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
        public bool? BoolField1 { get; set; }
        public bool? BoolField2 { get; set; }
        public virtual PurchaseOrder? PurchaseOrder { get; set; }
    }
}
