using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentTermDetailRepository : IPaymentTermDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentTermDetail> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentTermDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentTermDetail>();
        }

        public void Add(PaymentTermDetail item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }
        public async Task<PaymentTermDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public async Task<IEnumerable<PaymentTermDetail>> GetAll()
        {
            return await DbSet.ToListAsync();
        }
        public async Task<IEnumerable<PaymentTermDetail>> GetAll(Guid id)
        {
            return await DbSet.Where(x => x.PaymentTermId == id).ToListAsync();
        }
        public void Remove(PaymentTermDetail item)
        {
            DbSet.Remove(item);
        }

        public void Update(PaymentTermDetail item)
        {
            DbSet.Update(item);
        }
        public async Task<IEnumerable<PaymentTermDetail>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PaymentTermId == id).ToListAsync();
        }
        public void Add(IEnumerable<PaymentTermDetail> list)
        {
            DbSet.AddRange(list);
        }
        public void Update(IEnumerable<PaymentTermDetail> list)
        {
            DbSet.UpdateRange(list);
        }
        public void Remove(IEnumerable<PaymentTermDetail> list)
        {
            DbSet.RemoveRange(list);
        }
    }
}