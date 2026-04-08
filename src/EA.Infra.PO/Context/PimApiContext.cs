using EA.NetDevPack.Configuration;
using EA.NetDevPack.Context;
using EA.NetDevPack.Data;
using Flurl.Http;
using Flurl.Http.Configuration;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EA.Infra.WMS.Context
{
    public class PimApiContext
    {
        private readonly IFlurlClient _flurlClient;
        private readonly IConfiguration appConfig;
       
        public PimApiContext(IConfiguration configuration, IFlurlClientFactory flurlClientFac)
        {
            appConfig = configuration; 
            _flurlClient = flurlClientFac.Get(this.BaseUrl);
            _flurlClient.WithOAuthBearerToken(this.Token);
        }
        private EndpointApiConfig Endpoint
        {
            get
            {
                return appConfig.GetSection("EndPointApi:Pim").Get<EndpointApiConfig>();
            }
        }
        public IFlurlClient Client
        {
            get
            {
                _flurlClient.WithOAuthBearerToken(this.Token);
                return _flurlClient;
            }
        }
        public string BaseUrl
        {
            get
            {
                return Endpoint.BaseUrl;
            }
            
        }

        public string Token
        {
            get
            {
                if (!string.IsNullOrEmpty(Endpoint.AccessToken))
                {
                    return Endpoint.AccessToken;
                }

                return _token;
            }
            set
            {
                _token = value;
            }
        }

        private string _token;
    }
}
