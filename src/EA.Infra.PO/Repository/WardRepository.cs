using Consul;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.PO.Repository
{
    public class WardRepository : IWardRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Ward> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public WardRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Ward>();
        }

        public void Add(Ward ward)
        {
            DbSet.Add(ward);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public Task<IEnumerable<Ward>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Ward>> Filter(string? keyword, int? status, string? districtId, int pagesize, int pageindex)
        {
            if (string.IsNullOrWhiteSpace(districtId))
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Select(x => x).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.Status == status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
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
                        return await DbSet.Where(x => (x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") || x.ShortName.Contains(keyword)) && x.Status == status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => x.DistrictId.Equals(new Guid(districtId))).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.DistrictId.Equals(new Guid(districtId)) && x.Status == status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                    EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                    x.ShortName.Contains(keyword)) &&
                                                    x.DistrictId.Equals(new Guid(districtId)))
                                                    .Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                  EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                  x.ShortName.Contains(keyword)) &&
                                                  x.Status == status &&
                                                  x.DistrictId.Equals(new Guid(districtId)))
                                                  .Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();

                    }
                }
            }
        }
        public Task<int> FilterCount(string? keyword, Dictionary<string, object> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<int> FilterCount(string? keyword, int? status, string? districtId)
        {
            if (string.IsNullOrWhiteSpace(districtId))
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
                        return await DbSet.Where(x => (x.Code.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%") || x.ShortName.Contains(keyword)) && x.Status == status).CountAsync();
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => x.DistrictId.Equals(new Guid(districtId))).CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.DistrictId.Equals(new Guid(districtId)) && x.Status == status).CountAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                    EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                    x.ShortName.Contains(keyword)) &&
                                                    x.DistrictId.Equals(new Guid(districtId)))
                                                    .CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                  EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                  x.ShortName.Contains(keyword)) &&
                                                  x.Status == status &&
                                                  x.DistrictId.Equals(new Guid(districtId)))
                                                  .CountAsync();

                    }
                }
            }
        }

        public async Task<IEnumerable<Ward>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Ward> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(Ward ward)
        {
            DbSet.Remove(ward);
        }

        public void Update(Ward ward)
        {
            DbSet.Update(ward);
        }

        public async Task<IEnumerable<Ward>> GetAllHaveActive()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<IEnumerable<Ward>> GetByDistrictId(string? districtId)
        {
            if (String.IsNullOrEmpty(districtId))
            {
                return await DbSet.ToListAsync();
            }
            else
            {
                return await DbSet.Where(x => x.DistrictId.Equals(new Guid(districtId))).ToListAsync();
            }
        }

        public async Task<Ward> GetByCode(string? key)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code == key);
        }
    }
}
