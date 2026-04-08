using EA.NetDevPack.Domain;
using EA.Domain.PO.Models;
using System;
#nullable disable

namespace EA.Domain.PO.Models
{
    /// <summary>
    /// Danh sách trạng thái
    /// </summary>
    public partial class AdvanceRequestAttach : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }

        public Guid AdvanceRequestId { get; set; }

        public string? AdvanceRequestCode { get; set; }

        public Guid? PurchaseOrderId { get; set; }

        public string? PurchaseOrderCode { get; set; }

        public Guid? ProductId { get; set; }

        /// <summary>
        /// Mã sản phẩm NB
        /// </summary>
        public string? ProductCode { get; set; }

        public string? ProductCodeNcc { get; set; }

        /// <summary>
        /// Tên sản phẩm NB
        /// </summary>
        public string? ProductName { get; set; }

        public string? ProductNameNcc { get; set; }

        public string? ProductImage { get; set; }
        /// <summary>
        /// SL đơn hàng
        /// </summary>
        public decimal? Quantity { get; set; }

        /// <summary>
        /// SL hàng về
        /// </summary>
        public decimal? QuantityActualImport { get; set; }

        /// <summary>
        /// SL OK
        /// </summary>
        public decimal? QuantityOk { get; set; }

        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal? UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền
        /// </summary>
        public decimal? Amount { get; set; }
        /// <summary>
        /// Thành tiền nhập kho
        /// </summary>
        public decimal? AmountImport { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TaxRate { get; set; }
        public int? SortOrder { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }

        /// <summary>
        /// Lý do chọn NCC
        /// </summary>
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

        public decimal? DecimalField1 { get; set; }

        public decimal? DecimalField2 { get; set; }

        public decimal? DecimalField3 { get; set; }

        public decimal? DecimalField4 { get; set; }

        public decimal? DecimalField5 { get; set; }

        public int? IntField1 { get; set; }

        public int? IntField2 { get; set; }

        public int? IntField3 { get; set; }

        public bool? BitField1 { get; set; }

        public bool? BitField2 { get; set; }

        public bool? BitField3 { get; set; }

        public virtual AdvanceRequest AdvanceRequest { get; set; }
    }
}
