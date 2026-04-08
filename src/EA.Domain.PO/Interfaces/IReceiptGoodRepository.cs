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
    public interface IReceiptGoodRepository: IRepository<ReceiptGood>
    {
        Task<(IEnumerable<ReceiptGood>, int)> Filter(string? keyword, IFopRequest request);
        void Add(IEnumerable<ReceiptGood> t);
        void Update(IEnumerable<ReceiptGood> t);
        void Remove(IEnumerable<ReceiptGood> t);
    }
}
