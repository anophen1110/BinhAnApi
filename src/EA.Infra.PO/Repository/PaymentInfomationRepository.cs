using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentInfomationRepository : IPaymentInfomationRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentInfomation> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentInfomationRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentInfomation>();
        }

        public void Add(PaymentInfomation item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<PaymentInfomation> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PaymentInfomation>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PaymentInfomation> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }
        public async Task<IEnumerable<PaymentInfomation>> GetListById(Guid id)
        {
            return await DbSet.Where(x => x.Id == id).OrderBy(x => x.Date).Include(x => x.PaymentInfomations).ToListAsync();
        }

        public void Remove(PaymentInfomation item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PaymentInfomation> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(PaymentInfomation item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PaymentInfomation> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<PaymentInfomation>> GetByRecordId(Guid id)
        {
            return await DbSet.Where(x => x.RecordId == id).OrderBy(x => x.Date).Include(x => x.PaymentInfo).Include(x => x.PaymentInfomations).ToListAsync();
        }

        public async Task<IEnumerable<PaymentInfomation>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PaymentInfomationId == id).OrderBy(x => x.Date).ToListAsync();
        }
        public async Task<IEnumerable<PaymentInfomation>> GetByListRecordId(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains((Guid)x.RecordId)).Include(x => x.PaymentInfomations).ToListAsync();
        }
        public async Task<AmountPaymentInfomation> GetAmount(string type)
        {
            decimal thu = 0;
            decimal chi = 0;
            var month = DateTime.Now.Month;
            var year = DateTime.Now.Year;
            var query = DbSet.Where(x => x.PaymentInfomationId != null).AsQueryable();
            AmountPaymentInfomation result = new AmountPaymentInfomation();
            if (type == "Month") {
                var newquery = query.Where(x => x.Date != null && x.Date.Value.Month == month && x.Date.Value.Year == year);
                result.TongThu = newquery.Where(x => x.Type == 4 || x.Type == 5)?.Sum(x => x.Amount);
                result.TongChi = newquery.Where(x => x.Type == 1 || x.Type == 2 || x.Type == 3)?.Sum(x => x.Amount);
            }
            return result;
        }
        public async Task<(IEnumerable<PaymentInfomation>, int)> Filter(string? keyword,  IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) ||
                EF.Functions.Like(x.RecordCode, $"%{keyword}%") ||
                EF.Functions.Like(x.VendorCode, $"%{keyword}%") ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                EF.Functions.Like(x.EmployeeName, $"%{keyword}%"));
            }
            
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

    }
}