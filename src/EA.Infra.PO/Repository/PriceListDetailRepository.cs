using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Dynamic.Core;

namespace EA.Domain.PO.Interfaces
{
    public class PriceListDetailRepository : IPriceListDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PriceListDetail> DbSet;
        protected readonly DbSet<PriceList> DbSetParent;
        public IUnitOfWork UnitOfWork => Db;
        public PriceListDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PriceListDetail>();
            DbSetParent = Db.Set<PriceList>();
        }

        public void Add(PriceListDetail item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PriceListDetail>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PriceListDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(PriceListDetail item)
        {
            DbSet.Remove(item);
        }

        public void Update(PriceListDetail item)
        {
            DbSet.Update(item);
        }
        public async Task<IEnumerable<PriceListDetail>> GetByPriceListId(Guid id)
        {
            return await DbSet.Where(x => x.PriceListId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }      
        public async Task<IEnumerable<PriceListDetail>> GetByItemId(Guid id)
        {
            var query = DbSet.Include(a => a.PriceList).Where(x => x.ProductId == id && x.PriceList.Status == 1 && (x.PriceList.EndDate == null || x.PriceList.EndDate >= DateTime.Now));
            query = query
                .OrderByDescending(x => x.PriceList.StartDate)
                .ThenBy(x => x.PriceList.Name)
                .ThenBy(x => x.FixPrice)
                .ThenByDescending(x => x.QuantityMin);
            return await query.ToListAsync();
        }

        public void Remove(IEnumerable<PriceListDetail> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(IEnumerable<PriceListDetail> t)
        {
            DbSet.UpdateRange(t);
        }
        public void Add(IEnumerable<PriceListDetail> t)
        {
            DbSet.AddRange(t);
        }

    }
}
