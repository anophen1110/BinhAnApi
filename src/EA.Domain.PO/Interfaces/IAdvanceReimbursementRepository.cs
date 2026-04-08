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
    public interface IAdvanceReimbursementRepository: IRepository<AdvanceReimbursement>
    {
        Task<(IEnumerable<AdvanceReimbursement>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<AdvanceReimbursement>> GetListListBox(int? status, string? keyword);
    }
}
