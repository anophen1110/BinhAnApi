using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class TermsRepository : ITermsRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Terms> DbSet;
        protected readonly DbSet<PurchaseContract> DbSetPurchaseContract;
        public IUnitOfWork UnitOfWork => Db;
        public TermsRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Terms>();
            DbSetPurchaseContract = Db.Set<PurchaseContract>();
        }

        public void Add(Terms groupCategory)
        {
            DbSet.Add(groupCategory);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Terms>> GetAll()
        {
            return await DbSet.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<Terms> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(Terms groupCategory)
        {
            DbSet.Remove(groupCategory);
        }

        public void Update(Terms groupCategory)
        {
            DbSet.Update(groupCategory);
        }

        public async Task<bool> CheckExist(string? code, Guid? id)
        {
            if (id == null)
            {
                if (String.IsNullOrEmpty(code))
                {
                    return false;
                }
                return await DbSet.AnyAsync(x => x.Code.Equals(code));
            }
            return await DbSet.AnyAsync(x => x.Code.Equals(code) && x.Id != id);
        }
        public async Task<bool> CheckExistById(Guid id)
        {
            return await DbSet.AnyAsync(x => x.Id == id);
        }
        public async Task<(IEnumerable<Terms>, int)> Filter(string? keyword, IFopRequest fopRequest)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            var (filtered, count) = query.ApplyFop(fopRequest);
            return (await filtered.ToListAsync(), count);
        }
        public async Task<IEnumerable<Terms>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == Convert.ToInt32(item.Value));
                }
            }
            return await query.OrderBy(x => x.Name).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == Convert.ToInt32(item.Value));
                }
            }
            return await query.CountAsync();
        }

        public async Task<IEnumerable<Terms>> GetListListBox(int? status, string? keyword)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.OrderBy(x => x.Name).ToListAsync();
        }
        public void Update(IEnumerable<Terms> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<Terms> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }

        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPurchaseContract.AnyAsync(x => x.ContractTermId == id))
            {
                return false;
            }
            return true;
        }
    }
}
