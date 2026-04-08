using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public partial class ReceiptGood : Entity, IAggregateRoot
    {
        public Guid PurchaseOrderId { get; set; }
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
        public virtual PurchaseOrder? PurchaseOrder { get; set; }
    }
}
