using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using MassTransit.Internals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace EA.Domain.PO.Interfaces
{
    public class RptTienDoMuaHangRepository : IRptTienDoMuaHangRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptTienDoMuaHang> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptTienDoMuaHangRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptTienDoMuaHang>();
        }

        public void Add(RptTienDoMuaHang item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptTienDoMuaHang> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptTienDoMuaHang>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptTienDoMuaHang> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptTienDoMuaHang item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptTienDoMuaHang> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptTienDoMuaHang item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptTienDoMuaHang> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptTienDoMuaHang>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%") 
                    || x.ProductCode.Contains(keyword)
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.ContractCode.Contains(keyword)
                    || x.UnitCode.Contains(keyword)
                    || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                    );
            }
            var newquery = query.Select(x => new RptTienDoMuaHang()
            {
               Id =x.Id,
               ReportId=x.ReportId,
               PurchaseOrderId = x.PurchaseOrderId,
               PurchaseOrderCode =x.PurchaseOrderCode,
               PurchaseOrderDate=x.PurchaseOrderDate,
               ContractCode=x.ContractCode,
               PurchaseTypeName=x.PurchaseTypeName,
               PurchaseTypeId=x.PurchaseTypeId,
               CurrencyCode=x.CurrencyCode,
               ProductCode=x.ProductCode,
               ProductName=x.ProductName,
               UnitType=x.UnitType,
               UnitCode=x.UnitCode,
               UnitName=x.UnitName,
               Quantity=x.Quantity,
               QuantityRequest=x.QuantityRequest,
               QuantityImport=x.QuantityImport,
               ExpectedDate=x.ExpectedDate,
               ImportDate=x.ImportDate,
               EmployeeCode=x.EmployeeCode,
               EmployeeName=x.EmployeeName,
               ImportStatus = x.ImportStatus
            });
            var (filtered, totalCount) = newquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptTienDoMuaHang>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}