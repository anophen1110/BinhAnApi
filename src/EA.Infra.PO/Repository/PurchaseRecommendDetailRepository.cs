using EA.Domain.po.Interfaces;
using EA.Domain.po.Models;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.po.Repository
{
    public class PurchaseRecommendDetailRepository : IPurchaseRecommendDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseRecommendDetail> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseRecommendDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseRecommendDetail>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<PurchaseRecommendDetail>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                //query = query.Where(x => x.CreatedByName.Contains(keyword) || EF.Functions.Like(x.CreatedByName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<PurchaseRecommendDetail>> GetByPurchaseRecommendId(Guid id)
        {
            return await DbSet.Include(x=>x.PurchaseRequestDetail).Where(x => x.PurchaseRecommendId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }

        public async Task<IEnumerable<PurchaseRecommendDetail>> GetAll()
        {
            return await DbSet
            //.OrderBy(x => x.SortOrder)
            .ToListAsync();
        }

        public async Task<int> CountRecord(List<Guid> guids)
        {
            if (guids.Count() == 0) return 0;

            var query = DbSet.AsQueryable().Where(x => x.PurchaseRequestDetailId != null && guids.Contains((Guid)x.PurchaseRequestDetailId)).Count();
            return query;
        }
        public void Add(PurchaseRecommendDetail t)
        {
            DbSet.Add(t);
        }

        public void Update(PurchaseRecommendDetail t)
        {
            DbSet.Update(t);
        }

        public void Remove(PurchaseRecommendDetail t)
        {
            DbSet.Remove(t);
        }

        public async Task<PurchaseRecommendDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }


        public void Remove(IEnumerable<PurchaseRecommendDetail> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(IEnumerable<PurchaseRecommendDetail> t)
        {
            DbSet.UpdateRange(t);
        }
        public void Add(IEnumerable<PurchaseRecommendDetail> t)
        {
            DbSet.AddRange(t);
        }
    }
}
