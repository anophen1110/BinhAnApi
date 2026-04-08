using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseTypeRepository : IPurchaseTypeRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseType> DbSet;
        protected readonly DbSet<PurchaseOrder> DbSetPurchaseOrders;
        protected readonly DbSet<PurchaseRequest> DbSetPurchaseRequests;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseTypeRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseType>();
            DbSetPurchaseOrders = Db.Set<PurchaseOrder>();
            DbSetPurchaseRequests = Db.Set<PurchaseRequest>();
        }

        public void Add(PurchaseType groupCategory)
        {
            DbSet.Add(groupCategory);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseType>> GetAll()
        {
            return await DbSet.OrderBy(x => x.DisplayOrder).ToListAsync();
        }

        public async Task<PurchaseType> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<PurchaseType> GetByCode(string? code)
        {
            return await DbSet.Where(x => x.Code == code).FirstOrDefaultAsync();
        }

        public void Remove(PurchaseType groupCategory)
        {
            DbSet.Remove(groupCategory);
        }

        public void Update(PurchaseType groupCategory)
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
        public async Task<IEnumerable<PurchaseType>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex)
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
            return await query.OrderBy(x => x.DisplayOrder).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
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

        public async Task<IEnumerable<PurchaseType>> GetListListBox(int? status, string? keyword)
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
            return await query.OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        public void Update(IEnumerable<PurchaseType> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPurchaseOrders.AnyAsync(x => x.PurchaseTypeId == id))
            {
                return false;
            }
            if (await DbSetPurchaseRequests.AnyAsync(x => x.PurchaseTypeId == id))
            {
                return false;
            }
            return true;
        }
    }
}
