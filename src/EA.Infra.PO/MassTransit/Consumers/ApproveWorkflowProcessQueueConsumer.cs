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

public class ApproveWorkflowProcessQueueConsumer : IConsumer<ApproveWorkflowProcessQueueEvent>
{
    private readonly ILogger<ApproveWorkflowProcessQueueEvent> _logger;
    private readonly IServiceProvider _serviceFactory;
    public ApproveWorkflowProcessQueueConsumer(ILogger<ApproveWorkflowProcessQueueEvent> logger, IServiceProvider serviceFactory)
    {
        _logger = logger;
        _serviceFactory = serviceFactory;
    }

    public async Task Consume(ConsumeContext<ApproveWorkflowProcessQueueEvent> context)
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
            OrganizationId = msg.OrganizationId,
            WorkflowTransitionId = msg.WorkflowTransitionId,
            Action = msg.Action,
            Comment = msg.Comment,
            UserId = msg.UserId,
            UserName = msg.UserName,
            CreatedBy = msg.CreatedBy,
            CreatedByName = msg.CreatedByName,
            Files = msg.Files,
            Tenant = msg.Tenant,
            Product = msg.Product
        };
        var _ = await repository.ApproveWorkflowProcess(item);
    }
}


