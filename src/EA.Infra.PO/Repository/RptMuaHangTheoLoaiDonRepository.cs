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
    public class RptMuaHangTheoLoaiDonRepository : IRptMuaHangTheoLoaiDonRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptMuaHangTheoLoaiDon> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptMuaHangTheoLoaiDonRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptMuaHangTheoLoaiDon>();
        }

        public void Add(RptMuaHangTheoLoaiDon item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptMuaHangTheoLoaiDon> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptMuaHangTheoLoaiDon>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptMuaHangTheoLoaiDon> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptMuaHangTheoLoaiDon item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptMuaHangTheoLoaiDon> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptMuaHangTheoLoaiDon item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptMuaHangTheoLoaiDon> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptMuaHangTheoLoaiDonPaging>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%") 
                    || x.ProductCode.Contains(keyword)
                    || x.PurchaseTypeName.Contains(keyword)
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    || x.ContractCode.Contains(keyword)
                    || x.UnitCode.Contains(keyword)
                    || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                    );
            }
            var newquery = query.Select(x => new RptMuaHangTheoLoaiDonPaging()
            {
                Id = x.Id,
                ReportId= x.ReportId,
                PurchaseTypeId= x.PurchaseTypeId,
                PurchaseTypeName= x.PurchaseTypeName,
                PurchaseOrderDate= x.PurchaseOrderDate,
                PurchaseOrderCode= x.PurchaseOrderCode,
                PurchaseOrderId= x.PurchaseOrderId,
                PurchaseEmployeeCode= x.PurchaseEmployeeCode,
                PurchaseEmployeeName= x.PurchaseEmployeeName,
                VendorId= x.VendorId,
                VendorCode= x.VendorCode,
                VendorName= x.VendorName,
                ContractCode= x.ContractCode,
                ProductId= x.ProductId,
                ProductName= x.ProductName,
                ProductCode= x.ProductCode,
                UnitCode= x.UnitCode,
                UnitName= x.UnitName,
                Quantity= x.Quantity,
                CurrencyCode= x.CurrencyCode,
                ExchangeRate= x.ExchangeRate,
                Calculation = x.Calculation,
                UnitPrice= x.UnitPrice,
                UnitPriceExchange = x.UnitPrice  * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                Amount= x.Amount,
                AmountExchange = x.Amount  * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                DiscountAmount= x.DiscountAmount,
                DiscountAmountExchange = x.DiscountAmount * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                TaxAmount= x.TaxAmount,
                TaxAmountExchange = x.TaxAmount * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                TotalAmountWithTax= x.TotalAmountWithTax,
                TotalAmountWithTaxExchange = x.TotalAmountWithTax * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                ReturnQuantity= x.ReturnQuantity,
                ReturnAmountWithTax= x.ReturnAmountWithTax,
                ReturnAmountWithTaxExchange = x.ReturnAmountWithTax * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                DiscountAmountWithTax= x.DiscountAmountWithTax,
                DiscountAmountWithTaxExchange = x.DiscountAmountWithTax * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                TotalAmount = x.TotalAmountWithTax - (x.DiscountAmountWithTax ?? 0) - (x.ReturnAmountWithTax ?? 0),
                TotalAmountExchange = (x.TotalAmountWithTax - (x.DiscountAmountWithTax ?? 0) - (x.ReturnAmountWithTax ?? 0))  * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate))
            });
            var (filtered, totalCount) = newquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptMuaHangTheoLoaiDon>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}