using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseRequestDetailRepository : IPurchaseRequestDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseRequestDetail> DbSet;
        protected readonly DbSet<PurchaseRequestMappingOrder> DbSetMapping;
        protected readonly DbSet<PurchaseRequest> DbSetPurchaseRequest;
        protected readonly DbSet<PriceListDetail> DbSetPriceListDetail;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseRequestDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseRequestDetail>();
            DbSetMapping = Db.Set<PurchaseRequestMappingOrder>();
            DbSetPurchaseRequest = Db.Set<PurchaseRequest>();
            DbSetPriceListDetail = Db.Set<PriceListDetail>();
        }

        public void Add(PurchaseRequestDetail item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<PurchaseRequestDetail> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseRequestDetail>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseRequestDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }
        public async Task<IEnumerable<PurchaseRequestDetail>> GetById(List<Guid> list)
        {
            return await DbSet.Where(x => list.Contains(x.Id)).ToListAsync();
        }
        public void Remove(PurchaseRequestDetail item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PurchaseRequestDetail> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(PurchaseRequestDetail item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PurchaseRequestDetail> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<PurchaseRequestDetail>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseRequestId == id).Include(x => x.PurchaseRequestMappingOrders).OrderBy(x => x.DisplayOrder).ToListAsync();
        }

        public async Task<IEnumerable<PurchaseRequestDetail>> GetByVendor(string code)
        {
            return await DbSet.Where(x => x.VendorCode == code).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetPurchaseOrderId(Guid id)
        {
            var child = DbSet.Where(x => x.PurchaseRequestDetailId == id).Select(x => x.Id).ToList();
            var query = await DbSetMapping.Where(x => child.Contains((Guid)x.PurchaseRequestDetailId)).Include(x => x.PurchaseProduct).Include(x => x.PurchaseProduct.PurchaseOrder)
                .Select(x => x.PurchaseProduct.PurchaseOrder).ToListAsync();
            return query;
        }
        public async Task<IEnumerable<PurchaseRequestDetail>> GetByParentId(List<Guid> list)
        {
            return await DbSet.Where(x => list.Contains(x.PurchaseRequestId)).ToListAsync();
        }
        public async Task<PurchaseRequestDetail> GetByPriceListId(Guid id)
        {
            var pldetail = await DbSetPriceListDetail.Where(x => x.PriceListId == id).ToListAsync();
            return await DbSet.Where(x => pldetail.Select(y => y.Id).Contains((Guid)x.PriceListDetailId)).FirstOrDefaultAsync();
        }
        public async Task<(IEnumerable<PurchaseRequestDetailPaging>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            query = query.Include(a => a.PurchaseRequest);
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.ProductCode.Contains(keyword)
                || EF.Functions.Like(x.ProductName, $"%{keyword}%")
                || EF.Functions.Like(x.ChooseVendorName, $"%{keyword}%")
                || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                || EF.Functions.Like(x.PurchaseRequest.RequestByName, $"%{keyword}%")
                || x.ChooseVendorCode.Contains(keyword)
                || x.Note.Contains(keyword)
                || x.PurchaseRequest.Code.Contains(keyword));
            }

            query = query.Include(x => x.PurchaseRequestMappingOrders);
            //query = query.Where(x => x.PurchaseRequestMappingOrders.Count == 0);
            var lastquery = query.Select(x => new PurchaseRequestDetailPaging()
            {
                Id = x.Id,
                PurchaseRequestId = x.PurchaseRequestId,
                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                Origin = x.Origin,
                UnitType = x.UnitType,
                UnitCode = x.UnitCode,
                UnitName = x.UnitName,
                UnitRate = x.UnitRate,
                Quantity = x.Quantity,
                QuantityApproved = x.QuantityApproved,
                UnitPrice = x.UnitPrice,
                ServiceFee = x.ServiceFee,
                CurrencyCode = x.CurrencyCode,
                DeliveryDate = x.DeliveryDate,
                PriorityLevel = x.PriorityLevel,
                Socode = x.Socode,
                SaleOrderNumber = x.SaleOrderNumber,
                SoId=x.SoId,
                Note = x.Note,
                VendorId = x.VendorId,
                VendorCode = x.VendorCode,
                VendorName = x.VendorName,
                DisplayOrder = x.DisplayOrder,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                UpdatedByName = x.UpdatedByName,
                CreatedByName = x.CreatedByName,
                Status = x.Status,
                ChooseVendorId = x.ChooseVendorId,
                ChooseVendorCode = x.ChooseVendorCode != null ? x.ChooseVendorCode : "",
                ChooseVendorName = x.ChooseVendorName,
                ChooseQuantity = x.ChooseQuantity,
                ChoosePrice = x.ChoosePrice,
                ChooseCurrency = x.ChooseCurrency != null ? x.ChooseCurrency : "",
                ChooseServiceFee = x.ChooseServiceFee,
                ChooseBy = x.ChooseBy,
                ChooseByName = x.ChooseByName,
                ChooseByDate = x.ChooseByDate,
                StatusPurchase = x.StatusPurchase,
                QuantityPurchase = x.PurchaseRequestMappingOrders.Sum(s => s.QuantityPurchase),
                QuantityPurchased = x.QuantityPurchased,
                RequestId = x.PurchaseRequest.Id,
                RequestCode = x.PurchaseRequest.Code,
                RequestDate = x.PurchaseRequest.RequestDate,
                RequestByName = x.PurchaseRequest.RequestByName,
                RequestCreatedDate = x.PurchaseRequest.CreatedDate,
                PurchaseTypeId = x.PurchaseRequest.PurchaseTypeId,
                PurchaseType = x.PurchaseRequest.PurchaseType,
                RequestStatus = x.PurchaseRequest.Status,
                PriceListDetailId = x.PriceListDetailId,
                PriceListName = x.PriceListName,
                ProductCodeNcc = x.ProductCodeNcc,
                ProductNameNcc = x.ProductNameNcc,
                PurchaseContentId= x.PurchaseRequest.PurchaseContentId,
                PurchaseContent= x.PurchaseRequest.PurchaseContent,
                SubQuantity= x.SubQuantity,
                SubUnitCode = x.SubUnitCode,
                SubUnitName = x.SubUnitName,
                OrderStatus = x.PurchaseRequestMappingOrders.Count == 0 ? 0 : x.PurchaseRequestMappingOrders.Sum(s => s.QuantityPurchase) < x.QuantityApproved ? 1 : 2
            });

            var (filtered, totalCount) = lastquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<PurchaseRequestDetail>> Filter(Dictionary<string, object> filter)
        {
            var query = DbSet.Include(a => a.PurchaseRequestMappingOrders).ThenInclude(b => b.PurchaseProduct).ThenInclude(c => c.PurchaseOrder).AsQueryable();
            foreach (var item in filter)
            {
                //if (item.Key.Equals("notCancel") && item.Value + "" == "1")
                //{
                //    query = query.Where(x => x.PurchaseRequestMappingOrders.Any(y => y.PurchaseProduct.PurchaseOrder.Status != 2));
                //}
                if (item.Key.Equals("purchaseRequestCode"))
                {
                    query = query.Include(x => x.PurchaseRequest).Where(x => x.PurchaseRequest.Code.Equals(item.Value));
                }
            }
            return await query.ToListAsync();
        }

        public async Task<(IEnumerable<PurchaseRequestDetail>, int)> FilterDetail(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.ProductCode.Contains(keyword) ||
                EF.Functions.Like(x.ProductName, $"%{keyword}%") ||
                EF.Functions.Like(x.Origin, $"%{keyword}%") ||
                x.UnitCode.Contains(keyword) ||
                EF.Functions.Like(x.UnitName, $"%{keyword}%") ||
                x.VendorCode.Contains(keyword) ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                EF.Functions.Like(x.Note, $"%{keyword}%")
                );
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderBy(x => x.DisplayOrder).Include(x => x.PurchaseRequestMappingOrders).ThenInclude(x => x.PurchaseOrder).ToListAsync(), totalCount);
        }
    }
}