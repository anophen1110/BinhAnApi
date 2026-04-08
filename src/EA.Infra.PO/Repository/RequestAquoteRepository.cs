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
    public class RequestAquoteRepository : IRequestAquoteRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RequestAquote> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RequestAquoteRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RequestAquote>();
        }

        public void Add(RequestAquote item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RequestAquote>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RequestAquote> GetById(Guid id)
        {
            return await DbSet.Where(x => x.Id == id).Include(x => x.RequestAquoteProducts).FirstOrDefaultAsync();

        }

        public void Remove(RequestAquote item)
        {
            DbSet.Remove(item);
        }

        public void Update(RequestAquote item)
        {
            DbSet.Update(item);
        }

        public async Task<RequestAquote> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<(IEnumerable<RequestAquote>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword));
                //||
                //EF.Functions.Like(x.VendorCode, $"%{keyword}%") ||
                //EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                //EF.Functions.Like(x.EmployeeCode, $"%{keyword}%") ||
                //EF.Functions.Like(x.EmployeeName, $"%{keyword}%") ||
                //EF.Functions.Like(x.CurrencyCode, $"%{keyword}%") ||
                //EF.Functions.Like(x.CurrencyName, $"%{keyword}%") ||
                //EF.Functions.Like(x.WarehouseCode, $"%{keyword}%") ||
                //EF.Functions.Like(x.WarehouseName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
    }
}
