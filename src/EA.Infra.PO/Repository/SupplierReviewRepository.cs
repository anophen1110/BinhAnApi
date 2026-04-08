using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Infra.PO.Repository
{
    public class SupplierReviewRepository : ISupplierReviewRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<SupplierReview> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public SupplierReviewRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<SupplierReview>();
        }

        public void Add(SupplierReview t)
        {
            DbSet.Add(t);
        }

       
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<SupplierReviewPaging>, int)> Filter(string keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => EF.Functions.Like(x.Name, $"%{keyword}%") || EF.Functions.Like(x.Description, $"%{keyword}%"));
            }
            var newquery = query.Select(x => new SupplierReviewPaging()
            {
                CreatedBy= x.CreatedBy,
                CreatedByName= x.CreatedByName,
                CreatedDate= x.CreatedDate,
                Description= x.Description,
                EndDate= x.EndDate,
                EvaluationsType= x.EvaluationsType,
                File=x.File,
                Id= x.Id,
                Month = x.Month,
                Name= x.Name,
                Quarterly= x.Quarterly,
                StartDate= x.StartDate,
                Status= x.Status,
                UpdatedBy= x.UpdatedBy,
                UpdatedByName= x.UpdatedByName,
                UpdatedDate= x.UpdatedDate,
                Year= x.Year,
                EvaluationsTypeString = x.EvaluationsType == 1 ? ("Tháng " + x.Month + " năm " + x.Year) :
                     x.EvaluationsType == 2 ? ("Quý " + x.Quarterly+ " năm " + x.Year) :
                      x.EvaluationsType == 3 ? ("Năm " + x.Year) : 
                      x.EvaluationsType == 4 ? (x.StartDate.Value.Day + "/" + x.StartDate.Value.Month + "/" + x.StartDate.Value.Year + " - " + x.EndDate.Value.Day + "/" + x.EndDate.Value.Month + "/" + x.EndDate.Value.Year) : ""
            });

            var (filtered, totalCount) = newquery.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<SupplierReview>> Filter(string keyword, Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            foreach (var item in filter)
            {
                if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == (int)item.Value);
                }
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<SupplierReview>> GetAll()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<SupplierReview> GetById(Guid id)
        {
            return await DbSet.Include(x => x.SupplierReviewsDetails).FirstOrDefaultAsync(x => x.Id == id);
        }

        public void Remove(SupplierReview t)
        {
            DbSet.Remove(t);
        }

        public void Update(SupplierReview t)
        {
            DbSet.Update(t);
        }

        public void Add(IEnumerable<SupplierReview> t)
        {
            DbSet.AddRange(t);
        }

        public void Update(IEnumerable<SupplierReview> t)
        {
            DbSet.UpdateRange(t);
        }

        public async Task<IEnumerable<SupplierReview>> Filter(IEnumerable<Guid> ids)
        {
            return await DbSet.Where(x => ids.Contains(x.Id)).ToListAsync();
        }

        public void Remove(IEnumerable<SupplierReview> t)
        {
            DbSet.RemoveRange(t);
        }

        public async Task<IEnumerable<SupplierReview>> Filter(Guid? id)
        {
            return await DbSet.Where(x => x.Id == id).ToListAsync();
        }

        public void UpdateField(IEnumerable<SupplierReview> t)
        {
            foreach(var x in t)
            {
                Db.Entry(x).Property(x => x.Name).IsModified = true;
            }
        }
    }
}
