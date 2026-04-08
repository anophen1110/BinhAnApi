using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class GroupVendorRepository : IGroupVendorRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<GroupVendor> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public GroupVendorRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<GroupVendor>();
        }

        public void Add(GroupVendor item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<GroupVendor>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<GroupVendor> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(GroupVendor item)
        {
            DbSet.Remove(item);
        }

        public void Update(GroupVendor item)
        {
            DbSet.Update(item);
        }

        public async Task<GroupVendor> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<IEnumerable<GroupVendor>> Filter(string? keyword, int? status, int pagesize, int pageindex)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%")|| EF.Functions.Like(x.Description, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.OrderBy(x => x.Name).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, int? status)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.CountAsync();
        }
        public async Task<IEnumerable<GroupVendor>> GetListCbx(int? status)
        {
                return await DbSet.ToListAsync();
        } 
        public bool CheckUsing(Guid id)
        {
            return !(Db.Vendor.Any(x => x.GroupVendorId.Equals(id)));
        }
    }
}
