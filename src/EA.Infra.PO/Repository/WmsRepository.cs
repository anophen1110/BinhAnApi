using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using FluentValidation.Results;
using Flurl.Http;
using Flurl.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EA.Infra.PO.Repository
{
    public class WmsRepository : IWmsRepository
    {
      
        private readonly WmsApiContext _apiContext;
        private readonly string PATH_ADD_ASN = "/api/advanceShippingNote/add-ext";
        private readonly IContextUser _context;
        private readonly ITokenService _tokenService;

        public WmsRepository(WmsApiContext apiContext, IContextUser context, ITokenService tokenService)
        {
            _apiContext = apiContext;
            _context = context;
            _tokenService = tokenService;
        }

        public Task<dynamic> ImportWarehouseAddAsn(AddAdvanceShippingNoteRequest request)
        {
            _apiContext.Token = _context.GetToken();
            var t = _apiContext.Client.Request(PATH_ADD_ASN).PostJsonAsync(request).ReceiveJson()   ;
            return t;
        }
        public async Task<ValidationResult> ImportWarehouseAddAsnEndPoint(AddAdvanceShippingNoteRequest request)
        {
            var token = _tokenService.BuildTenantToken(_apiContext.Endpoint.JwtKey, _apiContext.Endpoint.JwtIssuer, _apiContext.Endpoint.JwtAudience, _context.Tenant, _context.Data, _context.Data_Zone);
            _apiContext.Token = token;
            var response = await _apiContext.Client.Request(PATH_ADD_ASN).PostJsonAsync(request);
            var responseContent = await response.ResponseMessage.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<ValidationResult>(responseContent) ?? new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("Id", "error") } };
        }
    }
}
