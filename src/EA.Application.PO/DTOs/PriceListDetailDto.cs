

using EA.NetDevPack.Utilities;

namespace EA.Application.PO.DTOs
{
    public class PriceListDetailDto
    {
        public Guid Id { get; set; }
        public Guid PriceListId { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public decimal? ProductPrice { get; set; }
        //public string? ProductPriceString => FormatNumber.AddPeriod((decimal?)ProductPrice, 2) ?? "";
        public string? ProductCurrency { get; set; }
        public string? UnitType { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public int? QuantityMin { get; set; }
        public int? Type { get; set; }
        public decimal? FixPrice { get; set; }
        public int? TypeDiscount { get; set; }
        public double? DiscountRate { get; set; }
        public decimal? DiscountValue { get; set; }
        public int? DisplayOrder { get; set; }
        public decimal? Moq { get; set; }
        public bool? IsMoq { get; set; }
        public decimal? UnitPriceBuy { get; set; }
        public decimal? Ratio { get; set; }
        public decimal? ShippingCostsPercent { get; set; }
        public decimal? TaxImportPercent { get; set; }
        public decimal? TaxTTDBPercent { get; set; }
        public decimal? TaxBVMTPercent { get; set; }
        public decimal? TaxOtherPercent1 { get; set; }
        public decimal? TaxOtherPercent2 { get; set; }
        public string? Note { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public decimal? Price { get; set; }
    }
    public class PLDetailValidateDto
    {
        public UInt32 Row { get; set; }
        public bool IsValid
        {
            get
            {
                return Errors.Count == 0;
            }
        }
        public List<string> Errors { get; set; } = new List<string>();
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public Guid? UnitId { get; set; }
        public string? UnitCode { get; set; }
        public string? UnitName { get; set; }
        public string? QuantityMin { get; set; }
        public string? UnitPriceBuy { get; set; }
        public string? Tax { get; set; }
        public string? Note { get; set; }
        public string? UnitType { get; set; }
    }
}
