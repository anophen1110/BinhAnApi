using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Domain.PO.Interfaces
{
    public class CatalogRepository : ICatalogRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Catalog> DbSet;
        protected readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public IUnitOfWork UnitOfWork => Db;
        public CatalogRepository(SqlCoreContext context, ISyntaxCodeRepository syntaxCodeRepository)
        {
            Db = context;
            DbSet = Db.Set<Catalog>();
            _syntaxCodeRepository = syntaxCodeRepository;
        }

        public void Add(Catalog Pallet)
        {
            DbSet.Add(Pallet);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Catalog>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Catalog> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(Catalog Pallet)
        {
            DbSet.Remove(Pallet);
        }

        public void Update(Catalog Pallet)
        {
            DbSet.Update(Pallet);
        }
        public async Task<(IEnumerable<Catalog>, int)> Filter(string? keyword, int? type, int? status, IFopRequest request)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Where(x => (x.Type == type || type == null) && (x.Status == status || status == null) && (x.OrganizationId == organizationId)).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") || EF.Functions.Like(x.Description, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<Catalog> GetByCode(string? code)
        {
            return await DbSet.Where(x => x.Code == code).FirstOrDefaultAsync();
        }
        public async Task<Catalog> GetByCodeAndType(string? code, int? type, Guid? organizationId)
        {
            return await DbSet.Where(x => x.Code == code && x.Type == type && x.OrganizationId == organizationId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Catalog>> GetListCbx(int? status, int? type)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId && (status == null || x.Status == status) && (type == null || x.Type == type)).ToListAsync();

        }
    }
}
