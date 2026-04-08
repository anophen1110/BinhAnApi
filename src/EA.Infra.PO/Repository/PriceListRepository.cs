using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;

namespace EA.Domain.PO.Interfaces
{
    public class PriceListRepository : IPriceListRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PriceList> DbSet;
        protected readonly DbSet<PurchaseRequestDetail> DbSetPurchaseRequestDetail;
        protected readonly DbSet<PriceListDetail> DbSetPriceListDetail;
        protected readonly DbSet<PurchaseProduct> DbSetPurchaseProduct;
        public IUnitOfWork UnitOfWork => Db;
        public PriceListRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PriceList>();
            DbSetPriceListDetail = Db.Set<PriceListDetail>();
            DbSetPurchaseProduct = Db.Set<PurchaseProduct>();
            DbSetPurchaseRequestDetail = Db.Set<PurchaseRequestDetail>();
        }

        public void Add(PriceList item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PriceList>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PriceList> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(PriceList item)
        {
            DbSet.Remove(item);
        }

        public void Update(PriceList item)
        {
            DbSet.Update(item);
        }

        public async Task<PriceList> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code) && (x.EndDate == null || x.EndDate >= DateTime.Now));

        }
        public async Task<(IEnumerable<PriceList>, int)> Filter(string? keyword, DateTime? date, IFopRequest request, bool? getDetail)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || x.ObjectCode.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") || EF.Functions.Like(x.ObjectName, $"%{keyword}%"));
            }
            query= query.Where(x => 
                (date == null || x.StartDate <= date) 
                && (date == null || x.EndDate == null || x.EndDate >= date || x.EndDate >= DateTime.Now)
                );
            var (filtered, totalCount) = query.ApplyFop(request);
            if (getDetail == true)
            {
                filtered = filtered.Include(x => x.PriceListDetail);
            }
            return (await filtered.ToListAsync(), totalCount);
        }


        public async Task<IEnumerable<PriceList>> GetListCbx(int? status, Guid? objectId)
        {
            var query = DbSet.Where(x => (status == null || x.Status == status) && (x.EndDate == null || x.EndDate >= DateTime.Now) && (objectId == null || x.ObjectId == objectId));
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PriceList>> GetByVendor(string code)
        {
                return await DbSet.Where(x => x.ObjectCode == code).ToListAsync();
        }

        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            var list = DbSetPriceListDetail.Where(x => x.PriceListId == id).ToList();
            if (list.Any())
            {
                foreach (var item in list)
                {
                    if (await DbSetPurchaseRequestDetail.AnyAsync(x => x.PriceListDetailId == item.Id))
                    {
                        return false;
                    }
                    if (await DbSetPurchaseProduct.AnyAsync(x => x.PriceListDetailId == item.Id))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
