using EA.Domain.PO.Interfaces;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using Flurl.Http;
using Flurl.Http.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Results;
using Newtonsoft.Json;
using EA.Domain.PO.MasterModels;
using static MassTransit.ValidationResultExtensions;

namespace EA.Infra.PO.Repository
{
    public class CoreRepository : ICoreRepository
    {
        private readonly CoreApiContext _apiContext;
        private readonly string PATH_GET_VIEW_PERMISSION = "/api/genericresource/get-view-permission";

        private readonly IContextUser _context;
        private readonly ITokenService _tokenService;
        public CoreRepository(CoreApiContext apiContext, IFlurlClientFactory flurlClientFac, IContextUser context, ITokenService tokenService)
        {
            _apiContext = apiContext;
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<string> GetViewPermission(string productCode, string code, string OrganizationId, string Action)
        {
            _apiContext.Token = _context.GetToken();
            try
            {
                var queryString = $"?productCode={productCode}&code={code}&organizationId={OrganizationId}&type={Action}";

                var requestPath = $"{PATH_GET_VIEW_PERMISSION}{queryString}";

                var response = await _apiContext.Client.Request(requestPath).GetAsync();
                var jsonString = await response.GetStringAsync();

                return jsonString;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
