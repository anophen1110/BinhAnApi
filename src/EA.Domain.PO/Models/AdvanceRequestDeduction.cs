using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;
#nullable disable

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Chi tiết giảm trừ
    /// </summary>
    public partial class AdvanceRequestDeduction : Entity, IAggregateRoot
    {
        public Guid AdvanceRequestId { get; set; }
        public string? AdvanceRequestCode { get; set; }
        /// <summary>
        /// Mã id loại chứng từ
        /// </summary>
        public Guid? VoucherTypeId { get; set; }
        /// <summary>
        /// Mã loại chứng từ
        /// </summary>
        public string? VoucherTypeCode { get; set; }
        /// <summary>
        /// Tên loại chứng từ
        /// </summary>
        public string? VoucherTypeName { get; set; }
        /// <summary>
        /// Số chứng từ
        /// </summary>
        public string? VoucherNumber { get; set; }
        /// <summary>
        /// Ngày chứng từ
        /// </summary>
        public DateTime? VoucherDate { get; set; }
        /// <summary>
        /// Số tiền
        /// </summary>
        public decimal? Amount { get; set; }
        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
        public int? SortOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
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
        public DateTime? DateField1 { get; set; }
        public DateTime? DateField2 { get; set; }
        public DateTime? DateField3 { get; set; }
        public DateTime? DateField4 { get; set; }
        public DateTime? DateField5 { get; set; }
        public bool? BitField1 { get; set; }
        public bool? BitField2 { get; set; }
        public bool? BitField3 { get; set; }
        public bool? BitField4 { get; set; }
        public bool? BitField5 { get; set; }

        public virtual AdvanceRequest AdvanceRequest { get; set; }
    }
}
