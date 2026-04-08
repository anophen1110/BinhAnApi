using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Infra.PO.Repository
{
    public class TargetSetupRepository : ITargetSetupRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<TargetSetup> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public TargetSetupRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<TargetSetup>();
        }

        public void Add(TargetSetup t)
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

        public async Task<(IEnumerable<TargetSetup>, int)> Filter(string keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<TargetSetup>> Filter(string keyword, Dictionary<string, object> filter)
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

        public async Task<IEnumerable<TargetSetup>> GetAll()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<TargetSetup> GetById(Guid id)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id == id || x.ParentId == id);
        }

        public void Remove(TargetSetup t)
        {
            DbSet.Remove(t);
        }

        public void Update(TargetSetup t)
        {
            DbSet.Update(t);
        }

        public void Add(IEnumerable<TargetSetup> t)
        {
            DbSet.AddRange(t);
        }

        public void Update(IEnumerable<TargetSetup> t)
        {
            DbSet.UpdateRange(t);
        }

        public async Task<IEnumerable<TargetSetup>> Filter(IEnumerable<Guid> ids)
        {
            return await DbSet.Where(x => ids.Contains(x.Id) || (x.ParentId.HasValue && ids.Contains(x.ParentId.Value))).ToListAsync();
        }

        public void Remove(IEnumerable<TargetSetup> t)
        {
            DbSet.RemoveRange(t);
        }

        public async Task<IEnumerable<TargetSetup>> Filter(Guid? id)
        {
            return await DbSet.Where(x => x.ParentId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }

        public void UpdateField(IEnumerable<TargetSetup> t)
        {
            foreach(var x in t)
            {
                Db.Entry(x).Property(x => x.SortOrder).IsModified = true;
            }
        }

        public async Task<bool> CheckUsedYet(Guid id)
        {
            return await DbSet.AnyAsync(x => x.CriteriaGroupId == id);
        }
    }
}
