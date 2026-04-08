using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Infra.PO.Repository
{
    public class BankRepository : IBankRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Bank> DbSet;
        protected readonly DbSet<VendorBank> DbSetVendorBank;
        public IUnitOfWork UnitOfWork => Db;
        public BankRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Bank>();
            DbSetVendorBank = Db.Set<VendorBank>();
        }

        public void Add(Bank t)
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

        public async Task<(IEnumerable<Bank>, int)> Filter(string keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || 
                EF.Functions.Like(x.Name, $"%{keyword}%") || 
                x.EnglishName.Contains(keyword));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<Bank>> Filter(string keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") || EF.Functions.Like(x.EnglishName, $"%{keyword}%") || x.ShortName.Contains(keyword));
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

        public async Task<IEnumerable<Bank>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Bank> GetById(Guid id)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Remove(Bank t)
        {
            DbSet.Remove(t);
        }

        public void Update(Bank t)
        {
            DbSet.Update(t);
        }
    }

}
