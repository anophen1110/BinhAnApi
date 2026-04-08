using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface ISupplierReviewRepository : IRepository<SupplierReview>
    {
        Task<(IEnumerable<SupplierReviewPaging>, int)> Filter(string keyword, IFopRequest request);
        Task<IEnumerable<SupplierReview>> Filter(IEnumerable<Guid> ids);
        void Add(IEnumerable<SupplierReview> t);
        void Update(IEnumerable<SupplierReview> t);
        void Remove(IEnumerable<SupplierReview> t);
        void UpdateField(IEnumerable<SupplierReview> t);
        Task<IEnumerable<SupplierReview>> Filter(string keyword, Dictionary<string, object> filter);
        Task<IEnumerable<SupplierReview>> Filter(Guid? id);
    }
}
