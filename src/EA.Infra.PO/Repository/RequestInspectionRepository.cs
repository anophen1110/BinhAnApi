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
    public class RequestInspectionRepository: IRequestInspectionRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RequestInspection> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RequestInspectionRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RequestInspection>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }
        public async Task<RequestInspection> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<(IEnumerable<RequestInspection>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                //query = query.Where(x => x.CreatedByName.Contains(keyword) || EF.Functions.Like(x.CreatedByName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<RequestInspection>> GetAll()
        {
            return await DbSet
            //.OrderBy(x => x.SortOrder)
            .ToListAsync();
        }

        public void Add(RequestInspection t)
        {
            DbSet.Add(t);
        }

        public void Update(RequestInspection t)
        {
            DbSet.Update(t);
        }

        public void Remove(RequestInspection t)
        {
            DbSet.Remove(t);
        }

        public async Task<RequestInspection> GetById(Guid id)
        {
            return await DbSet.Where(x => x.Id == id).Include(x => x.RequestInspectionDetails).FirstOrDefaultAsync();
        }
    }
}
