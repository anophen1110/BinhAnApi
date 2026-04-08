#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    public partial class ImportWarehouseReceipt : Entity, IAggregateRoot
    {
        public ImportWarehouseReceipt()
        {
            ImportWarehouseReceiptProducts = new HashSet<ImportWarehouseReceiptProduct>();
        }

        public Guid? ImportWarehouseId { get; set; }
        public string Code { get; set; }
        public DateTime? ImportDate { get; set; }

        public Guid? EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        //Nhân viên
        //public Guid? ObjectId { get; set; }
        //public string ObjectCode { get; set; }
        //public string ObjectName { get; set; }
        public int? Status { get; set; }
        public decimal? TotalQuantityImport { get; set; }
        public string Note { get; set; }
        public Guid? ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string ApproveByName { get; set; }
        public string ApproveComment { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }

        public virtual ImportWarehouse ImportWarehouse { get; set; }
        public virtual ICollection<ImportWarehouseReceiptProduct> ImportWarehouseReceiptProducts { get; set; }
    }
}
