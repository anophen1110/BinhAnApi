using EA.NetDevPack.Filter;
using EA.NetDevPack.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.NetDevPack.Queries
{
    public class FopRequest : IFopRequest
    {
        public IEnumerable<IFilterList> FilterList { get; set; }

        public string OrderBy { get; set; }
        public List<string> ListOrderBy { get; set; }

        public OrderDirection Direction { get; set; }
        public List<OrderDirection> ListDirection { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }
    }
}
