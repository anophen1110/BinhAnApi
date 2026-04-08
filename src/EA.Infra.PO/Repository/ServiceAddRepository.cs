using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;

namespace EA.Domain.PO.Interfaces
{
    public class ServiceAddRepository : IServiceAddRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ServiceAdd> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ServiceAddRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ServiceAdd>();
        }

        public void Add(ServiceAdd serviceAdd)
        {
            DbSet.Add(serviceAdd);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ServiceAdd>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ServiceAdd> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(ServiceAdd serviceAdd)
        {
            DbSet.Remove(serviceAdd);
        }

        public void Update(ServiceAdd serviceAdd)
        {
            DbSet.Update(serviceAdd);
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
        public async Task<IEnumerable<ServiceAdd>> Filter(string? keyword, int? status, int pagesize, int pageindex)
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
            return await query.OrderBy(x => x.DisplayOrder).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, int? status)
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
            return await query.CountAsync();
        }

        public async Task<IEnumerable<ServiceAdd>> GetListListBox(string? keyword, int? status)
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
        public void Update(IEnumerable<ServiceAdd> serviceAdds)
        {
            DbSet.UpdateRange(serviceAdds);
        }
    }
}
