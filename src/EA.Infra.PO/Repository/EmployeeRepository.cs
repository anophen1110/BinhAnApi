using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EA.Domain.PO.Interfaces
{
    public class EmployeeRepository : IEmployeeRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Employee> DbSet;
        //
        protected readonly DbSet<PurchaseRequest> DbSetPurchaseRequest;
        protected readonly DbSet<PurchaseContract> DbSetPurchaseContract;
        protected readonly DbSet<PurchaseOrder> DbSetPurchaseOrder;
        protected readonly DbSet<ImportWarehouse> DbSetImportWarehouse;
        protected readonly DbSet<ImportWarehouseReceipt> DbSetImportWarehouseReceipt;
        protected readonly DbSet<AdvanceRequest> DbSetAdvanceRequest;
        protected readonly DbSet<PaymentRequest> DbSetPaymentRequest;
        protected readonly DbSet<PurchaseDiscount> DbSetPurchaseDiscount;
        protected readonly DbSet<ReturnOrder> DbSetReturnOrder;

        public IUnitOfWork UnitOfWork => Db;
        public EmployeeRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Employee>();
            //
            DbSetPurchaseRequest = Db.Set<PurchaseRequest>();
            DbSetPurchaseContract = Db.Set<PurchaseContract>();
            DbSetPurchaseOrder = Db.Set<PurchaseOrder>();
            DbSetImportWarehouse = Db.Set<ImportWarehouse>();
            DbSetImportWarehouseReceipt = Db.Set<ImportWarehouseReceipt>();
            DbSetAdvanceRequest = Db.Set<AdvanceRequest>();
            DbSetPaymentRequest = Db.Set<PaymentRequest>();
            DbSetPurchaseDiscount = Db.Set<PurchaseDiscount>();
            DbSetReturnOrder = Db.Set<ReturnOrder>();

        }

        public void Add(Employee Employee)
        {
            DbSet.Add(Employee);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Employee> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<Employee> GetByIdQuery(Guid id)
        {
            var query = DbSet.Where(x => x.Id == id);
            return await query.Include(x => x.VendorAddress).Include(x => x.VendorBank).Include(x => x.VendorContact).FirstOrDefaultAsync();
        }

        public void Remove(Employee Employee)
        {
            DbSet.Remove(Employee);
        }

        public void Update(Employee Employee)
        {
            DbSet.Update(Employee);
        }

        public async Task<(IEnumerable<Employee>, int)> Filter(string? keyword, Dictionary<string, object> filter, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => EF.Functions.Like(x.Code, $"%{keyword}%") ||
                EF.Functions.Like(x.Name, $"%{keyword}%") ||
                EF.Functions.Like(x.Email, $"%{keyword}%") ||
                EF.Functions.Like(x.GroupEmployee, $"%{keyword}%")
                );
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == int.Parse(item.Value + ""));
                }
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<Employee>> GetListCbx(int? status, Guid? groupId)
        {
            var query = DbSet.AsQueryable();
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.ToListAsync();
        }
        public async Task<Employee> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));
        }

        public async Task<Employee> GetByAccountId(Guid? accountId)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.AccountId == (accountId ?? Guid.Empty));
        }

        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPurchaseRequest.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            if (await DbSetPurchaseContract.AnyAsync(x => x.PurchaseEmployeeId == id || x.RepresentedPurchaseId == id))
            {
                return false;
            }
            if (await DbSetPurchaseOrder.AnyAsync(x => x.PurchaseEmployeeId == id))
            {
                return false;
            }
            if (await DbSetImportWarehouse.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            if (await DbSetImportWarehouseReceipt.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            if (await DbSetAdvanceRequest.AnyAsync(x => x.EmployeeId == id))
            {
                return false; 
            }
            if (await DbSetPaymentRequest.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            if (await DbSetPurchaseDiscount.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            if (await DbSetReturnOrder.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            return true;
        }
    }
}
