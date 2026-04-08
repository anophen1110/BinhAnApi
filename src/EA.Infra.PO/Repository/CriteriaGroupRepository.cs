using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Infra.PO.Repository
{
    public class CriteriaGroupRepository : ICriteriaGroupRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<CriteriaGroup> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public CriteriaGroupRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<CriteriaGroup>();
        }

        public void Add(CriteriaGroup t)
        {
            DbSet.Add(t);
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

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<CriteriaGroup>, int)> Filter(string keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<CriteriaGroup>> Filter(string keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == (int)item.Value);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<CriteriaGroup>> GetAll()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<CriteriaGroup> GetById(Guid id)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Remove(CriteriaGroup t)
        {
            DbSet.Remove(t);
        }

        public void Update(CriteriaGroup t)
        {
            DbSet.Update(t);
        }

        public void Add(IEnumerable<CriteriaGroup> t)
        {
            DbSet.AddRange(t);
        }

        public void Update(IEnumerable<CriteriaGroup> t)
        {
            DbSet.UpdateRange(t);
        }

        public async Task<IEnumerable<CriteriaGroup>> Filter(IEnumerable<Guid> ids)
        {
            return await DbSet.Where(x => ids.Contains(x.Id)).ToListAsync();
        }

        public void Remove(IEnumerable<CriteriaGroup> t)
        {
            DbSet.RemoveRange(t);
        }

        public async Task<IEnumerable<CriteriaGroup>> Filter(Guid? id)
        {
            return await DbSet.Where(x => x.Id == id).OrderBy(x => x.SortOrder).ToListAsync();
        }

        public void UpdateField(IEnumerable<CriteriaGroup> t)
        {
            foreach(var x in t)
            {
                Db.Entry(x).Property(x => x.SortOrder).IsModified = true;
            }
        }
    }
}
