using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.PO.Repository
{
    public class ReceiptGoodRepository: IReceiptGoodRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ReceiptGood> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ReceiptGoodRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ReceiptGood>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<ReceiptGood>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                //query = query.Where(x => x.CreatedByName.Contains(keyword) || EF.Functions.Like(x.CreatedByName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<ReceiptGood>> GetAll()
        {
            return await DbSet
            //.OrderBy(x => x.SortOrder)
            .ToListAsync();
        }

        public void Add(ReceiptGood t)
        {
            DbSet.Add(t);
        }

        public void Update(ReceiptGood t)
        {
            DbSet.Update(t);
        }

        public void Remove(ReceiptGood t)
        {
            DbSet.Remove(t);
        }
        public void Add(IEnumerable<ReceiptGood> t)
        {
            DbSet.AddRange(t);
        }
        public void Update(IEnumerable<ReceiptGood> t)
        {
            DbSet.UpdateRange(t);
        }

        public void Remove(IEnumerable<ReceiptGood> t)
        {
            DbSet.RemoveRange(t);
        }
        public async Task<ReceiptGood> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }
    }
}
