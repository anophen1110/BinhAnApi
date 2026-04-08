
using EA.Application.PO.Events;
using EA.Domain.PO.Interfaces;
using MassTransit.Internals;
using MediatR;
namespace EA.Application.PO.Events.Handler;

public class InitWorkflowProcessEventHandler : INotificationHandler<InitWorkflowProcessEvent>
{

    private readonly IEventRepository eventRepository;
    /// <summary>
    /// /protected readonly IContextUser context;
    /// </summary>
    /// <param name="eventRepository"></param>
    public InitWorkflowProcessEventHandler(IEventRepository eventRepository)
    {
        this.eventRepository = eventRepository;
    }

    public async Task Handle(InitWorkflowProcessEvent workflowProcess, CancellationToken cancellationToken)
    {
        var message = new EA.Domain.PO.Events.InitWorkflowProcessQueueEvent();
        message.Tenant = workflowProcess.Tenant;
        message.Data = workflowProcess.Data;
        message.Data_Zone = workflowProcess.Data_Zone;
        message.AggregateId = workflowProcess.AggregateId;
        message.TicketId = workflowProcess.TicketId;
        message.TicketInfo = workflowProcess.TicketInfo;
        message.ListTicket = workflowProcess.ListTicket;
        message.OrganizationId = workflowProcess.OrganizationId;
        message.CreatedBy = workflowProcess.CreatedBy;
        message.CreatedByName = workflowProcess.CreatedByName;
        message.WorkflowDefinitionCode = workflowProcess.WorkflowDefinitionCode;
        message.IsTransferProcess = workflowProcess.IsTransferProcess;
        message.IsInitMultiProcess = workflowProcess.IsInitMultiProcess;
        message.Files = workflowProcess.Files;
        message.UserId = workflowProcess.UserId;
        message.UserName = workflowProcess.UserName;
        message.Product = workflowProcess.Product;
        _ = await eventRepository.InitWorkflowProcess(message);
    }
}
