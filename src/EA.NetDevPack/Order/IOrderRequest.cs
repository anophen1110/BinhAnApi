using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.NetDevPack.Order
{
    public interface IOrderRequest
    {
        string OrderBy { get; }
        List<string> ListOrderBy { get; set; }
        OrderDirection Direction { get; }
        List<OrderDirection> ListDirection { get; set; }
    }
}
