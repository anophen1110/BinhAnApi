using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseRequestRepository : IPurchaseRequestRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseRequest> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseRequestRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseRequest>();
        }

        public void Add(PurchaseRequest item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseRequest>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseRequest> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<PurchaseRequest> GetByIdQuery(Guid id)
        {
            var query = DbSet.Where(x => x.Id == id);
            return await query.Include(x => x.PurchaseRequestMappingOrders).ThenInclude(x => x.PurchaseOrder).FirstOrDefaultAsync();
        }

        public void Remove(PurchaseRequest item)
        {
            DbSet.Remove(item);
        }

        public void Update(PurchaseRequest item)
        {
            DbSet.Update(item);
        }

        public async Task<PurchaseRequest> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }

        public async Task<(IEnumerable<PurchaseRequest>, int)> Filter(string? keyword, bool? isPurchaseDone, Guid? accountId, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) ||
                EF.Functions.Like(x.Proposal, $"%{keyword}%") ||
                EF.Functions.Like(x.RequestByName, $"%{keyword}%") ||
                EF.Functions.Like(x.PurchaseType, $"%{keyword}%"));
            }
            if (isPurchaseDone == true)
            {
                query = query.Include(x => x.PurchaseRequestDetails).Include(x => x.PurchaseRequestMappingOrders);
                query = query.Where(x => (x.PurchaseRequestDetails.Sum(y => y.QuantityApproved) ?? 0) > (x.PurchaseRequestMappingOrders == null ? 0 : x.PurchaseRequestMappingOrders.Sum(y => y.QuantityPurchase)));
            }
            if (accountId != null)
            {
                query = query.Where(x => x.RequestBy.Equals(accountId));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<PurchaseRequest>> GetListCbx(int? status)
        {
            return await DbSet.Where(x => status == null || x.Status == status).ToListAsync();
        }

        public async Task<IEnumerable<PurchaseRequest>> GetByIds(List<Guid> ids)
        {
            return await DbSet.Where(x => ids.Contains(x.Id)).ToListAsync();
        }
    }
}
