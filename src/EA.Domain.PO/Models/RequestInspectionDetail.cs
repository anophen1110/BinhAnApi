using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Models
{
    public partial class RequestInspectionDetail : Entity, IAggregateRoot
    {

        public Guid RequestInspectionId { get; set; }

        public Guid? PurchaseProductId { get; set; }
        public Guid OrganizationId { get; set; }

        public decimal? QuantityRequest { get; set; }

        public string? Sonumber { get; set; }

        public string? Ponumber { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        /// <summary>
        /// Đối tượng
        /// </summary>
        public Guid? ObjectId { get; set; }

        public string? ObjectCode { get; set; }

        public string? ObjectName { get; set; }

        public bool? ExportInvoice { get; set; }

        public string? InvoiceNumber { get; set; }

        public DateTime? InvoiceDate { get; set; }

        /// <summary>
        /// Kho nhập
        /// </summary>
        public Guid? WarehouseId { get; set; }

        public string? WarehouseCode { get; set; }

        public string? WarehouseName { get; set; }

        public string? Note { get; set; }

        /// <summary>
        /// SL còn lại
        /// </summary>
        public decimal? QuantityRemaining { get; set; }

        public virtual RequestInspection RequestInspection { get; set; }
        public virtual PurchaseProduct PurchaseProduct { get; set; }
    }
}
