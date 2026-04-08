#nullable disable
using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Phiếu trả hàng
    /// </summary>
    public partial class ReturnOrder : Entity, IAggregateRoot
    {
        public ReturnOrder()
        {
            ReturnOrderProducts = new HashSet<ReturnOrderProduct>();
        }
        public Guid Id { get; set; }
        public string Code { get; set; }


        public Guid? VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public Guid? VendorAddressId { get; set; }

        public Guid? EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }

        //public Guid? ObjectId { get; set; }
        //public string ObjectCode { get; set; }
        //public string ObjectName { get; set; }
        //public Guid? ObjectAddressId { get; set; }
        public string OrderCode { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? Calculation { get; set; }
        //public Guid? ObjectEmployeeId { get; set; }
        //public string ObjectEmployeeCode { get; set; }
        //public string ObjectEmployeeName { get; set; }
        public string Note { get; set; }
        public int? Status { get; set; }
        public Guid? WarehouseId { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseName { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? File { get; set; }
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
        public virtual ICollection<ReturnOrderProduct> ReturnOrderProducts { get; set; }
        //public virtual Object Object { get; set; }
        //public virtual ObjectAddress ObjectAddress { get; set; }

    }
}
