using Consul.Filtering;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.PO.Repository
{
    public class PurchaseRequestMappingOrderRepository : IPurchaseRequestMappingOrderRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseRequestMappingOrder> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseRequestMappingOrderRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseRequestMappingOrder>();
        }

        public void Add(PurchaseRequestMappingOrder productAttributeOption)
        {
            DbSet.Add(productAttributeOption);
        }
        public void Add(IEnumerable<PurchaseRequestMappingOrder> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }
        public async Task<IEnumerable<PurchaseRequestMappingOrder>> GetAll()
        {
            return await DbSet.ToListAsync();
        }
        public async Task<IEnumerable<PurchaseRequestMappingOrder>> GetByPurchaseOrder(Guid id)
        {
            return await DbSet.Where(x=> x.PurchaseOrderId == id).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseRequestMappingOrder>> GetByPurchaseProductId(List<Guid>? listId)
        {
            if (listId != null)
            {
                return await DbSet.Where(x=> listId.Contains((Guid)x.PurchaseProductId)).ToListAsync();
            }
            return null;
        }
        public async Task<IEnumerable<PurchaseRequestMappingOrder>> GetByPurchaseRequestId(List<Guid>? listId)
        {
            if (listId != null)
            {
                return await DbSet.Where(x=> listId.Contains((Guid)x.PurchaseRequestId)).ToListAsync();
            }
            return null;
        }
        public async Task<IEnumerable<PurchaseRequestMappingOrder>> GetByListPurchaseOrderId(string listId)
        {
            return await DbSet.Where(x=> listId.Contains(x.PurchaseProductId.ToString())).ToListAsync();
        }

        public async Task<PurchaseRequestMappingOrder> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }
        public async Task<PurchaseRequestMappingOrder> GetByProductId(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(PurchaseRequestMappingOrder productAttributeOption)
        {
            DbSet.Remove(productAttributeOption);
        }
        public void Remove(IEnumerable<PurchaseRequestMappingOrder> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(PurchaseRequestMappingOrder productAttributeOption)
        {
            DbSet.Update(productAttributeOption);
        }
        public void Update(IEnumerable<PurchaseRequestMappingOrder> t)
        {
            DbSet.UpdateRange(t);
        }
    }
}
