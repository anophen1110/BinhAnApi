using EA.Domain.po.Models;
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
    public interface IPurchaseRecommendRepository: IRepository<PurchaseRecommend>
    {
        Task<(IEnumerable<PurchaseRecommend>, int)> Filter(string? keyword, IFopRequest request);
    }
}
