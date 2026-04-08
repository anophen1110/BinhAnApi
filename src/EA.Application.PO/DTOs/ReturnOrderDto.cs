using EA.NetDevPack.Utilities;

namespace EA.Application.PO.DTOs
{
    /// <summary>
    /// PO.W.01_ Trả lại hàng mua
    /// </summary>
    public partial class ReturnOrderDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? VendorImage { get; set; }
        public Guid? VendorAddressId { get; set; }
        public string? VendorAddress { get; set; }
        public string OrderCode { get; set; }
        public Guid? OrderId { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        public Guid? EmployeeId { get; set; }
        public string? Employee { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeePhone { get; set; }
        public string? EmployeeImage { get; set; }
        public string Note { get; set; }
        public int? Status { get; set; }
        public Guid? WarehouseId { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? ReturnDateString
        {
            get
            {
                if (ReturnDate!= null)
                    return Convert.ToDateTime(ReturnDate).ToString("dd/MM/yyyy");
                else
                    return "";
            }
        }
        public List<FileDto>? Files { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string ApproveByName { get; set; }
        public string ApproveComment { get; set; }
        public string? ExportDay { get; set; }
        public string? ExportMonth { get; set; }
        public string? ExportYear { get; set; }
        public decimal? AmountNoTax { get; set; }
        public decimal? AmountTax { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? AmountString
        {
            get
            {
                return FormatNumber.AddPeriod(AmountNoTax, 2);
            }
        }
        public string? AmountTaxString
        {
            get
            {
                return FormatNumber.AddPeriod(AmountTax, 2);
            }
        }
        public string? TotalAmountString
        {
            get
            {
                return FormatNumber.AddPeriod(TotalAmount, 2);
            }
        }
        public string? TotalAmountText { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public ICollection<ReturnOrderProductDto> Details { get; set; }
        public ICollection<PaymentInfomationDto>? PaymentInfomation { get; set; }
    }
    public class ReturnOrderDetailValidateDto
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
        public string? QuantityReturn { get; set; }
        public string? UnitPrice { get; set; }
        public string? TaxCategoryId { get; set; }
        public string? Tax { get; set; }
        public string? TaxRate { get; set; }
        public string? ReasonReturnName { get; set; }
        public string? UnitType { get; set; }

    }
}