using EA.Domain.PO.Events;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.MasterModels;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using MassTransit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EA.Infra.PO.MassTransit.Consumers;

public class InitWorkflowProcessQueueConsumer : IConsumer<InitWorkflowProcessQueueEvent>
{
    private readonly ILogger<InitWorkflowProcessQueueEvent> _logger;
    private readonly IServiceProvider _serviceFactory;
    public InitWorkflowProcessQueueConsumer(ILogger<InitWorkflowProcessQueueEvent> logger, IServiceProvider serviceFactory)
    {
        _logger = logger;
        _serviceFactory = serviceFactory;
    }

    public async Task Consume(ConsumeContext<InitWorkflowProcessQueueEvent> context)
    {
        var msg = context.Message;
        _logger.LogInformation(GetType().Name + JsonConvert.SerializeObject(msg));
        var contextUser = _serviceFactory.GetService(typeof(IContextUser)) as IContextUser;
        contextUser.SetEnvTenant(msg.Tenant, msg.Data_Zone, msg.Data);
        var repository = _serviceFactory.GetService(typeof(IWorkflowRepository)) as IWorkflowRepository;
        var item = new WorkflowProcess()
        {
            TicketId = msg.TicketId,
            TicketInfo = msg.TicketInfo,
            ListTicket = msg.ListTicket,
            OrganizationId = msg.OrganizationId,
            CreatedBy = msg.CreatedBy,
            CreatedByName = msg.CreatedByName,
            WorkflowDefinitionCode = msg.WorkflowDefinitionCode,
            IsTransferProcess = msg.IsTransferProcess,
            IsInitMultiProcess = msg.IsInitMultiProcess,
            Files = msg.Files,
            UserId = msg.UserId,
            UserName = msg.UserName,
            Tenant = msg.Tenant,
            Product = msg.Product
        };
        var _ = await repository.InitWorkflowProcess(item);
    }
}


