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
    public class AdvanceReimbursementRepository: IAdvanceReimbursementRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceReimbursement> DbSet;
        protected readonly ISyntaxCodeRepository _syntaxCodeRepository;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceReimbursementRepository(SqlCoreContext context, ISyntaxCodeRepository syntaxCodeRepository)
        {
            Db = context;
            DbSet = Db.Set<AdvanceReimbursement>();
            _syntaxCodeRepository = syntaxCodeRepository;
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<(IEnumerable<AdvanceReimbursement>, int)> Filter(string? keyword, IFopRequest request)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Where(x => x.OrganizationId == organizationId).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Code, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<AdvanceReimbursement>> GetAll()
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            return await DbSet.Where(x => x.OrganizationId == organizationId).ToListAsync();
        }

        public async Task<IEnumerable<AdvanceReimbursement>> GetListListBox(int? status, string? keyword)
        {
            var organizationId = await _syntaxCodeRepository.GetOrganization();
            var query = DbSet.Where(x => x.OrganizationId == organizationId).AsQueryable();
            if (!String.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || EF.Functions.Like(x.Note, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.OrderBy(x => x.CreatedDate).Take(100).ToListAsync();
        }

        public void Add(AdvanceReimbursement t)
        {
            DbSet.Add(t);
        }

        public void Update(AdvanceReimbursement t)
        {
            DbSet.Update(t);
        }

        public void Remove(AdvanceReimbursement t)
        {
            DbSet.Remove(t);
        }

        public async Task<AdvanceReimbursement> GetById(Guid id)
        {
            return await DbSet.Include(x => x.AdvanceReimbursementDetails).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
