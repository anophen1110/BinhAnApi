using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.WMS.Context;
using EA.NetDevPack.Context;
using Flurl.Http;
using Flurl.Http.Configuration;
using Newtonsoft.Json;

namespace EA.Infra.PO.Repository
{
    public class ProductRepository : IProductRepository
    {

        private readonly PimApiContext _apiContext;
        private readonly string Path_Get_By_CategoryRootId = "/api/product/get-by-categoryrootid";
        private readonly string Path_Get_By_List_CategoryRootId = "/api/product/get-by-list-categoryrootid";
        private readonly string Path_Get_Product_By_Code = "/api/product/get-by-code";
        private readonly string Path_Get_By_List_Product = "/api/product/paging";
        private readonly IContextUser _context;
        public ProductRepository ( PimApiContext apiContext, IFlurlClientFactory flurlClientFac, IContextUser context )
        {
            _apiContext = apiContext; _context = context;
        }

        public Task<string> GetByCategoryRootId ( Guid id )
        {
            _apiContext.Token = _context.GetToken();
            var t = _apiContext.Client.Request(Path_Get_By_CategoryRootId + "/" + id)
                                 .GetStringAsync().Result;
            return Task.FromResult(t);
        }
        public Task<string> GetByListCategoryRootId ( string id )
        {
            _apiContext.Token = _context.GetToken();
            var t = _apiContext.Client.Request(Path_Get_By_List_CategoryRootId + "/" + id)
                                 .GetStringAsync().Result;
            return Task.FromResult(t);
        }
        public async Task<Product> GetProductByCode ( string code )
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var t = _apiContext.Client.Request(Path_Get_Product_By_Code + "/" + code)
                     .GetJsonAsync<Product>().Result;
                return await Task.FromResult(t);
            }
            catch (Exception)
            {
                return null;
            }

        }
        public async Task<List<Product>> GetProductPaging ( int pageNumber, int pageSize, string order, string filter )
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var encodedOrder = !string.IsNullOrEmpty(order) ? System.Net.WebUtility.UrlEncode(order) : null;
                var encodedFilter = !string.IsNullOrEmpty(filter) ? System.Net.WebUtility.UrlEncode(filter) : null;

                var queryString = $"?PageNumber={pageNumber}&PageSize={pageSize}";
                if (encodedOrder != null)
                {
                    queryString += $"&Order={encodedOrder}";
                }
                if (encodedFilter != null)
                {
                    queryString += $"&Filter={encodedFilter}";
                }

                var requestPath = $"{Path_Get_By_List_Product}{queryString}";
                var jsonString = _apiContext.Client.Request(requestPath)
                          .GetStringAsync().Result;

                var jsonObject = JsonConvert.DeserializeObject<dynamic>(jsonString);
                var items = jsonObject.items;

                var Product = new List<Product>();

                foreach (var item in items)
                {
                    Guid? id = null;
                    Guid tmpId;
                    if (Guid.TryParse(item.id?.ToString(), out tmpId))
                        id = tmpId;

                    Guid? unitId = null;
                    Guid tmpUnitId;
                    if (Guid.TryParse(item.unitId?.ToString(), out tmpUnitId))
                        unitId = tmpUnitId;

                    var product = new Product
                    {
                        Id = id,
                        Code = item.code?.ToString(),
                        Name = item.name?.ToString(),
                        UnitId = unitId,
                        UnitCode = item.unitCode?.ToString(),
                        UnitName = item.unitName?.ToString(),
                    };

                    Product.Add(product);
                }


                return Product;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
