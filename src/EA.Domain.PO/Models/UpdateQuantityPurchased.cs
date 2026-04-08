#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public class PurchaseRequestUpdateQuantityRequest
    {
        public List<POPurchaseProductRequest> ListUpdate { get; set; }
    }
    public class POPurchaseProductRequest
    {
        public int? StatusPurchase { get; set; }
        public Guid? ProductId { get; set; }
        public string UnitType { get; set; }
        public string UnitCode { get; set; }
        public decimal? QuantityPurchased { get; set; }
        public string? PurchaseRequestCode { get; set; }

    }
}
