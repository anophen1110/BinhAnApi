using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ContractTypeRepository : IContractTypeRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ContractType> DbSet;
        protected readonly DbSet<PurchaseContract> DbSetPurchaseContract;
        public IUnitOfWork UnitOfWork => Db;
        public ContractTypeRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ContractType>();
            DbSetPurchaseContract = Db.Set<PurchaseContract>();
        }

        public void Add(ContractType item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ContractType>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ContractType> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ContractType item)
        {
            DbSet.Remove(item);
        }

        public void Update(ContractType item)
        {
            DbSet.Update(item);
        }

        public async Task<ContractType> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<IEnumerable<ContractType>> Filter(string? keyword, int? status, int pagesize, int pageindex)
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
            return await query.OrderBy(x => x.Code).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, int? status)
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
            return await query.CountAsync();
        }

        public async Task<int> FilterCount(string keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.Select(x => x);
            if (!string.IsNullOrEmpty(keyword))
            {
                query = DbSet.Where(x =>
                       x.Code.Contains(keyword)
                );
            }

            return await query.CountAsync();
        }


        public async Task<IEnumerable<ContractType>> GetListCbx(int? status)
        {
            return await DbSet.Where(x => status == null || x.Status == status).ToListAsync();
        }
        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPurchaseContract.AnyAsync(x => x.ContractTypeId == id))
            {
                return false;
            }
            return true;
        }
    }
}
