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
    public class AdvanceReimbursementDetailRepository: IAdvanceReimbursementDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceReimbursementDetail> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceReimbursementDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<AdvanceReimbursementDetail>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<AdvanceReimbursementDetail>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                //query = query.Where(x => x.CreatedByName.Contains(keyword) || EF.Functions.Like(x.CreatedByName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<AdvanceReimbursementDetail>> GetAll()
        {
            return await DbSet
            //.OrderBy(x => x.SortOrder)
            .ToListAsync();
        }

        public void Add(AdvanceReimbursementDetail t)
        {
            DbSet.Add(t);
        }

        public void Add(IEnumerable<AdvanceReimbursementDetail> item)
        {
            DbSet.AddRange(item);
        }

        public void Update(AdvanceReimbursementDetail t)
        {
            DbSet.Update(t);
        }

        public void Update(IEnumerable<AdvanceReimbursementDetail> t)
        {
            DbSet.UpdateRange(t);
        }

        public void Remove(AdvanceReimbursementDetail t)
        {
            DbSet.Remove(t);
        }

        public void Remove(IEnumerable<AdvanceReimbursementDetail> item)
        {
            DbSet.RemoveRange(item);
        }

        public async Task<AdvanceReimbursementDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<IEnumerable<AdvanceReimbursementDetail>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.AdvanceReimbursementId== id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
    }
}
