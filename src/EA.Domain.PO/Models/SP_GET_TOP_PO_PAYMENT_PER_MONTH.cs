namespace EA.Domain.PO.Models
{
    public partial class SP_SITUATION_PAYMENT_TOP_HIGHEST_VALUE_PO
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountPayment { get; set; }
        public string? Note { get; set; }
    }
}
