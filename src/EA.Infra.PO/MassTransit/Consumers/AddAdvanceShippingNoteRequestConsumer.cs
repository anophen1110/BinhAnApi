using MassTransit;
using Microsoft.Extensions.Logging;
using EA.NetDevPack.Messaging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using EA.Domain.PO.Events;
using EA.NetDevPack.Context;
using EA.Domain.PO.Interfaces;

namespace EA.Infra.PO
{
    public class AddAdvanceShippingNoteRequestConsumer : IConsumer<AddAdvanceShippingNoteRequestQueueEvent>
    {
        private readonly IServiceProvider _serviceFactory;

        public AddAdvanceShippingNoteRequestConsumer( IServiceProvider serviceFactory)
        {
            _serviceFactory = serviceFactory;
        }

        public async Task Consume(ConsumeContext<AddAdvanceShippingNoteRequestQueueEvent> context)
        {
            var msg = context.Message;
            var contextUser = _serviceFactory.GetService(typeof(IContextUser)) as IContextUser;
            contextUser.SetEnvTenant(msg.Tenant, msg.Data_Zone, msg.Data);
            var repository = _serviceFactory.GetService(typeof(IWmsRepository)) as IWmsRepository;
            var importWarehouserepository = _serviceFactory.GetService(typeof(IImportWarehouseRepository)) as IImportWarehouseRepository;
            var rs = await repository.ImportWarehouseAddAsnEndPoint(msg.ItemData);
            await Task.CompletedTask;
        }
        
    }
    
}
