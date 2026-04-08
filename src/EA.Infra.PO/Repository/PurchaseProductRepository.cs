using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseProductRepository : IPurchaseProductRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseProduct> DbSet;
        protected readonly DbSet<PurchaseRequestDetail> DbSetPrDetail;
        protected readonly DbSet<ImportWarehouseProduct> DbSetImport;
        protected readonly DbSet<PriceListDetail> DbSetPriceListDetail;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseProductRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseProduct>();
            DbSetPrDetail = Db.Set<PurchaseRequestDetail>();
            DbSetImport = Db.Set<ImportWarehouseProduct>();
            DbSetPriceListDetail = Db.Set<PriceListDetail>();
        }

        public void Add(PurchaseProduct item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<PurchaseProduct> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseProduct>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseProduct> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(PurchaseProduct item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PurchaseProduct> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(PurchaseProduct item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PurchaseProduct> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<PurchaseProduct>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseOrderId == id || x.ContractId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseProduct>> GetByParentId(Guid id, string reference)
        {
            reference = reference == null ? "" : reference.Replace(" ", "");
            var query = DbSet.AsQueryable();
            query = query.Where(x => x.PurchaseOrderId == id || x.ContractId == id);
            if (reference.Contains("PurchaseRequestMappingOrders"))
            {
                query = query.Include(x => x.PurchaseRequestMappingOrders).ThenInclude(x => x.PurchaseRequestDetail);
            }
            if (reference.Contains("ImportWarehouse"))
            {
                query = query.Include(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);
            }
            if (reference.Contains("ExpectedDelivery"))
            {
                query = query.Include(x => x.ExpectedDelivery);
            }
            return await query.OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseProduct>> GetByParentId(List<Guid> listid)
        {
            return await DbSet.Where(x => listid.Contains((Guid)x.PurchaseOrderId) || listid.Contains((Guid)x.ContractId)).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseProduct>> GetByParentId(List<Guid> listid, string? productId, string? reference)
        {
            reference = reference == null ? "" : reference.Replace(" ", "");
            string[] listProduct = productId?.Replace(" ", "")?.Split(",");
            var query = DbSet.Where(x => (
                    (
                        listid.Contains((Guid)x.PurchaseOrderId) || listid.Contains((Guid)x.ContractId))
                    )
                    && (
                    productId == "" || productId == null || listProduct.Contains(x.ProductId.ToString()
                    )
                ));
            if (reference.Contains("ReturnOrder"))
            {
                query = query.Include(x => x.ReturnOrderProducts).ThenInclude(x => x.ReturnOrder);
            }
            if (reference.Contains("PurchaseDiscount"))
            {
                query = query.Include(x => x.PurchaseDiscountProducts).ThenInclude(x => x.PurchaseDiscount);
            }
            if (reference.Contains("ImportWarehouse"))
            {
                query = query.Include(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);
            }
            if (reference.Contains("ExpectedDelivery"))
            {
                query = query.Include(x => x.ExpectedDelivery);
            }
            if (reference.Contains("PurchaseRequestDetail"))
            {
                query = query.Include(x => x.PurchaseRequestMappingOrders).ThenInclude(x => x.PurchaseRequestDetail);
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<PurchaseProduct>> GetByItemId(Guid id, int take, int status, Guid? vendorId, string? currencyCode)
        {
            var query = DbSet.Include(a => a.PurchaseOrder).AsQueryable();
            query = query.Where(x => 
                x.ProductId == id 
                && x.PurchaseOrder.Status == status
                && (vendorId == null || x.PurchaseOrder.VendorId == vendorId)
                && (currencyCode == null || x.PurchaseOrder.CurrencyCode == currencyCode)
                )
                .OrderByDescending(x => x.PurchaseOrder.PurchaseDate).ThenByDescending(x => x.PurchaseOrder.Code).ThenBy(x => x.UnitPrice).ThenByDescending(x => x.Quantity);
            return await query.Skip(0).Take(take).ToListAsync();
        }
        public async Task<PurchaseProduct> GetByPriceListId(Guid id)
        {
            var pldetail = await DbSetPriceListDetail.Where(x => x.PriceListId == id).ToListAsync();
            return await DbSet.Where(x => pldetail.Select(y => y.Id).Contains((Guid)x.PriceListDetailId)).FirstOrDefaultAsync();
        }
        public async Task<(IEnumerable<PurchaseProduct>, int)> ProgressPurchaseFilter(string? keyword, Guid? purchaseTypeId, DateTime? startPurchaseDate, DateTime? endPurchaseDate, DateTime? startExpectedDate, DateTime? endExpectedDate, IFopRequest request)
        {
            var query = DbSet.Where(x => x.PurchaseOrderId != null).Include(x => x.PurchaseOrder).Where(x => x.PurchaseOrder.Status == 2)
                .AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.ProductCode.Contains(keyword) || EF.Functions.Like(x.ProductName, $"%{keyword}%") || x.PurchaseOrder.Code.Contains(keyword) || x.PurchaseOrder.ContractCode.Contains(keyword));
            }
            query = query.Where(x =>
                (purchaseTypeId == null || x.PurchaseOrder.PurchaseTypeId == purchaseTypeId) &&
                (startPurchaseDate == null || x.PurchaseOrder.PurchaseDate >= startPurchaseDate) &&
                (endPurchaseDate == null || x.PurchaseOrder.PurchaseDate <= endPurchaseDate) &&
                (startExpectedDate == null || x.ExpectedDate >= startExpectedDate) &&
                (endExpectedDate == null || x.ExpectedDate <= endExpectedDate)

            );
            var (filtered, totalCount) = query.ApplyFop(request);
            filtered = filtered.Include(x => x.PurchaseRequestMappingOrders).Include(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);

            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<PurchaseProduct>> GetById(List<Guid>? listid)
        {
            if (listid == null) return null;
            var query = DbSet.AsQueryable().Where(x => listid.Contains(x.Id));
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PurchaseProduct>> GetById(List<Guid>? listid, string? includeList)
        {
            if (listid == null) return null;
            var query = DbSet.AsQueryable().Where(x => listid.Contains(x.Id));
            if ((includeList ?? "").Contains("ImportWarehouse"))
            {
                query = query.Include(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);
            }
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetPurchaseOrderByContractDetailId(List<Guid> id)
        {
            var query = DbSet.AsQueryable().Where(x => 
                id.Contains((Guid)x.ContractDetailId) //Những chi tiết tạo bởi đơn mua hàng
                || id.Contains(x.Id) //Chi tiết của đơn mua tạo chi tiết hợp đồng
            ).Include(x => x.PurchaseOrder).Select(x => x.PurchaseOrder);
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<PurchaseProduct>> Filter(Dictionary<string, object> filter)
        {
            var query = DbSet.Include(x => x.PurchaseOrder).AsQueryable();
            foreach (var item in filter)
            {
                if (item.Key.Equals("notCancel") && item.Value + "" == "1")
                {
                    query = query.Where(x => x.PurchaseOrder.Status != 2);
                }
                if (item.Key.Equals("purchaseRequestCode"))
                {
                    query = query.Where(x => x.PurchaseRequestCode.Equals(item.Value));
                }
            }
            return await query.Include(x => x.PurchaseRequestMappingOrders).ThenInclude(y => y.PurchaseRequestDetail).ThenInclude(z => z.PurchaseRequest).ToListAsync();
        }

        public async Task<(IEnumerable<PurchaseProduct>, int)> Filter(Dictionary<string, object> parameters, IFopRequest request)
        {
            var query = DbSet.Include(x => x.PurchaseOrder).AsQueryable();
            foreach (var param in parameters)
            {
                if (param.Key.Equals("keyword"))
                {
                    string value = (string)param.Value;
                    query = query.Where(x => EF.Functions.Like(x.PurchaseOrder.Code, $"%{value}%") ||
                    EF.Functions.Like(x.WarehouseName, $"%{value}%") ||
                    EF.Functions.Like(x.WarehouseCode, $"%{value}%") ||
                    EF.Functions.Like(x.ProductCode, $"%{value}%") ||
                    EF.Functions.Like(x.ProductName, $"%{value}%"));
;
                }
                else if (param.Key.Equals("purchaseOrderId"))
                {
                    query = query.Where(x => x.PurchaseOrder.Id == Guid.Parse((string)param.Value));
                }
                else if (param.Key.Equals("status"))
                {
                    query = query.Where(x => x.PurchaseOrder.Status == int.Parse((string)param.Value));
                }
                else if (param.Key.Equals("vendorId"))
                {
                    query = query.Where(x => x.PurchaseOrder.VendorId == Guid.Parse((string)param.Value));
                }
                else if (param.Key.Equals("currencyCode"))
                {
                    query = query.Where(x => x.PurchaseOrder.CurrencyCode == (string)param.Value);
                }
                else if (param.Key.Equals("warehouseId"))
                {
                    query = query.Where(x => x.WarehouseId == Guid.Parse((string)param.Value) || x.WarehouseId == null);
                }
                else if (param.Key.Equals("startDate"))
                {
                    if (DateTime.TryParse((string)param.Value, out DateTime startDate))
                    {
                        query = query.Where(x => DateTime.Compare((DateTime)x.PurchaseOrder.PurchaseDate, startDate) >= 0);
                    }
                    else
                    {
                    }
                }

                else if (param.Key.Equals("endDate"))
                {
                    if (DateTime.TryParse((string)param.Value, out DateTime endDate))
                    {
                        query = query.Where(x => DateTime.Compare((DateTime)x.PurchaseOrder.PurchaseDate, endDate) <= 0);
                    }
                    else
                    {
                    }
                }
                else if (param.Key.Equals("isReturned"))
                {
                    if (Boolean.Parse((string)param.Value))
                    {
                        query = query.Where(x => x.Quantity == x.QuantityReturned);
                    }
                    else
                    {
                        query = query.Where(x => x.Quantity > x.QuantityReturned);
                    }
                }
                else if (param.Key.Equals("isImported"))
                {
                    if (Boolean.Parse((string)param.Value))
                    {
                        query = query.Where(x => x.Quantity == x.QuantityImported);
                    }
                    else
                    {
                        query = query.Where(x => x.Quantity > x.QuantityImported);
                    }
                }
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderByDescending(x => x.PurchaseOrder.PurchaseDate).ThenByDescending(x => x.PurchaseOrder.Code).ToListAsync(), totalCount);
        }
        public async Task<(IEnumerable<PurchaseProductPaging>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    x.ProductCode.Contains(keyword) 
                    ||x.UnitCode.Contains(keyword) 
                    || EF.Functions.Like(x.ProductName, $"%{keyword}%")
                    || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                );
            }
            var lastquery = query.Select(x => new PurchaseProductPaging()
            {
                Id = x.Id,
                ProductName = x.ProductName,
                ProductCode= x.ProductCode,
                ProductId = x.ProductId,
                UnitType = x.UnitType,
                GroupUnitId = x.GroupUnitId,
                UnitCode = x.UnitCode,
                UnitId= x.UnitId,
                UnitName= x.UnitName,
                UnitPrice= x.UnitPrice,
                Quantity= x.Quantity,
                Amount= x.Amount,
                DiscountPercent = x.DiscountPercent,
                DiscountAmount= x.DiscountAmount,
                DiscountAmountDistribution= x.DiscountAmountDistribution,
                TotalDiscountAmount = (x.DiscountAmount ?? 0) + (x.DiscountAmountDistribution ?? 0),
                AmountNoTax = (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0) - (x.DiscountAmount ?? 0) - (x.DiscountAmountDistribution ?? 0),
                TaxRate= x.TaxRate,
                Tax = x.Tax,
                AmountTax= (((decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0) - (x.DiscountAmount ?? 0) - (x.DiscountAmountDistribution ?? 0)) * ((decimal)(x.TaxRate ?? 0)) / 100),
                TotalAmount = x.TotalAmount,
                Note = x.Note,
                QuantityReturned = x.QuantityReturned,
                ActualQuantityReturned = x.ActualQuantityReturned,
                QuantityImported = x.QuantityImported,
                PurchaseOrderId = x.PurchaseOrderId,
                OrderDetailId= x.OrderDetailId,
                ContractDetailId= x.ContractDetailId,
                ContractId= x.ContractId,
                DisplayOrder= x.DisplayOrder,
                WarehouseCode= x.WarehouseCode,
                WarehouseName= x.WarehouseName,
                WarehouseId= x.WarehouseId,
                PriceListName= x.PriceListName,
                ExpectedDate= x.ExpectedDate,
                PurchaseRequestCode= x.PurchaseRequestCode,
                PurchaseRequestId= x.PurchaseRequestId,
                PurchaseOrderCode = x.PurchaseOrder.Code,
                PurchaseDate = x.PurchaseOrder.PurchaseDate,
                PurchaseType = x.PurchaseOrder.PurchaseType,
                PurchaseTypeId = x.PurchaseOrder.PurchaseTypeId,
                PurchaseEmployeeName = x.PurchaseOrder.PurchaseEmployeeName,
                StatusApprove = x.PurchaseOrder.Status==0?"Nháp": x.PurchaseOrder.Status == 1?"Đã duyệt": "Từ chối",
            });
            var (filtered, totalCount) = lastquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<PurchaseProduct>> GetByListId(List<Guid> listid)
        {
            return await DbSet.Where(x => listid.Contains(x.Id)).Include(x => x.PurchaseOrder).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseProduct>> GetByPurchaseRequestId(Guid id)
        {
            return await DbSet.Include(x => x.PurchaseOrder).Where(x => x.PurchaseRequestId == id).ToListAsync();

        }
        public async Task<int> CountRecord(List<Guid> guids)
        {
            if (guids.Count() == 0) return 0;

            var query = DbSet.AsQueryable().Where(x => x.PurchaseRequestDetailId != null && guids.Contains((Guid)x.PurchaseRequestDetailId)).Count();
            return query;
        }
    }
}