using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EA.Domain.PO.Interfaces
{
    public class PaymentRequestRepository : IPaymentRequestRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PaymentRequest> DbSet;
        protected readonly DbSet<PaymentRequestDetail> DbSetDetail;
        protected readonly DbSet<PaymentInfomation> DbSetPaymentInfomation;
        public IUnitOfWork UnitOfWork => Db;
        public PaymentRequestRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PaymentRequest>();
            DbSetDetail = Db.Set<PaymentRequestDetail>();
            DbSetPaymentInfomation = Db.Set<PaymentInfomation>();
        }

        public void Add(PaymentRequest item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PaymentRequest>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PaymentRequest> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(PaymentRequest item)
        {
            DbSet.Remove(item);
        }

        public void Update(PaymentRequest item)
        {
            DbSet.Update(item);
        }

        public async Task<PaymentRequest> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }

        public async Task<(IEnumerable<PaymentRequest>, int)> Filter(string? keyword, int? paymentStatus, Guid? vendorId, Guid? accountId, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) ||
                EF.Functions.Like(x.CurrencyName, $"%{keyword}%") ||
                x.CurrencyCode.Contains(keyword) ||
                x.VendorCode.Contains(keyword) ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                x.EmployeeCode.Contains(keyword) ||
                EF.Functions.Like(x.EmployeeName, $"%{keyword}%"));
            }
            if (paymentStatus != null)
            {                
                switch (paymentStatus)
                {
                    case 0:
                        query = query.Where(x =>
                            (DbSetPaymentInfomation
                            .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 2)
                            .Sum(x => x.Amount ?? 0) -
                            DbSetPaymentInfomation
                            .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 1)
                            .Sum(x => x.Amount) == 0)
                            );
                        break;
                    case 1:
                        query = query.Where(x =>
                           (DbSetPaymentInfomation
                           .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 2)
                           .Sum(x => x.Amount ?? 0) -
                           DbSetPaymentInfomation
                           .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 1)
                           .Sum(x => x.Amount) < x.TotalRequestAmount) && (DbSetPaymentInfomation
                           .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 2)
                           .Sum(x => x.Amount ?? 0) -
                           DbSetPaymentInfomation
                           .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 1)
                           .Sum(x => x.Amount) != 0)
                           );
                        break;
                    case 2:
                        query = query.Where(x =>
                           (DbSetPaymentInfomation
                           .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 2)
                           .Sum(x => x.Amount ?? 0) -
                           DbSetPaymentInfomation
                           .Where(p => p.RecordId == x.Id && p.Status == 2 && p.Type == 1)
                           .Sum(x => x.Amount) == x.TotalRequestAmount) && x.TotalRequestAmount != 0
                           );
                        break;
                    default:
                        break;
                }
            }

            if (vendorId != null)
            {
                query = query.Where(x => x.VendorId == vendorId);
            }
            if (accountId != null)
            {
                query = query.Where(x => x.EmployeeId.Equals(accountId));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<PaymentRequest>> GetListCbx(int? status)
        {
            var query = DbSet.AsQueryable();
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PaymentRequest>> GetByOrderId(Guid id)
        {
            var query = DbSetDetail.Where(x => x.PurchaseOrderId == id).Include(x => x.PaymentRequest).ThenInclude(x => x.PaymentMethod).Select(x => x.PaymentRequest);
            return await query.ToListAsync();
        }
    }
}
