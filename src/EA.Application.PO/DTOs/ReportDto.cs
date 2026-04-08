

namespace EA.Application.PO.DTOs
{
    public class ReportDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid? ReportTypeId { get; set; }
        public string? ContractTypeId { get; set; }
        public string? ContractTypeName { get; set; }
        public string? PurchaseTypeId { get; set; }
        public string? PurchaseTypeName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? EmployeePurchaseId { get; set; }
        public string? EmployeePurchaseCode { get; set; }
        public string? EmployeePurchaseName { get; set; }
        public string? CategoryRootId { get; set; }
        public string? CategoryRootName { get; set; }
        public string? ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? CurrencyCode { get; set; }
        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }
        public DateTime? LoadDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedByName { get; set; }
        public string? Error { get; set; }
    }
}
