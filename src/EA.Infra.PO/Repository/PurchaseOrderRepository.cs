using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using Microsoft.Data.SqlClient.Server;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseOrder> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseOrderRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseOrder>();
        }

        public void Add(PurchaseOrder item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseOrder>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseOrder> GetById(Guid id)
        {
            return await DbSet.Where(x => x.Id == id).Include(x => x.PurchaseCosts).Include(x => x.ReceiptGoods).Include(x => x.PurchaseProducts).FirstOrDefaultAsync();

        }

        public void Remove(PurchaseOrder item)
        {
            DbSet.Remove(item);
        }

        public void Update(PurchaseOrder item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PurchaseOrder> items)
        {
            DbSet.UpdateRange(items);
        }

        public async Task<PurchaseOrder> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }

        public async Task<(IEnumerable<PurchaseOrder>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) 
                || EF.Functions.Like(x.VendorName, $"%{keyword}%"));
            }
            if (accountId != null)
            {
                query = query.Where(x => x.PurchaseEmployeeId.Equals(accountId));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.Include(x => x.PurchaseProducts).ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<PurchaseOrder>> Filter(Dictionary<string, object> filter, string listReference)
        {
            var query = DbSet.AsQueryable();
            string[]? listPurchaseType = null;
            string[]? listCurrency = null;
            string[]? listVendor = null;
            string[]? listEmp = null;
            DateTime? fromDate = null;
            DateTime? toDate = null;
            int? status = null;
            
            foreach (var item in filter)
            {
                if (item.Key.Equals("listPurchaseType") && item.Value != "")
                {
                    listPurchaseType = ((string)item.Value).Split(",");
                }
                if (item.Key.Equals("listVendor") && item.Value != "")
                {
                    listVendor = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("listCurrency") && item.Value != "")
                {
                    listCurrency = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("listEmp") && item.Value != "")
                {
                    listEmp = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("fromDate"))
                {
                    fromDate = Convert.ToDateTime(item.Value).AddHours(0).AddMinutes(0).AddSeconds(0);
                }
                else if (item.Key.Equals("toDate"))
                {
                    toDate = Convert.ToDateTime(item.Value).AddHours(23).AddMinutes(59).AddSeconds(59);
                }
                else if (item.Key.Equals("status"))
                {
                    status = Convert.ToInt32(item.Value);
                }
            }
            query = query.Where(x => (listVendor == null || listVendor.Contains(x.VendorId.ToString()))
                && (listPurchaseType == null || listPurchaseType.Contains(x.PurchaseTypeId.ToString()))
                && (listEmp == null || listEmp.Contains(x.PurchaseEmployeeId.ToString()))
                && (listCurrency == null || listCurrency.Contains(x.CurrencyCode.ToString()))
                && (status == null || x.Status == status)
                && (x.PurchaseDate != null && (fromDate == null || fromDate <= x.PurchaseDate))
                && (x.PurchaseDate != null && (toDate == null || toDate >= x.PurchaseDate))
            );
            if (listReference.Contains("Contract"))
            {
                query = query.Include(x => x.Contract);
            }
            if (listReference.Contains("Detail"))
            {
                query = query.Include(x => x.PurchaseProducts);
            }
            if (listReference.Contains("ReturnOrder"))
            {
                query = query.Include(x => x.PurchaseProducts).ThenInclude(x => x.ReturnOrderProducts).ThenInclude(x => x.ReturnOrder);
            }
            if (listReference.Contains("PurchaseDiscount"))
            {
                query = query.Include(x => x.PurchaseDiscounts).ThenInclude(x => x.PurchaseDiscountProducts);
            }
            if (listReference.Contains("AdvanceRequest"))
            {
                query = query.Include(x => x.AdvanceRequestDetails).ThenInclude(x => x.AdvanceRequest);
            }
            if (listReference.Contains("PaymentRequest"))
            {
                //query = query.Include(x => x.PaymentRequestDetails).ThenInclude(x => x.PaymentRequest);
            }
            if (listReference.Contains("GetForTHDNTUTDH"))
            {
                query = query.Include(x => x.AdvanceRequestDetails).ThenInclude(x => x.AdvanceRequest);
                query = query.Where(x => x.AdvanceRequestDetails.Count > 0);
            }
            return await query.ToListAsync();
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

        public async Task<IEnumerable<PurchaseOrder>> GetListCbx(int? status)
        {
                return await DbSet.Where(x => (x.Status == status || status == null)).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetByContract(Guid id)
        {
                return await DbSet.Where(x => x.ContractId == id).Include(x => x.PurchaseProducts).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetByContract(List<Guid> listid, string? includesList)
        {
            var query = DbSet.AsQueryable();
            query = query.Where(x => x.ContractId != null && listid.Contains((Guid)x.ContractId)).Include(x => x.PurchaseProducts);
            if ((includesList ?? "").Contains("ImportWarehouse"))
            {
                query = query.Include(x => x.PurchaseProducts).ThenInclude(x => x.ImportWarehouseProducts).ThenInclude(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt);
            }
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetById(List<Guid> listId, List<string> listReference)
        {
            var query = DbSet.Where(x => listId.Contains(x.Id)).AsQueryable();
            if (listReference.Contains("PurchaseProduct"))
            {
                query = query.Include(x => x.PurchaseProducts);
            }
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetListById(Guid id)
        {
            return await DbSet.Where(x => x.Id == id).Include(x => x.PurchaseProducts).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetListById(string listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id.ToString())).Include(x => x.PurchaseProducts).AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<PurchaseOrder>> GetByVendor(string code)
        {
                return await DbSet.Where(x => x.VendorCode == code).ToListAsync();
        }

        public async Task<IEnumerable<PurchaseOrder>> GetByVendor(IEnumerable<string> code)
        {
            return await DbSet.Where(x => code.Contains(x.VendorCode) && x.Status == 2).ToListAsync();
        }
    }
}
