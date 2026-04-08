using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseTypeRepository : IRepository<PurchaseType>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<IEnumerable<PurchaseType>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, Dictionary<string, object> filter);
        Task<IEnumerable<PurchaseType>> GetListListBox(int? status, string? keyword);
        void Update(IEnumerable<PurchaseType> t);
        Task<bool> IsNotBeingUsed(Guid id);
        Task<PurchaseType> GetByCode(string? code);
    }
}
