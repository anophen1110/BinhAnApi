using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface ISupplierReviewsDetailRepository : IRepository<SupplierReviewsDetail>
    {
        Task<(IEnumerable<SupplierReviewsDetail>, int)> Filter(string keyword, IFopRequest request);
        Task<IEnumerable<SupplierReviewsDetail>> Filter(IEnumerable<Guid> ids);
        void Add(IEnumerable<SupplierReviewsDetail> t);
        void Update(IEnumerable<SupplierReviewsDetail> t);
        void Remove(IEnumerable<SupplierReviewsDetail> t);
        void UpdateField(IEnumerable<SupplierReviewsDetail> t);
        Task<IEnumerable<SupplierReviewsDetail>> Filter(string keyword, Dictionary<string, object> filter);
        Task<IEnumerable<SupplierReviewsDetail>> Filter(Guid? id);
        Task<IEnumerable<SupplierReviewsDetail>> GetByTargetSetupIds(IEnumerable<Guid> ids);
    }
}
