using EA.Domain.po.Interfaces;
using EA.Domain.po.Models;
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
    public class PurchaseRecommendRepository: IPurchaseRecommendRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseRecommend> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseRecommendRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseRecommend>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<PurchaseRecommend>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                //query = query.Where(x => x.CreatedByName.Contains(keyword) || EF.Functions.Like(x.CreatedByName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }


        public async Task<IEnumerable<PurchaseRecommend>> GetAll()
        {
            return await DbSet
            //.OrderBy(x => x.SortOrder)
            .ToListAsync();
        }

        public void Add(PurchaseRecommend t)
        {
            DbSet.Add(t);
        }

        public void Update(PurchaseRecommend t)
        {
            DbSet.Update(t);
        }

        public void Remove(PurchaseRecommend t)
        {
            DbSet.Remove(t);
        }

        public async Task<PurchaseRecommend> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }
    }
}
