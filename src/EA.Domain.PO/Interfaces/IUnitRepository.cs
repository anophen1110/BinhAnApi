using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Interfaces
{
    public interface IUnitRepository 
    {
        Task<List<Unit>> GetUnitPaging(int pageNumber, int pageSize, string order, string filter);

    }
}
