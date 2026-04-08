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
    public class RequestInspectionDetailRepository: IRequestInspectionDetailRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RequestInspectionDetail> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RequestInspectionDetailRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RequestInspectionDetail>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<RequestInspectionDetail>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                //query = query.Where(x => x.CreatedByName.Contains(keyword) || EF.Functions.Like(x.CreatedByName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<RequestInspectionDetail>> GetAll()
        {
            return await DbSet
            //.OrderBy(x => x.SortOrder)
            .ToListAsync();
        }

        public void Add(RequestInspectionDetail t)
        {
            DbSet.Add(t);
        }

        public void Update(RequestInspectionDetail t)
        {
            DbSet.Update(t);
        }

        public void Remove(RequestInspectionDetail t)
        {
            DbSet.Remove(t);
        }

        public void Add(IEnumerable<RequestInspectionDetail> t)
        {
            DbSet.AddRange(t);
        }
        public void Update(IEnumerable<RequestInspectionDetail> t)
        {
            DbSet.UpdateRange(t);
        }

        public void Remove(IEnumerable<RequestInspectionDetail> t)
        {
            DbSet.RemoveRange(t);
        }
        public async Task<RequestInspectionDetail> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }
    }
}
