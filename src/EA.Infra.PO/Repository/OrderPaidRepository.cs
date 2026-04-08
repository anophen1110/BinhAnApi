using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class OrderPaidRepository : IOrderPaidRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<OrderPaid> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public OrderPaidRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<OrderPaid>();
        }

        public void Add(OrderPaid item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<OrderPaid> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<OrderPaid>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<OrderPaid> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(OrderPaid item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<OrderPaid> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(OrderPaid item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<OrderPaid> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<OrderPaid>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.OrderId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
    }
}