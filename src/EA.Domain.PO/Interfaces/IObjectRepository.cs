using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;
using Object = EA.Domain.PO.Models.Object;

namespace EA.Domain.PO.Interfaces
{
    public interface IObjectRepository : IRepository<Object>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<Boolean> CheckShortNameExist(string? code, Guid? id, Guid? organizationId);
        Task<Boolean> CheckTaxCodeExist(string? taxCode, Guid? id);
        Task<Boolean> CheckFaxExist(string? fax, Guid? id);
        Task<Boolean> CheckAccountIdExist(Guid? accountId, Guid? id);
        Task<(IEnumerable<Object>, int)> Filter(string? keyword, Dictionary<string, object> parameters, IFopRequest request);
        Task<IEnumerable<Object>> GetListCbx(int? status);
        Task<Object> GetByAccountId(Guid? accountId);
        Task<bool> IsNotBeingUsed(Guid id);
        Task<Object> GetByCode(string code);
        void Add(IEnumerable<Object> t);
    }
}
