using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using MassTransit.Internals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class RptTinhHinhThucHienHopDongRepository : IRptTinhHinhThucHienHopDongRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptTinhHinhThucHienHopDong> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptTinhHinhThucHienHopDongRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptTinhHinhThucHienHopDong>();
        }

        public void Add(RptTinhHinhThucHienHopDong item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptTinhHinhThucHienHopDong> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptTinhHinhThucHienHopDong>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptTinhHinhThucHienHopDong> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptTinhHinhThucHienHopDong item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptTinhHinhThucHienHopDong> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptTinhHinhThucHienHopDong item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptTinhHinhThucHienHopDong> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptTinhHinhThucHienHopDongPaging>, int)> Filter(string? keyword, IFopRequest request)
        {
            var datenow = DateTime.Now;
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%") 
                    || x.ProductCode.Contains(keyword) 
                    || x.ContractCode.Contains(keyword) 
                    || x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    );
            }
            var newquery = query.Select(a => new RptTinhHinhThucHienHopDongPaging()
            {
                Id= a.Id,
                ReportId = a.ReportId,
                ContractId = a.ContractId,
                ContractCode = a.ContractCode,
                ContractDate = a.ContractDate,
                ExpireDate = a.ExpireDate,
                VendorId = a.VendorId,
                VendorCode = a.VendorCode,
                VendorName = a.VendorName,
                ProductId = a.ProductId,
                ProductCode = a.ProductCode,
                ProductName = a.ProductName,
                UnitType = a.UnitType,
                UnitCode = a.UnitCode,
                UnitName = a.UnitName,
                Quantity = a.Quantity,
                QuantityOrder = a.QuantityOrder,
                QuantityReceive = a.QuantityReceive,
                Amount = a.Amount,
                AmountRealizied = a.AmountRealizied,
                AmountUnrealizied = a.AmountUnrealizied,
                Report = a.Report,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                ValidityStatus = ((a.StartDate != null && a.StartDate > datenow) || (a.EndDate != null && a.EndDate < datenow)) ? 0 : 1,
                Calculation = a.Calculation,
                CurrencyCode= a.CurrencyCode,
                ExchangeRate= a.ExchangeRate
            });
            var (filtered, totalCount) = newquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptTinhHinhThucHienHopDong>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}