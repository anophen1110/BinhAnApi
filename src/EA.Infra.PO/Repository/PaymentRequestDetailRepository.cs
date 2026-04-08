using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentRequestDetailRepository : IPaymentRequestDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentRequestDetail> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentRequestDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentRequestDetail>();
        }

        public void Add(PaymentRequestDetail item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<PaymentRequestDetail> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PaymentRequestDetail>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PaymentRequestDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(PaymentRequestDetail item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PaymentRequestDetail> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(PaymentRequestDetail item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PaymentRequestDetail> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<PaymentRequestDetail>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PaymentRequestId == id || x.PurchaseOrderId == id).ToListAsync();
        }

        public async Task<IEnumerable<PaymentRequestDetail>> GetByOrderId(List<Guid>? listid)
        {
            if (listid == null)
            {
                return null;
            }
            return await DbSet.Where(x => listid.Contains((Guid)x.PurchaseOrderId)).Include(x => x.PaymentRequest).ToListAsync();
        }
        public async Task<(IEnumerable<PaymentRequestDetail>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.PurchaseOrderCode.Contains(keyword) ||
                EF.Functions.Like(x.CurrencyCode, $"%{keyword}%") ||
                EF.Functions.Like(x.Note, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.Include(x => x.PaymentRequest).OrderBy(x => x.DisplayOrder).ToListAsync(), totalCount);
        }
    }
}