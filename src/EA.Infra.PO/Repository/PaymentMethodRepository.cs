using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentMethodRepository : IPaymentMethodRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentMethod> DbSet;
        protected readonly DbSet<PurchaseContract> DbSetPurchaseContract;
        protected readonly DbSet<PurchaseOrder> DbSetPurchaseOrder;
        protected readonly DbSet<PaymentRequest> DbSetPaymentRequest;
        protected readonly DbSet<AdvanceRequest> DbSetAdvanceRequest;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentMethodRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentMethod>();
            DbSetPurchaseContract = Db.Set<PurchaseContract>();
            DbSetPurchaseOrder = Db.Set<PurchaseOrder>();
            DbSetPaymentRequest = Db.Set<PaymentRequest>();
            DbSetAdvanceRequest = Db.Set<AdvanceRequest>();

        }

        public void Add(PaymentMethod groupCategory)
        {
            DbSet.Add(groupCategory);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PaymentMethod>> GetAll()
        {
            return await DbSet.OrderBy(x => x.DisplayOrder).ToListAsync();
        }

        public async Task<PaymentMethod> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<IEnumerable<PaymentMethod>> GetById(List<Guid> listid)
        {
            return await DbSet.Where(x=> listid.Contains((Guid)x.Id)).ToListAsync();
        }

        public void Remove(PaymentMethod groupCategory)
        {
            DbSet.Remove(groupCategory);
        }

        public void Update(PaymentMethod groupCategory)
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
        public async Task<IEnumerable<PaymentMethod>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%")|| EF.Functions.Like(x.Description, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == Convert.ToInt32(item.Value));
                }
            }
            return await query.OrderBy(x => x.DisplayOrder).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
        }

        public async Task<int> FilterCount(string? keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == Convert.ToInt32(item.Value));
                }
            }
            return await query.CountAsync();
        }

        public async Task<IEnumerable<PaymentMethod>> GetListListBox(Guid? organizationId, int? status, string? keyword)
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
            return await query.OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        public void Update(IEnumerable<PaymentMethod> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<bool> IsNotBeingUsed(Guid id)
        {
            if (await DbSetPurchaseContract.AnyAsync(x => x.PaymentMethodId == id))
            {
                return false;
            }

            if (await DbSetPurchaseOrder.AnyAsync(x => x.PaymentMethodId == id))
            {
                return false;
            }

            if (await DbSetPaymentRequest.AnyAsync(x => x.PaymentMethodId == id))
            {
                return false;
            }

            if (await DbSetAdvanceRequest.AnyAsync(x => x.PaymentMethodId == id))
            {
                return false;

            }
            return true;
        }
    }
}
