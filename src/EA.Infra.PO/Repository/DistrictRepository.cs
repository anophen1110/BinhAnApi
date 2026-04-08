using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.PO.Repository
{
    public class DistrictRepository : IDistrictRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<District> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public DistrictRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<District>();
        }

        public void Add(District district)
        {
            DbSet.Add(district);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<District>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<District>> Filter(string? keyword, int? status, string? stateProvinceId, int pagesize, int pageindex)
        {
            if (String.IsNullOrWhiteSpace(stateProvinceId))
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Select(x => x).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.Status ==status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => x.Code.Contains(keyword) ||
                                                   EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                   x.ShortName.Contains(keyword)
                                                   ).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                             EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                             x.ShortName.Contains(keyword)) &&
                                             x.Status == status
                                             ).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    
                }
            }
            else
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => x.StateProvinceId.Equals(new Guid(stateProvinceId))).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.Status == status && x.StateProvinceId.Equals(new Guid(stateProvinceId))).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                               EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                               x.ShortName.Contains(keyword)) &&
                                               x.StateProvinceId.Equals(new Guid(stateProvinceId))
                                               ).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                             EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                             x.ShortName.Contains(keyword)) &&
                                             x.Status == status &&
                                             x.StateProvinceId.Equals(new Guid(stateProvinceId))
                                             ).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
            }
        }
        public async Task<int> FilterCount(string? keyword, int? status, string? stateProvinceId)
        {
            if (String.IsNullOrWhiteSpace(stateProvinceId))
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Select(x => x).CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.Status == status).CountAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => x.Code.Contains(keyword) ||
                                                   EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                   x.ShortName.Contains(keyword)
                                                   ).CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                             EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                             x.ShortName.Contains(keyword)) &&
                                             x.Status == status
                                             ).CountAsync();
                    }

                }
            }
            else
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => x.StateProvinceId.Equals(new Guid(stateProvinceId))).CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.Status == status && x.StateProvinceId.Equals(new Guid(stateProvinceId))).CountAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                               EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                               x.ShortName.Contains(keyword)) &&
                                               x.StateProvinceId.Equals(new Guid(stateProvinceId))
                                               ).CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                             EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                             x.ShortName.Contains(keyword)) &&
                                             x.Status == status &&
                                             x.StateProvinceId.Equals(new Guid(stateProvinceId))
                                             ).CountAsync();
                    }
                }
            }
        }

        public Task<int> FilterCount(string? keyword, Dictionary<string, object> filter)
        {
            throw new NotImplementedException();
        }


        public async Task<IEnumerable<District>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<District> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(District district)
        {
            DbSet.Remove(district);
        }

        public void Update(District district)
        {
            DbSet.Update(district);
        }

        public async Task<IEnumerable<District>> GetAllHaveActive()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<IEnumerable<District>> GetByStateProvinceId(string? stateProvinceId)
        {
            if (String.IsNullOrEmpty(stateProvinceId))
            {
                return await DbSet.ToListAsync();
            }
            else
            {
                return await DbSet.Where(x => x.StateProvinceId.Equals(new Guid(stateProvinceId))).ToListAsync();
            }
        }

        public async Task<District> GetByCode(string? key)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code == key);
        }
    }
}
