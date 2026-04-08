using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentTermRepository : IPaymentTermRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentTerm> DbSet;
        protected readonly DbSet<PaymentTermDetail> DbSetPaymentTermDetail;
        protected readonly DbSet<PurchaseContract> DbSetPurchaseContract;
        protected readonly DbSet<Vendor> DbSetVendor;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentTermRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentTerm>();
            DbSetPaymentTermDetail = Db.Set<PaymentTermDetail>();
            DbSetPurchaseContract = Db.Set<PurchaseContract>();
            DbSetVendor = Db.Set<Vendor>();
        }

        public void Add(PaymentTerm groupCategory)
        {
            DbSet.Add(groupCategory);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PaymentTerm>> GetAll()
        {
            return await DbSet.OrderBy(x => x.Name).ToListAsync();
        }
        public async Task<PaymentTerm> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));
        }

        public async Task<PaymentTerm> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(PaymentTerm groupCategory)
        {
            DbSet.Remove(groupCategory);
        }

        public void Update(PaymentTerm groupCategory)
        {
            DbSet.Update(groupCategory);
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
        public async Task<bool> CheckExistById(Guid id)
        {
            return await DbSet.AnyAsync(x => x.Id == id);
        }
        public async Task<IEnumerable<PaymentTerm>> Filter(string? keyword, int? status, int pagesize, int pageindex)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%")|| EF.Functions.Like(x.Description, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.OrderBy(x => x.Name).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, int? status)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.CountAsync();
        }
        public async Task<IEnumerable<PaymentTerm>> GetListListBox(int? status, string? keyword, Guid? organizationId)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            if (organizationId != null)
            {
                query = query.Where(x => x.OrganizationId == organizationId);
            }
            return await query.OrderBy(x => x.Name).ToListAsync();
        }
        public void Update(IEnumerable<PaymentTerm> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPaymentTermDetail.AnyAsync(x => x.PaymentTermId == id))
            {
                return false;
            }
            if (await DbSetPurchaseContract.AnyAsync(x => x.PaymentTermId == id))
            {
                return false;
            }
            if (await DbSetVendor.AnyAsync(x => x.PaymentTermId == id))
            {
                return false;
            }
            return true;
        }
    }
}
