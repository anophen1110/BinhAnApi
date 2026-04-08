using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface ITermsRepository : IRepository<Terms>
    {
        Task<Terms> GetByCode(string code);
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<(IEnumerable<Terms>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Terms>> GetListListBox(int? status, string? keyword);
        Task<bool> IsNotBeingUsed(Guid id);
        void Update(IEnumerable<Terms> t);
    }
}
