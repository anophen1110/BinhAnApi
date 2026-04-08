using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentPlanRepository : IPaymentPlanRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentPlan> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentPlanRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentPlan>();
        }

        public void Add(PaymentPlan item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<PaymentPlan> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PaymentPlan>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PaymentPlan> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(PaymentPlan item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PaymentPlan> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(PaymentPlan item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PaymentPlan> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<PaymentPlan>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseOrderId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
    }
}