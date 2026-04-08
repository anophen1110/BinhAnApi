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
    public interface IAdvanceReimbursementDetailRepository: IRepository<AdvanceReimbursementDetail>
    {
        Task<(IEnumerable<AdvanceReimbursementDetail>, int)> Filter(string? keyword, IFopRequest request);
        void Add(IEnumerable<AdvanceReimbursementDetail> t);
        void Update(IEnumerable<AdvanceReimbursementDetail> t);
        void Remove(IEnumerable<AdvanceReimbursementDetail> t);
        Task<IEnumerable<AdvanceReimbursementDetail>> GetByParentId(Guid id);
    }
}
