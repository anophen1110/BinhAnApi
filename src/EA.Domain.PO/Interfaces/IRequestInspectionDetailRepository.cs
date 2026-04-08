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
    public interface IRequestInspectionDetailRepository: IRepository<RequestInspectionDetail>
    {
        Task<(IEnumerable<RequestInspectionDetail>, int)> Filter(string? keyword, IFopRequest request);
        void Add(IEnumerable<RequestInspectionDetail> t);
        void Update(IEnumerable<RequestInspectionDetail> t);
        void Remove(IEnumerable<RequestInspectionDetail> t);
    }
}
