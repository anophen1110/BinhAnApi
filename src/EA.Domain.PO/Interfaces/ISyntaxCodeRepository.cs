using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Interfaces
{
    public interface ISyntaxCodeRepository
    {
        Task<string> GetCode(string syntax,int use);
        Task<int> UseCode(string syntax, string code);
        Task<Guid> GetOrganization();
    }
}
