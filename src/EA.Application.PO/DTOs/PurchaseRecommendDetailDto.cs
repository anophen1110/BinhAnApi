using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.DTOs
{
    public class PurchaseRecommendDetailDto
    {
        public Guid Id { get; set; }
        public Guid? PurchaseRecommendId { get; set; }
        public Guid? PurchaseRequestDetailId { get; set; }
        public decimal? QuantityRecommende { get; set; }
        public string? Note { get; set; }
        public Guid? VendorId1 { get; set; }
        public string? VendorName1 { get; set; }
        public decimal? UnitPrice1 { get; set; }
        public string? Note1 { get; set; }
        public Guid? VendorId2 { get; set; }
        public string? VendorName2 { get; set; }
        public decimal? UnitPrice2 { get; set; }
        public string? Note2 { get; set; }
        public Guid? VendorId3 { get; set; }
        public string? VendorName3 { get; set; }
        public decimal? UnitPrice3 { get; set; }
        public string? Note3 { get; set; }
        public int? DisplayOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public bool? Checkbox1 { get; set; }
        public bool? Checkbox2 { get; set; }
        public bool? Checkbox3 { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; } = null!;
        public string? ProductName { get; set; } = null!;
        public string? ProductCodeNcc { get; set; }
        public string? ProductNameNcc { get; set; }
        public string? SubUnitCode { get; set; }
        public string? SubUnitName { get; set; }
        public decimal? SubQuantity { get; set; }
        public string? UnitType { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
    }
}
