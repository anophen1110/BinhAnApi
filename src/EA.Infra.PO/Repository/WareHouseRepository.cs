using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.Infra.WMS.Context;
using EA.NetDevPack.Context;
using EA.NetDevPack.Data;
using Flurl.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Text.Json.Nodes;

namespace EA.Domain.PO.Interfaces
{
    public class WareHouseRepository : IWareHouseRepository
    {
        private readonly IContextUser _context;
        private readonly PimApiContext _apiContext;
        private readonly string Path_Get_By_WareHouse = "/api/warehouse/get-listbox";
        public WareHouseRepository( PimApiContext apiContext, IContextUser icontext)
        {
            _apiContext = apiContext; _context = icontext;

        }
        public async Task<List<WareHouse>> GetListBox()
        {


            var requestPath = $"{Path_Get_By_WareHouse}";
            var jsonString = _apiContext.Client.Request(requestPath)
                      .GetStringAsync().Result;
            var jsonObject = JsonConvert.DeserializeObject<dynamic>(jsonString);

            var taxList = new List<WareHouse>();
            foreach (var item in jsonObject)
            {
                var tax = new WareHouse
                {
                    Id = Guid.Parse(item.value.ToString()),
                    Name = item.label.ToString(),
                    Code = item.key.ToString()

                };


                taxList.Add(tax);
            }

            return taxList;
        }

    

    }
}
