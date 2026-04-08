using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IAdvanceRequestRepository : IRepository<AdvanceRequest>
    {
        Task<AdvanceRequest> GetByCode(string code);
        Task<(IEnumerable<AdvanceRequest>, int)> Filter(string? keyword, int? paymentStatus, Guid? accountId, IFopRequest request);
        Task<IEnumerable<AdvanceRequest>> GetListCbx(int? status);
        Task<IEnumerable<AdvanceRequest>> GetByVendor(string code);
        Task<IEnumerable<AdvanceRequest>> GetById(List<Guid> listId);
        void Update(IEnumerable<AdvanceRequest> t);
        void Remove(IEnumerable<AdvanceRequest> t);

        Task<IEnumerable<AdvanceRequest>> Filter(Guid? organizationId, int? status, int? type, Guid? employeeId, string? currency);
        Task<IEnumerable<AdvanceRequest>> Filter(Dictionary<string, object> filter);
    }
}
