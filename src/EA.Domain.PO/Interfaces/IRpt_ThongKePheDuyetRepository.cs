using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_ThongKePheDuyetRepository : IRepository<Rpt_ThongKePheDuyet>
    {
        Task<(IEnumerable<Rpt_ThongKePheDuyet>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_ThongKePheDuyet>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_ThongKePheDuyet> t);
        void Update(IEnumerable<Rpt_ThongKePheDuyet> t);
        void Remove(IEnumerable<Rpt_ThongKePheDuyet> t);
    }
}
