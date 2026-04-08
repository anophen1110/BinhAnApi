using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using MassTransit.Internals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using Object = EA.Domain.PO.Models.Object;

namespace EA.Domain.PO.Interfaces
{
    public class ObjectRepository : IObjectRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Object> DbSet;
        protected readonly DbSet<GroupEmployeeMapping> DbSetGroupEmployeeMapping;
        //
        protected readonly DbSet<PurchaseRequest> DbSetPurchaseRequest;
        protected readonly DbSet<PurchaseRequestDetail> DbSetPurchaseRequestDetail;
        protected readonly DbSet<PurchaseContract> DbSetPurchaseContract;
        protected readonly DbSet<PurchaseOrder> DbSetPurchaseOrder;
        protected readonly DbSet<ImportWarehouse> DbSetImportWarehouse;
        protected readonly DbSet<ImportWarehouseReceipt> DbSetImportWarehouseReceipt;
        protected readonly DbSet<AdvanceRequest> DbSetAdvanceRequest;
        protected readonly DbSet<PaymentRequest> DbSetPaymentRequest;
        protected readonly DbSet<PurchaseDiscount> DbSetPurchaseDiscount;
        protected readonly DbSet<ReturnOrder> DbSetReturnOrder;
        protected readonly DbSet<PriceList> DbSetPriceList;
        protected readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public IUnitOfWork UnitOfWork => Db;
        public ObjectRepository(SqlCoreContext context, ISyntaxCodeRepository syntaxCodeRepository)
        {
            Db = context;
            DbSet = Db.Set<Object>();
            DbSetGroupEmployeeMapping = Db.Set<GroupEmployeeMapping>();
            //
            DbSetPurchaseRequest = Db.Set<PurchaseRequest>();
            DbSetPurchaseRequestDetail = Db.Set<PurchaseRequestDetail>();
            DbSetPurchaseContract = Db.Set<PurchaseContract>();
            DbSetPurchaseOrder = Db.Set<PurchaseOrder>();
            DbSetImportWarehouse = Db.Set<ImportWarehouse>();
            DbSetImportWarehouseReceipt = Db.Set<ImportWarehouseReceipt>();
            DbSetAdvanceRequest = Db.Set<AdvanceRequest>();
            DbSetPaymentRequest = Db.Set<PaymentRequest>();
            DbSetPurchaseDiscount = Db.Set<PurchaseDiscount>();
            DbSetReturnOrder = Db.Set<ReturnOrder>();
            DbSetPriceList = Db.Set<PriceList>();
            _syntaxCodeRepository = syntaxCodeRepository;
        }

        public void Add(Object item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }
        public void Add(IEnumerable<Object> t)
        {
            DbSet.AddRange(t);
        }

        public async Task<IEnumerable<Object>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Object> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Object item)
        {
            DbSet.Remove(item);
        }

        public void Update(Object item)
        {
            DbSet.Update(item);
        }
        public async Task<Object> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));
        }

        public async Task<bool> CheckExist(string? code, Guid? id)
        {
            if (id == null)
            {
                if (String.IsNullOrEmpty(code))
                {
                    return false;
                }
                return await DbSet.AnyAsync(x => x.Code.Equals(code));
            }
            return await DbSet.AnyAsync(x => x.Code.Equals(code) && x.Id != id);
        }
        public async Task<bool> CheckShortNameExist(string? code, Guid? id, Guid? organizationId)
        {
            if (id == null)
            {
                if (String.IsNullOrEmpty(code))
                {
                    return false;
                }
                return await DbSet.AnyAsync(x => x.ShortName.Equals(code));
            }
            return await DbSet.AnyAsync(x => x.ShortName.Equals(code) && x.Id != id && x.OrganizationId == organizationId);
        }

        public async Task<bool> CheckTaxCodeExist(string? taxCode, Guid? id)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            if (String.IsNullOrEmpty(taxCode))
            {
                return false;
            }
            if (id == null)
            {
                return await DbSet.AnyAsync(x => x.TaxCode.Equals(taxCode) && x.OrganizationId == organizationId);
            }
            return await DbSet.AnyAsync(x => x.TaxCode.Equals(taxCode) && x.Id != id && x.OrganizationId == organizationId);
        }
        public async Task<bool> CheckFaxExist(string? fax, Guid? id)
        {
            if (String.IsNullOrEmpty(fax))
            {
                return false;
            }
            if (id == null)
            {
                return await DbSet.AnyAsync(x => x.Fax.Equals(fax));
            }
            return await DbSet.AnyAsync(x => x.Fax.Equals(fax) && x.Id != id);
        }

        public async Task<bool> CheckAccountIdExist(Guid? accountId, Guid? id)
        {
            if (accountId is null)
            {
                return false;
            }
            if (id == null)
            {
                return await DbSet.AnyAsync(x => x.AccountId.Equals(accountId));
            }
            return await DbSet.AnyAsync(x => x.AccountId.Equals(accountId) && x.Id != id);
        }

        public async Task<(IEnumerable<Object>, int)> Filter(string? keyword, Dictionary<string, object> parameters, IFopRequest request)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Where(x => x.OrganizationId == organizationId).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) ||
                x.ShortName.Contains(keyword) ||
                EF.Functions.Like(x.Name, $"%{keyword}%") || 
                EF.Functions.Like(x.GroupVendorName, $"%{keyword}%") || 
                EF.Functions.Like(x.Country, $"%{keyword}%") ||
                EF.Functions.Like(x.Email, $"%{keyword}%") ||
                EF.Functions.Like(x.GroupEmployee, $"%{keyword}%"));
            }
            foreach (var param in parameters)
            {
                if (param.Key.Equals("groupId"))
                {
                    query = query.Where(x => DbSetGroupEmployeeMapping.Any(g => g.EmployeeId == x.Id && g.GroupEmployeeId.Equals(param.Value)));
                }
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }     

        public async Task<IEnumerable<Object>> GetListCbx(int? status)
        {
            return await DbSet.Where(x=> x.Status == status || status == null).ToListAsync();
        }

        public async Task<Object> GetByAccountId(Guid? accountId)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.AccountId == (accountId ?? Guid.Empty));
        }

        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPurchaseRequestDetail.AnyAsync(x => x.VendorId == id))
            {
                return false;
            }
            if (await DbSetPurchaseRequest.AnyAsync(x => x.EmployeeId == id))
            {
                return false;
            }
            if (await DbSetPurchaseContract.AnyAsync(x => x.PurchaseEmployeeId == id || x.RepresentedPurchaseId == id || x.VendorId == id))
            {
                return false;
            }
            if (await DbSetPurchaseOrder.AnyAsync(x => x.PurchaseEmployeeId == id || x.VendorId == id))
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
            if (await DbSetAdvanceRequest.AnyAsync(x => x.EmployeeId == id || x.VendorId == id))
            {
                return false;
            }
            if (await DbSetPaymentRequest.AnyAsync(x => x.EmployeeId == id || x.VendorId == id))
            {
                return false;
            }
            if (await DbSetPurchaseDiscount.AnyAsync(x => x.EmployeeId == id || x.VendorId == id))
            {
                return false;
            }
            if (await DbSetReturnOrder.AnyAsync(x => x.EmployeeId == id || x.VendorId == id))
            {
                return false;
            }
            if (await DbSetPriceList.AnyAsync(x => x.ObjectId == id))
            {
                return false;
            }
            return true;
        }
    }
}
