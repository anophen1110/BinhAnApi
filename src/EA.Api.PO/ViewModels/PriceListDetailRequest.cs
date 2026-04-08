using EA.Domain.PO.Models;

namespace EA.Api.PO.ViewModels
{
  public class AddPriceListDetailRequest
    {
        public string? Id { get; set; }
        public Guid? PriceListId { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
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
        public decimal? Price { get; set; }
        public string? Note { get; set; }

    }

    public class EditPriceListDetailRequest : AddPriceListDetailRequest
    {
    }
    public class DeletePriceListDetailRequest
    {
        public Guid Id { get; set; }
    }

}
