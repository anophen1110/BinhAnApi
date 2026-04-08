using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Infra.PO.Repository
{
    public class OrderMappingContractRepository : IOrderMappingContractRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<OrderMappingContract> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public OrderMappingContractRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<OrderMappingContract>();
        }

        public void Add(OrderMappingContract t)
        {
            DbSet.Add(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<OrderMappingContract>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<OrderMappingContract> GetById(Guid id)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<IEnumerable<OrderMappingContract>> GetListById(Guid id, int? type)
        {
            return await DbSet.Where(x => (x.OrderId == id || x.ContractId == id) && (type == null || x.Type == type)).ToListAsync();
        }

        public void Remove(OrderMappingContract t)
        {
            DbSet.Remove(t);
        }

        public void Update(OrderMappingContract t)
        {
            DbSet.Update(t);
        }
        public void Remove(IEnumerable<OrderMappingContract> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(IEnumerable<OrderMappingContract> t)
        {
            DbSet.UpdateRange(t);
        }
        public void Add(IEnumerable<OrderMappingContract> t)
        {
            DbSet.AddRange(t);
        }
    }

}
