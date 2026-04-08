using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Infra.PO.Repository
{
    public class SupplierReviewsDetailRepository : ISupplierReviewsDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<SupplierReviewsDetail> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public SupplierReviewsDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<SupplierReviewsDetail>();
        }

        public void Add(SupplierReviewsDetail t)
        {
            DbSet.Add(t);
        }

       
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<SupplierReviewsDetail>, int)> Filter(string keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<SupplierReviewsDetail>> Filter(string keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<SupplierReviewsDetail>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<SupplierReviewsDetail> GetById(Guid id)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Remove(SupplierReviewsDetail t)
        {
            DbSet.Remove(t);
        }

        public void Update(SupplierReviewsDetail t)
        {
            DbSet.Update(t);
        }

        public void Add(IEnumerable<SupplierReviewsDetail> t)
        {
            DbSet.AddRange(t);
        }

        public void Update(IEnumerable<SupplierReviewsDetail> t)
        {
            DbSet.UpdateRange(t);
        }

        public async Task<IEnumerable<SupplierReviewsDetail>> Filter(IEnumerable<Guid> ids)
        {
            return await DbSet.Where(x => ids.Contains(x.Id)).ToListAsync();
        }

        public void Remove(IEnumerable<SupplierReviewsDetail> t)
        {
            DbSet.RemoveRange(t);
        }

        public async Task<IEnumerable<SupplierReviewsDetail>> Filter(Guid? id)
        {
            return await DbSet.Where(x => x.Id == id).ToListAsync();
        }

        public void UpdateField(IEnumerable<SupplierReviewsDetail> t)
        {
            foreach(var x in t)
            {
                Db.Entry(x).Property(x => x.Name).IsModified = true;
            }
        }

        public async Task<IEnumerable<SupplierReviewsDetail>> GetByTargetSetupIds(IEnumerable<Guid> ids)
        {
            if (ids == null || !ids.Any())
            {
                return Enumerable.Empty<SupplierReviewsDetail>();
            }

            return await DbSet.Where(x => ids.Select(id => (Guid?)id).Contains(x.TargetSetupId)).ToListAsync();
        }
    }
}
