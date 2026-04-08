using EA.Domain.PO.Models;
using EA.NetDevPack.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.po.Models
{
    public partial class PurchaseRecommend : Entity, IAggregateRoot
    {
        public PurchaseRecommend()
        {
            PurchaseRecommendDetails = new HashSet<PurchaseRecommendDetail>();
        }
        /// <summary>
        /// Số đề nghị
        /// </summary>
        public string Code { get; set; } = null!;

        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime? Date { get; set; }

        public Guid? OrganizationId { get; set; }

        public string? CurrencyCode { get; set; }

        public string? CurrencyName { get; set; }

        /// <summary>
        /// Quy trình duyệt
        /// </summary>
        public int? TypeWorkflow { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public int? Status { get; set; }

        public string? Note { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? CreatedByName { get; set; }

        public string? UpdatedByName { get; set; }
        /// <summary>
        /// LoginId ucra người có quyền nhìn thấy phiếu
        /// </summary>
        public string WatcherId { get; set; }

        public string? File { get; set; }
        public virtual ICollection<PurchaseRecommendDetail> PurchaseRecommendDetails { get; set; }
    }
}
