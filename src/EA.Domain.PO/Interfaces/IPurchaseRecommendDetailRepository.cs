using EA.Domain.po.Models;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.po.Interfaces
{
    public interface IPurchaseRecommendDetailRepository : IRepository<PurchaseRecommendDetail>
    {
        Task<(IEnumerable<PurchaseRecommendDetail>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<PurchaseRecommendDetail>> GetByPurchaseRecommendId(Guid id);
        Task<int> CountRecord(List<Guid> guids);

        void Add(IEnumerable<PurchaseRecommendDetail> t);
        void Update(IEnumerable<PurchaseRecommendDetail> t);
        void Remove(IEnumerable<PurchaseRecommendDetail> t);
    }
}
