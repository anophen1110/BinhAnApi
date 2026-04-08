using EA.NetDevPack.Filter;
using EA.NetDevPack.Order;
using EA.NetDevPack.Page;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.NetDevPack.Queries
{
    public interface IFopRequest : IFilterRequest, IOrderRequest, IPageRequest
    {

    }
}
