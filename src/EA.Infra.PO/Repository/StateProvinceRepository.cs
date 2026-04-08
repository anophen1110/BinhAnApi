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
    public class StateProvinceRepository : IStateProvinceRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<StateProvince> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public StateProvinceRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<StateProvince>();
        }

        public void Add(StateProvince stateProvince)
        {
            DbSet.Add(stateProvince);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public Task<IEnumerable<StateProvince>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<StateProvince>> Filter(string? keyword, int? status, string? countryId, int pagesize, int pageindex)
        {
            if (string.IsNullOrWhiteSpace(countryId))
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
                        return await DbSet.Where(x => (x.Code.Contains(keyword) || 
                        EF.Functions.Like(x.Name, $"%{keyword}%") || 
                        x.ShortName.Contains(keyword)) && x.Status == status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    if(status == null)
                    {
                        return await DbSet.Where(x => x.CountryId.Equals(new Guid(countryId))).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.CountryId.Equals(new Guid(countryId)) && x.Status == status).Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                    EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                    x.ShortName.Contains(keyword)) &&
                                                    x.CountryId.Equals(new Guid(countryId)))
                                                    .Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                  EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                  x.ShortName.Contains(keyword)) &&
                                                  x.Status == status &&
                                                  x.CountryId.Equals(new Guid(countryId)))
                                                  .Skip((pageindex - 1) * pagesize).Take(pagesize).ToListAsync();

                    }
                }
            }
        }
        public Task<int> FilterCount(string? keyword, Dictionary<string, object> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<int> FilterCount(string? keyword, int? status, string? countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId))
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
                        return await DbSet.Where(x => x.CountryId.Equals(new Guid(countryId))).CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => x.CountryId.Equals(new Guid(countryId)) && x.Status == status).CountAsync();
                    }
                }
                else
                {
                    if (status == null)
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                    EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                    x.ShortName.Contains(keyword)) &&
                                                    x.CountryId.Equals(new Guid(countryId)))
                                                    .CountAsync();
                    }
                    else
                    {
                        return await DbSet.Where(x => (x.Code.Contains(keyword) ||
                                                  EF.Functions.Like(x.Name, $"%{keyword}%") ||
                                                  x.ShortName.Contains(keyword)) &&
                                                  x.Status == status &&
                                                  x.CountryId.Equals(new Guid(countryId)))
                                                  .CountAsync();

                    }
                }
            }
        }

        public async Task<IEnumerable<StateProvince>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<StateProvince> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(StateProvince stateProvince)
        {
            DbSet.Remove(stateProvince);
        }

        public void Update(StateProvince stateProvince)
        {
            DbSet.Update(stateProvince);
        }

        public async Task<IEnumerable<StateProvince>> GetAllHaveActive()
        {
            return await DbSet.Where(x => x.Status == 1).ToListAsync();
        }

        public async Task<IEnumerable<StateProvince>> GetByCountryId(string? countryId)
        {
            if (String.IsNullOrEmpty(countryId))
            {
                return await DbSet.ToListAsync();
            }
            else
            {
                return await DbSet.Where(x => x.CountryId.Equals(new Guid(countryId))).ToListAsync();
            }
        }

        public async Task<StateProvince> GetByCode(string? key)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code == key);
        }
    }
}
