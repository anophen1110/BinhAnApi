using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#nullable disable

namespace EA.Domain.PO.Models
{
    public partial class AdvanceReimbursementDetail : Entity, IAggregateRoot
    {
        public Guid Id { get; set; }

        public Guid AdvanceReimbursementId { get; set; }

        public Guid? AdvanceRequestId { get; set; }

        /// <summary>
        /// Số phiếu tạm ứng
        /// </summary>
        public string AdvanceRequestCode { get; set; }

        public Guid? VendorId { get; set; }

        public Guid? AdvanceRequestDetailId { get; set; }

        public string VendorCode { get; set; }

        /// <summary>
        /// Tên nhà cung cấp
        /// </summary>
        public string VendorName { get; set; }

        public Guid? BankId { get; set; }

        public string BankCode { get; set; }

        public string BankName { get; set; }

        /// <summary>
        /// Số tài khoản
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Tên tài khoản
        /// </summary>
        public string AccountName { get; set; }

        public Guid? PaymentMethodId { get; set; }

        /// <summary>
        /// Phương thức thanh toán
        /// </summary>
        public string PaymentMethodName { get; set; }

        public string PurchaseOrderCode { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public string Description { get; set; }

        /// <summary>
        /// Số tiền tạm ứng
        /// </summary>
        public decimal? AmountAdvance { get; set; }

        /// <summary>
        /// Thành tiền
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// Thừa (thiếu)
        /// </summary>
        public decimal? AmountVariance { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedByName { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string UpdatedByName { get; set; }

        /// <summary>
        /// Lý do chọn NCC
        /// </summary>
        public string TextField1 { get; set; }

        public string TextField2 { get; set; }

        public string TextField3 { get; set; }

        public string TextField4 { get; set; }

        public string TextField5 { get; set; }

        public string TextField6 { get; set; }

        public string TextField7 { get; set; }

        public string TextField8 { get; set; }

        public string TextField9 { get; set; }

        public string TextField10 { get; set; }

        public decimal? DecimalField1 { get; set; }

        public decimal? DecimalField2 { get; set; }

        public decimal? DecimalField3 { get; set; }

        public decimal? DecimalField4 { get; set; }

        public decimal? DecimalField5 { get; set; }

        public int? IntField1 { get; set; }

        public int? IntField2 { get; set; }

        public int? IntField3 { get; set; }

        public int? DisplayOrder { get; set; }

        public virtual AdvanceReimbursement AdvanceReimbursement { get; set; }
    }
}
