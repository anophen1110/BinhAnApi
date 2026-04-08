using EA.Domain.PO.Events;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using MassTransit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EA.Infra.PO.MassTransit.Consumers;


public class ReportStoreLoadNowConsumer : IConsumer<ReportStoreLoadNowQueueEvent>
{
    private readonly ILogger<ReportStoreLoadNowQueueEvent> _loggerReportStoreLoadNowQueueEvent;
    private readonly IServiceProvider _serviceFactory;
    public ReportStoreLoadNowConsumer(IServiceProvider serviceFactory,
        ILogger<ReportStoreLoadNowQueueEvent> loggerReportStoreLoadNowQueueEvent)
    {
        _serviceFactory = serviceFactory;
        _loggerReportStoreLoadNowQueueEvent=loggerReportStoreLoadNowQueueEvent;
    }
    public async Task Consume(ConsumeContext<ReportStoreLoadNowQueueEvent> context)
    {
        try
        {
            var msg = context.Message;
            _loggerReportStoreLoadNowQueueEvent.LogInformation(GetType().Name + JsonConvert.SerializeObject(msg));
            var contextUser = _serviceFactory.GetService(typeof(IContextUser)) as IContextUser;
            contextUser.SetEnvTenant(msg.Tenant, msg.Data_Zone, msg.Data);
            var repository = _serviceFactory.GetService(typeof(IPOContextProcedures)) as IPOContextProcedures;
            await repository.ReportStoreLoadNowAsync(msg.DataPara, msg.StoreName);
        }
        catch (Exception ex)
        {
            _loggerReportStoreLoadNowQueueEvent.LogError(ex, "ReportStoreLoadNowQueueEvent error");
        }

    }
}


