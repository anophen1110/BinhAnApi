using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class DeliveryMethodRepository : IDeliveryMethodRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<DeliveryMethod> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public DeliveryMethodRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<DeliveryMethod>();
        }

        public void Add(DeliveryMethod groupCategory)
        {
            DbSet.Add(groupCategory);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<DeliveryMethod>> GetAll()
        {
            return await DbSet.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<DeliveryMethod> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(DeliveryMethod groupCategory)
        {
            DbSet.Remove(groupCategory);
        }

        public void Update(DeliveryMethod groupCategory)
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
        public async Task<(IEnumerable<DeliveryMethod>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {

                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<int> FilterCount(string? keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {

                query = query.Where(x => x.Code.Contains(keyword) || x.Name.Contains(keyword));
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

        public async Task<IEnumerable<DeliveryMethod>> GetListListBox(int? status, string? keyword)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {

                query = query.Where(x => x.Code.Contains(keyword)  || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.OrderBy(x => x.Name).ToListAsync();
        }
        public void Update(IEnumerable<DeliveryMethod> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<DeliveryMethod> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
    }
}
