using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class AdvanceRequestInvoiceRepository : IAdvanceRequestInvoiceRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceRequestInvoice> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceRequestInvoiceRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<AdvanceRequestInvoice>();
        }

        public void Add(AdvanceRequestInvoice item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<AdvanceRequestInvoice> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<AdvanceRequestInvoice>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<AdvanceRequestInvoice> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }
        public void Remove(AdvanceRequestInvoice item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<AdvanceRequestInvoice> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(AdvanceRequestInvoice item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<AdvanceRequestInvoice> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<AdvanceRequestInvoice>> GetById(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id)).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestInvoice>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.AdvanceRequestId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<(IEnumerable<AdvanceRequestInvoice>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                x.AdvanceRequestCode.Contains(keyword) ||
                x.InvoiceNumber.Contains(keyword) ||
                EF.Functions.Like(x.VoucherTypeName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.Include(x => x.AdvanceRequest).OrderBy(x => x.SortOrder).ToListAsync(), totalCount);
        }

    }
}