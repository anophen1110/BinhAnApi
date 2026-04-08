using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class AdvanceRequestDetailRepository : IAdvanceRequestDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceRequestDetail> DbSet;
        protected readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceRequestDetailRepository(SqlCoreContext context,ISyntaxCodeRepository syntaxCodeRepository)
        {
            Db = context;
            DbSet = Db.Set<AdvanceRequestDetail>();
            _syntaxCodeRepository = syntaxCodeRepository;
        }

        public void Add(AdvanceRequestDetail item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<AdvanceRequestDetail> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<AdvanceRequestDetail>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<AdvanceRequestDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(AdvanceRequestDetail item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<AdvanceRequestDetail> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(AdvanceRequestDetail item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<AdvanceRequestDetail> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetById(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id)).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetByListId(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id) && x.TypeDetail != 2).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.AdvanceRequestId == id || x.PurchaseOrderId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetByListParentId(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.AdvanceRequestId) && x.TypeDetail != 2).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetByParentId(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.AdvanceRequestId)).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetByOrderId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseOrderId == id).Include(x => x.AdvanceRequest).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDetail>> GetByOrderId(List<Guid>? listid)
        {
            if (listid == null)
            {
                return null;
            }
            return await DbSet.Where(x => listid.Contains((Guid)x.PurchaseOrderId)).Include(x => x.AdvanceRequest).ToListAsync();
        }

        public async Task<(IEnumerable<AdvanceRequestDetail>, int)> Filter(string? keyword, int? status, IFopRequest request)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Include(x => x.AdvanceRequest).Where(x => x.AdvanceRequest.OrganizationId == organizationId).AsQueryable();
            if (status is not null)
            {
                query = query.Where(x=>x.Status== status);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.PurchaseOrderCode.Contains(keyword) ||
                EF.Functions.Like(x.CurrencyCode, $"%{keyword}%") ||
                EF.Functions.Like(x.Note, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderBy(x => x.SortOrder).ToListAsync(), totalCount);
        }

    }
}