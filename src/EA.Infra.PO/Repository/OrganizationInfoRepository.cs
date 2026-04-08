using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class OrganizationInfoRepository : IOrganizationInfoRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<OrganizationInfo> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public OrganizationInfoRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<OrganizationInfo>();
        }

        public void Add(OrganizationInfo item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<OrganizationInfo>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<OrganizationInfo> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(OrganizationInfo item)
        {
            DbSet.Remove(item);
        }

        public void Update(OrganizationInfo item)
        {
            DbSet.Update(item);
        }

        public async Task<OrganizationInfo> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<IEnumerable<OrganizationInfo>> Filter(string? keyword, int? status, int pagesize, int pageindex)
        {
            var key = keyword == null ? "" : keyword;
            var query = DbSet.AsQueryable();
            query = query.Where(x => (x.Code.Contains(key) || x.Name.Contains(key)) && (x.Status == status || status == null));
            return await query.OrderBy(x => x.Code).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, int? status)
        {
            var key = keyword == null ? "" : keyword;
            var query = DbSet.AsQueryable();
            query = query.Where(x => (x.Code.Contains(key) || x.Name.Contains(key)) && (x.Status == status || status == null));
            return await query.CountAsync();
        }

        public async Task<IEnumerable<OrganizationInfo>> GetListCbx(int? status)
        {
                return await DbSet.ToListAsync();
        }
        public async Task<IEnumerable<OrganizationInfo>> GetByVendorId(Guid vendorId)
        {
            return await DbSet.Where(a => a.VendorId == vendorId).ToListAsync();
        }
    }
}
