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
    public class AdvanceRequestRepository : IAdvanceRequestRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceRequest> DbSet;
        protected readonly DbSet<PaymentInfomation> DbSetPaymentInfomation;
        protected readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceRequestRepository(SqlCoreContext context, ISyntaxCodeRepository syntaxCodeRepository)
        {
            Db = context;
            DbSet = Db.Set<AdvanceRequest>();
            DbSetPaymentInfomation = Db.Set<PaymentInfomation>();
            _syntaxCodeRepository = syntaxCodeRepository;
        }

        public void Add(AdvanceRequest item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<AdvanceRequest>> GetAll()
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId).ToListAsync();
        }

        public async Task<AdvanceRequest> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public async Task<IEnumerable<AdvanceRequest>> GetById(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id)).ToListAsync();
        }

        public void Remove(AdvanceRequest item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<AdvanceRequest> item)
        {
            DbSet.RemoveRange(item);
        }
        public void Update(AdvanceRequest item)
        {
            DbSet.Update(item);
        }

        public void Update(IEnumerable<AdvanceRequest> t)
        {
            DbSet.UpdateRange(t);
        }

        public async Task<AdvanceRequest> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<(IEnumerable<AdvanceRequest>, int)> Filter(string? keyword, int? paymentStatus, Guid? accountId, IFopRequest request)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Where(x => x.OrganizationId == organizationId).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || x.VendorCode.Contains(keyword) ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                EF.Functions.Like(x.Reason, $"%{keyword}%") ||
                EF.Functions.Like(x.EmployeeName, $"%{keyword}%"));
            }
            if (paymentStatus != null)
            {
                //if (paymentStatus == 0)
                //{
                //    query = query.Where(x => GetTotalPaidAmount(x.Id) == 0);
                //}
                //else if (paymentStatus == 1)
                //{
                //    query = query.Where(x => GetTotalPaidAmount(x.Id) < x.TotalRequestAmount && GetTotalPaidAmount(x.Id) != 0);
                //}
                //else if(paymentStatus == 2)
                //{
                //    query = query.Where(x => GetTotalPaidAmount(x.Id) == x.TotalRequestAmount && GetTotalPaidAmount(x.Id) != 0);
                //} 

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
                           .Sum(x => x.Amount) < x.TotalAmountRequest) && (DbSetPaymentInfomation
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
                           .Sum(x => x.Amount) == x.TotalAmountRequest) && x.TotalAmountRequest != 0
                           );
                        break;
                    default:
                        break;
                }
            }
            if (accountId != null)
            {
                query = query.Where(x => x.EmployeeId.Equals(accountId));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }


        public async Task<IEnumerable<AdvanceRequest>> GetListCbx(int? status)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId && (status == null || x.Status == status)).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequest>> GetByVendor(string code)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId && x.VendorCode == code).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequest>> Filter(Guid? organizationId, int? status, int? type, Guid? employeeId, string? currency)
        {
            var query = DbSet.Include(x => x.AdvanceRequestDetails).AsQueryable();

            if (organizationId != null)
            {
                query = query.Where(x => x.OrganizationId == organizationId && x.TypeAdvanceRequest == type && x.Status == status && x.EmployeeId == employeeId && x.CurrencyCode == currency && x.PayStatus == 0);
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<AdvanceRequest>> Filter(Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();

            if (filter.ContainsKey("startDate") && filter.ContainsKey("endDate"))
            {
                DateTime startDate = (DateTime)filter["startDate"];
                DateTime endDate = (DateTime)filter["endDate"];

                query = query.Where(x => x.DeliveryDate >= startDate && x.DeliveryDate <= endDate);
            }

            foreach (var item in filter)
            {
                if (item.Key.Equals("organizationId"))
                {
                    query = query.Where(x => x.OrganizationId.Equals((Guid)item.Value));
                }
                else if (item.Key.Equals("status"))
                {
                    query = query.Where(x => x.Status == (int)item.Value);
                }
                else if (item.Key.Equals("type"))
                {
                    query = query.Where(x => x.Type == (int)item.Value);
                }
                else if (item.Key.Equals("form"))
                {
                    query = query.Where(x => x.Form == (int)item.Value);
                }
                else if (item.Key.Equals("listId"))
                {
                    query = query.Where(x => ((List<Guid>)item.Value).Contains(x.Id));
                }
                else if (item.Key.Equals("listStatus"))
                {
                    query = query.Where(x => ((List<int>)item.Value).Contains(x.Status ?? -1));
                }
            }
            return await query.ToListAsync();
        }
    }
}
