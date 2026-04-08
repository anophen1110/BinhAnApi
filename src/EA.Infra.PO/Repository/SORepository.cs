
using Consul;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using FluentValidation.Results;
using Flurl.Http;
using Flurl.Http.Configuration;
using Newtonsoft.Json;

namespace EA.Infra.PO.Repository
{
    public class SORepository : ISORepository
    {

        private readonly SOApiContext _apiContext;
        private readonly string PATH_UPDATE_QUANTITY_PURCHASED = "/api/requestpurchase/update-quantity-purchased";
        private readonly IContextUser _context;
        public SORepository(SOApiContext apiContext, IFlurlClientFactory flurlClientFac, IContextUser context)
        {
            _apiContext = apiContext; _context = context;
        }

        public async Task<ValidationResult> UpdateQuantityPurchased(PurchaseRequestUpdateQuantityRequest t)
        {
            _apiContext.Token = _context.GetToken();
            var response = await _apiContext.Client.Request(PATH_UPDATE_QUANTITY_PURCHASED).PostJsonAsync(t);
            var responseContent = await response.ResponseMessage.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<ValidationResult>(responseContent) ?? new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("Id", "error") } };

        }
    }
}
