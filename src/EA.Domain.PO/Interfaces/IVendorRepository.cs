using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IVendorRepository : IRepository<Vendor>
    {
        Task<Vendor> GetByCode(string code);
        Task<Vendor> GetByTaxCode(string TaxCode);
        Task<Vendor> GetByFax(string Fax);
        Task<(IEnumerable<Vendor>, int)> Filter(string? keyword, IFopRequest request);
        Task<(IEnumerable<Vendor>, IEnumerable<Employee>, int)> Filter(string? keyword, IFopRequest fopEmp, IFopRequest fopVendor);
        Task<IEnumerable<Vendor>> GetListCbx(int? status);
        void Add(IEnumerable<Vendor> t);
    }
}
