using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IOrderMappingContractRepository : IRepository<OrderMappingContract>
    {
        Task<IEnumerable<OrderMappingContract>> GetListById(Guid Id, int? type);
        void Add(IEnumerable<OrderMappingContract> t);
        void Update(IEnumerable<OrderMappingContract> t);
        void Remove(IEnumerable<OrderMappingContract> t);
    }
}
