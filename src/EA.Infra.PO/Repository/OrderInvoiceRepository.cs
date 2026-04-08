using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class OrderInvoiceRepository : IOrderInvoiceRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<OrderInvoice> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public OrderInvoiceRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<OrderInvoice>();
        }

        public void Add(OrderInvoice item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<OrderInvoice> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<OrderInvoice>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<OrderInvoice> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(OrderInvoice item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<OrderInvoice> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(OrderInvoice item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<OrderInvoice> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<OrderInvoice>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.OrderId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
    }
}