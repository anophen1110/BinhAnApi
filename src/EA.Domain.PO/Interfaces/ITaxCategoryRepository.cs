using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface ITaxCategoryRepository : IRepository<TaxCategory>
    {
        Task<List<TaxCategory>> GetListBox();

    }
}
