using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class RptTinhHinhThucHienDMHRepository : IRptTinhHinhThucHienDMHRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptTinhHinhThucHienDMH> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptTinhHinhThucHienDMHRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptTinhHinhThucHienDMH>();
        }

        public void Add(RptTinhHinhThucHienDMH item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptTinhHinhThucHienDMH> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptTinhHinhThucHienDMH>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptTinhHinhThucHienDMH> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptTinhHinhThucHienDMH item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptTinhHinhThucHienDMH> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptTinhHinhThucHienDMH item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptTinhHinhThucHienDMH> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptTinhHinhThucHienDMH>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%") 
                    || x.ProductCode.Contains(keyword) 
                    || x.PurchaseOrderCode.Contains(keyword) 
                    || x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    || x.ContractCode.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptTinhHinhThucHienDMH>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}