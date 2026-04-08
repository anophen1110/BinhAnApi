using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.Infra.WMS.Context;
using EA.NetDevPack.Context;
using EA.NetDevPack.Data;
using Flurl.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace EA.Domain.PO.Interfaces
{
    public class TaxCategoryRepository : ITaxCategoryRepository
    {
        private readonly IContextUser _context;
        private readonly PimApiContext _apiContext;
        private readonly string Path_Get_By_Tax = "/api/taxcategory/get-listbox";
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<TaxCategory> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public TaxCategoryRepository ( SqlCoreContext context, PimApiContext apiContext, IContextUser icontext )
        {
            Db = context;
            DbSet = Db.Set<TaxCategory>();
            _apiContext = apiContext; _context = icontext;

        }
        public async Task<List<TaxCategory>> GetListBox ( )
        {


            var requestPath = $"{Path_Get_By_Tax}";
            var jsonString = _apiContext.Client.Request(requestPath)
                      .GetStringAsync().Result;
            var jsonObject = JsonConvert.DeserializeObject<dynamic>(jsonString);

            var taxList = new List<TaxCategory>();
            foreach (var item in jsonObject)
            {
                var tax = new TaxCategory
                {
                    Id = Guid.Parse(item.value.ToString()),
                    Name = item.label.ToString(),
                    Code = item.key.ToString(),
                    Rate = item.rate != null ? Convert.ToDecimal(item.rate.ToString()) : (decimal?)null

                };


                taxList.Add(tax);
            }

            return taxList;
        }

        public void Add ( TaxCategory item )
        {
            DbSet.Add(item);
        }

        public void Dispose ( )
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<TaxCategory>> GetAll ( )
        {
            return await DbSet.ToListAsync();
        }

        public async Task<TaxCategory> GetById ( Guid id )
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove ( TaxCategory item )
        {
            DbSet.Remove(item);
        }

        public void Update ( TaxCategory item )
        {
            DbSet.Update(item);
        }

    }
}
