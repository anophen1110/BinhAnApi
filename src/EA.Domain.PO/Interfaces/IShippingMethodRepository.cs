using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IShippingMethodRepository : IRepository<ShippingMethod>
    {
        Task<ShippingMethod> GetByCode(string code);

        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<(IEnumerable<ShippingMethod>, int)> Filter(string? keyword, IFopRequest request);

        Task<IEnumerable<ShippingMethod>> GetListListBox(int? status, string? keyword);
        void Update(IEnumerable<ShippingMethod> t);
    }
}
