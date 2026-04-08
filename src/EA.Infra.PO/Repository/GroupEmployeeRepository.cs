using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Domain.PO.Interfaces
{
    public class GroupEmployeeRepository : IGroupEmployeeRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<GroupEmployee> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public GroupEmployeeRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<GroupEmployee>();
        }

        public void Add(GroupEmployee GroupEmployee)
        {
            DbSet.Add(GroupEmployee);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<GroupEmployee>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<GroupEmployee> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(GroupEmployee GroupEmployee)
        {
            DbSet.Remove(GroupEmployee);
        }

        public void Update(GroupEmployee GroupEmployee)
        {
            DbSet.Update(GroupEmployee);
        }

        public async Task<GroupEmployee> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));
        }
        public async Task<(IEnumerable<GroupEmployee>, int)> Filter(string? keyword, int? status, IFopRequest request)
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
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.Include(x => x.GroupEmployeeMappings).ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<GroupEmployee>> GetByListId(List<Guid>? listId)
        {
            if (listId == null || !listId.Any())
            {
                return Enumerable.Empty<GroupEmployee>();
            }
            var query = DbSet.AsQueryable();
            query = query.Where(x => listId.Contains(x.Id));
            return await query.Include(x => x.GroupEmployeeMappings).ToListAsync();
        }

        public async Task<IEnumerable<GroupEmployee>> GetListCbx(int? status)
        {
            return await DbSet.Where(x => status == null || x.Status == status).ToListAsync();
        }
    }
}
