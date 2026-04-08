using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IAdvanceRequestInvoiceRepository : IRepository<AdvanceRequestInvoice>
    {
        Task<IEnumerable<AdvanceRequestInvoice>> GetByParentId(Guid id);
        Task<(IEnumerable<AdvanceRequestInvoice>, int)> Filter(string? keyword, IFopRequest request);
        void Update(IEnumerable<AdvanceRequestInvoice> t);
        void Add(IEnumerable<AdvanceRequestInvoice> t);
        void Remove(IEnumerable<AdvanceRequestInvoice> t);
        Task<IEnumerable<AdvanceRequestInvoice>> GetById(List<Guid> listId);
    }
}
