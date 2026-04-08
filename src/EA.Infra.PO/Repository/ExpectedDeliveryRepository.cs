using Consul.Filtering;
using EA.Domain.PO.Interfaces;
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

namespace EA.Infra.PO.Repository
{
    public class ExpectedDeliveryRepository : IExpectedDeliveryRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ExpectedDelivery> DbSet;
        protected readonly DbSet<PurchaseProduct> DbSetPP;
        public IUnitOfWork UnitOfWork => Db;
        public ExpectedDeliveryRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ExpectedDelivery>();
            DbSetPP = Db.Set<PurchaseProduct>();
        }

        public void Add(ExpectedDelivery item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<ExpectedDelivery> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }
        public async Task<IEnumerable<ExpectedDelivery>> GetAll()
        {
            return await DbSet.ToListAsync();
        }
        public async Task<IEnumerable<ExpectedDelivery>> GetByPurchaseProductId(Guid id)
        {
            return await DbSet.Where(x=> x.PurchaseProductId == id).ToListAsync();
        }
        public async Task<IEnumerable<ExpectedDelivery>> GetByPurchaseProductId(List<Guid> listId)
        {
            return await DbSet.Where(x=> listId.Contains(x.PurchaseProductId)).ToListAsync();
        }
        public async Task<IEnumerable<ExpectedDelivery>> GetByPurchaseOrderId(Guid id)
        {
            var query = DbSetPP.Where(x => x.PurchaseOrderId == id).Include(x => x.ExpectedDelivery).AsQueryable();
            return await query.SelectMany(x => x.ExpectedDelivery).ToListAsync();
        }
        public async Task<ExpectedDelivery> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(ExpectedDelivery item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ExpectedDelivery> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(ExpectedDelivery item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ExpectedDelivery> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<ExpectedDelivery>, int)> Filter(IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
    }
}
