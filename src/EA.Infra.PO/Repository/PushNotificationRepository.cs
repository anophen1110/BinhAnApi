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

namespace EA.Infra.PO.Repository
{
    public class PushNotificationRepository : IPushNotificationRepository
    {
        private readonly MasterApiContext _apiContext;
        private const string PATH_SEND_NOTIFICATION = "/api/notification/send";
        private readonly IContextUser _context;
        private readonly ITokenService _tokenService;
        public PushNotificationRepository(MasterApiContext apiContext, IFlurlClientFactory flurlClientFac, IContextUser context, ITokenService tokenService)
        {
            _apiContext = apiContext;
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<ValidationResult> Send(PushNotification notification)
        {
            _apiContext.Token = _context.GetToken();

            var result = await _apiContext.Client.Request(PATH_SEND_NOTIFICATION).PostJsonAsync(notification);
            var responseContent = await result.ResponseMessage.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ValidationResult>(responseContent) ?? new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("Id", "error") } };
        }
    }
}
