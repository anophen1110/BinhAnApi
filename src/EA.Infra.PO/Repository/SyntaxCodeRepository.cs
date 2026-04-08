using EA.Domain.PO.Interfaces;
using EA.Domain.PO.QueryModels;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using Flurl.Http;
using Flurl.Http.Configuration;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.PO.Repository
{
    public class SyntaxCodeRepository : ISyntaxCodeRepository
    {
      
        private readonly MasterApiContext _apiContext;
        private readonly string PATH_GET_CODE = "/api/codesyntax/get-code";
        private readonly string PATH_USE_CODE = "/api/codesyntax/usecode";
        private readonly string PATH_GET_ORGANIZATION = "/api/accountlog/get-organization";
        private readonly IContextUser _context;
        public SyntaxCodeRepository(MasterApiContext apiContext, IContextUser context)
        {
            _apiContext = apiContext;
            _context = context;
        }


        public Task<string> GetCode(string syntax, int use)
        {
            _apiContext.Token = _context.GetToken();
            var t = _apiContext.Client.Request(PATH_GET_CODE)
                                 .SetQueryParam("$syntaxCode", syntax)
                                 .SetQueryParam("$status", use)
                                 .GetJsonAsync().Result;
            return Task.FromResult(t.code);
        }

        public Task<int> UseCode(string syntax, string code)
        {
            _apiContext.Token = _context.GetToken();
            var t = _apiContext.Client.Request(PATH_USE_CODE)
                             .SetQueryParam("syntax", syntax)
                             .SetQueryParam("code", code)
                             .PostAsync().Result;
            return Task.FromResult(t.StatusCode);
        }

        public Task<Guid> GetOrganization()
        {
            _apiContext.Token = _context.GetToken();
            var t = _apiContext.Client.Request(PATH_GET_ORGANIZATION).GetStringAsync().Result;
            return Task.FromResult(Guid.Parse(JsonConvert.DeserializeObject<string>(t)));
        }
    }
}
