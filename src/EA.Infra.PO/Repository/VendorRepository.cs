using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using MassTransit.Internals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;

namespace EA.Domain.PO.Interfaces
{
    public class VendorRepository : IVendorRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Vendor> DbSet;
        protected readonly DbSet<Employee> DbSetEmployee;
        public IUnitOfWork UnitOfWork => Db;
        public VendorRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Vendor>();
            DbSetEmployee = Db.Set<Employee>();
        }

        public void Add(Vendor item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }
        public void Add(IEnumerable<Vendor> t)
        {
            DbSet.AddRange(t);
        }

        public async Task<IEnumerable<Vendor>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Vendor> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Vendor item)
        {
            DbSet.Remove(item);
        }

        public void Update(Vendor item)
        {
            DbSet.Update(item);
        }

        public async Task<Vendor> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));
        }
        public async Task<Vendor> GetByTaxCode(string TaxCode)
        {
            if (TaxCode!=null)
            {
                return await DbSet.FirstOrDefaultAsync(x => x.TaxCode.Equals(TaxCode));
            }
            else
            {
                return null;
            }
        }
        public async Task<Vendor> GetByFax(string Fax)
        {
            if (Fax != null)
            {
                return await DbSet.FirstOrDefaultAsync(x => x.Fax.Equals(Fax));
            }
            else
            {
                return null;
            }
        }
        public async Task<(IEnumerable<Vendor>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || 
                EF.Functions.Like(x.Name, $"%{keyword}%") || 
                EF.Functions.Like(x.GroupVendorName, $"%{keyword}%") || 
                EF.Functions.Like(x.Country, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<(IEnumerable<Vendor>, IEnumerable<Employee>, int)> Filter(string? keyword, IFopRequest fopRqEmp, IFopRequest fopRqVendor)
        {
            var query = DbSet.AsQueryable();
            var queryEmployee = DbSetEmployee.Where(x => x.IsVendor == true).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || 
                EF.Functions.Like(x.Name,  $"%{keyword}%") || 
                EF.Functions.Like(x.GroupVendorName, $"%{keyword}%") || 
                EF.Functions.Like(x.Country, $"%{keyword}%"));

                queryEmployee = queryEmployee.Where(x => x.Code.Contains(keyword) || 
                EF.Functions.Like(x.Name,  $"%{keyword}%") || 
                EF.Functions.Like(x.GroupEmployee, $"%{keyword}%") || 
                EF.Functions.Like(x.Country, $"%{keyword}%"));
            }
            var (filteredVendor, totalCountVendor) = query.ApplyFop(fopRqVendor);
            var (filteredEmp, totalCountEmp) = queryEmployee.ApplyFop(fopRqEmp);
            return (await filteredVendor.ToListAsync(), await filteredEmp.ToListAsync(), totalCountVendor + totalCountEmp);
        }

        public async Task<IEnumerable<Vendor>> GetListCbx(int? status)
        {
            return await DbSet.Where(x=> x.Status == status || status == null).ToListAsync();
        }
    }
}
