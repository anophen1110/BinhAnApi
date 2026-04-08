#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ImportWarehouse : DynamicObject, IAggregateRoot
    {
        public ImportWarehouse()
        {
            ImportWarehouseProducts = new HashSet<ImportWarehouseProduct>();
            ImportWarehouseReceipts = new HashSet<ImportWarehouseReceipt>();           
        }
        public Guid? OrganizationId { get; set; }
        public string? Code { get; set; }
        public string? OrderCode { get; set; }
        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? Description { get; set; }
        public Guid? ReasonId { get; set; }
        public string? Reason { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseCode { get; set; }
        public string? WarehouseName { get; set; }
        public Guid?   EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public Guid? DeliveryMethodId { get; set; }
        public string? DeliveryMethodName { get; set; }
        public Guid? ShippingMethodId { get; set; }
        public string? ShippingMethodName { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public string? Province { get; set; }
        public string? District { get; set; }
        public string? Ward { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public int? ReceiptStatus { get; set; }
        public int? Status { get; set; }
        public string? Note { get; set; }
        public string? File { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ApproveBy { get; set; }
        public string? ApproveByName { get; set; }
        public string? ApproveComment { get; set; }
        public string? AsnCode { get; set; }
        public string? Socode { get; set; }
        public string? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectCode { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }
        public string? TextField1 { get; set; }
        public string? TextField2 { get; set; }
        public string? TextField3 { get; set; }
        public string? TextField4 { get; set; }
        public string? TextField5 { get; set; }
        public string? TextField6 { get; set; }
        public string? TextField7 { get; set; }
        public string? TextField8 { get; set; }
        public string? TextField9 { get; set; }
        public string? TextField10 { get; set; }
        public string? TextField11 { get; set; }
        public string? TextField12 { get; set; }
        public string? TextField13 { get; set; }
        public string? TextField14 { get; set; }
        public string? TextField15 { get; set; }
        public decimal? DecimalField1 { get; set; }
        public decimal? DecimalField2 { get; set; }
        public decimal? DecimalField3 { get; set; }
        public decimal? DecimalField4 { get; set; }
        public decimal? DecimalField5 { get; set; }
        public decimal? DecimalField6 { get; set; }
        public decimal? DecimalField7 { get; set; }
        public decimal? DecimalField8 { get; set; }
        public decimal? DecimalField9 { get; set; }
        public decimal? DecimalField10 { get; set; }
        public int? IntField1 { get; set; }
        public int? IntField2 { get; set; }
        public int? IntField3 { get; set; }
        public int? IntField4 { get; set; }
        public int? IntField5 { get; set; }
        public bool? BoolField1 { get; set; }
        public bool? BoolField2 { get; set; }
        public bool? BoolField3 { get; set; }
        public bool? BoolField4 { get; set; }
        public bool? BoolField5 { get; set; }
        public virtual ICollection<ImportWarehouseProduct> ImportWarehouseProducts { get; set; }
        public decimal? TotalQuantity
        {
            get
            {
                return ImportWarehouseProducts?.Sum(x => x.QuantityRequest);
            }
        }
        public virtual ICollection<ImportWarehouseReceipt> ImportWarehouseReceipts { get; set; } 
    }
}
