using EA.NetDevPack.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.NetDevPack.Strategies
{
    public interface IFilterDataTypeStrategy
    {
        string ConvertFilterToText(IFilter filter);
    }
}
