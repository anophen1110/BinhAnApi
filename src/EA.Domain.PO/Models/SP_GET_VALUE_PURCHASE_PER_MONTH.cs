namespace EA.Domain.PO.Models
{
    public partial class SP_GET_VALUE_PURCHASE_PER_MONTH
    {
        public Guid Id { get; set; }
        public decimal? Value { get; set; }
        public decimal? PercentageDifference { get; set; }
    }
}
