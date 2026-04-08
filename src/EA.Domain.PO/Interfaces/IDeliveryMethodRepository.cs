using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IDeliveryMethodRepository : IRepository<DeliveryMethod>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<DeliveryMethod> GetByCode(string code);
        Task<(IEnumerable<DeliveryMethod>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<DeliveryMethod>> GetListListBox(int? status, string? keyword);
        void Update(IEnumerable<DeliveryMethod> t);
    }
}
