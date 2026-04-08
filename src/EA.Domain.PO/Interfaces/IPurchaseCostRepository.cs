using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseCostRepository: IRepository<PurchaseCost>
    {
        Task<(IEnumerable<PurchaseCost>, int)> Filter(string? keyword, IFopRequest request);
        void Add(IEnumerable<PurchaseCost> t);
        void Update(IEnumerable<PurchaseCost> t);
        void Remove(IEnumerable<PurchaseCost> t);
    }
}
