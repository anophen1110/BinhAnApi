using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class CountryRepository : ICountryRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Country> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public CountryRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Country>();
        }

        public void Add(Country country)
        {
            DbSet.Add(country);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Country>> Filter(string? keyword, int? status, int pagesize, int pageindex)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                if (status == null)
                    return await DbSet.Select(x => x).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                else
                {
                    return await DbSet.Where(x => x.Status == status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                }
            }
            else
            {
                if (status == null)
                    return await DbSet.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                             EF.Functions.Like(x.ShortName, $"%{keyword}%") || EF.Functions.Like(x.LocalName, $"%{keyword}%")
                                              ).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                else
                {
                    return await DbSet.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                             EF.Functions.Like(x.ShortName, $"%{keyword}%") || EF.Functions.Like(x.LocalName, $"%{keyword}%") &&
                                                   x.Status == status
                                                   ).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                }
            }
        }

        public async Task<int> FilterCount(string? keyword, int? status)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                if (status == null)
                    return await DbSet.Select(x => x).CountAsync();
                else
                {
                    return await DbSet.Where(x => x.Status == status).CountAsync();
                }
            }
            else
            {
                if (status == null)
                    return await DbSet.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                              x.ShortName.Contains(keyword) || x.LocalName.Contains(keyword)
                                              ).CountAsync();
                else
                {
                    return await DbSet.Where(x => (x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                   x.ShortName.Contains(keyword) || x.LocalName.Contains(keyword)) &&
                                                   x.Status == status
                                                   ).CountAsync();
                }
            }
        }

        public async Task<IEnumerable<Country>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Country> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(Country country)
        {
            DbSet.Remove(country);
        }

        public void Update(Country country)
        {
            DbSet.Update(country);
        }

        public async Task<IEnumerable<Country>> GetAllHaveActive()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<Country> GetByCode(string? key)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code == key);
        }
    }
}
