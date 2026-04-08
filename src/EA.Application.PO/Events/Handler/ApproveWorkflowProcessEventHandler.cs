
using EA.Application.PO.Events;
using EA.Domain.PO.Interfaces;
using MassTransit.Internals;
using MediatR;
namespace EA.Application.PO.Events.Handler;

public class ApproveWorkflowProcessEventHandler : INotificationHandler<ApproveWorkflowProcessEvent>
{

    private readonly IEventRepository eventRepository;
    /// <summary>
    /// /protected readonly IContextUser context;
    /// </summary>
    /// <param name="eventRepository"></param>
    public ApproveWorkflowProcessEventHandler(IEventRepository eventRepository)
    {
        this.eventRepository = eventRepository;
    }

    public async Task Handle(ApproveWorkflowProcessEvent workflowProcess, CancellationToken cancellationToken)
    {
        var message = new EA.Domain.PO.Events.ApproveWorkflowProcessQueueEvent();
        message.Tenant = workflowProcess.Tenant;
        message.Data = workflowProcess.Data;
        message.Data_Zone = workflowProcess.Data_Zone;
        message.AggregateId = workflowProcess.AggregateId;
        message.TicketId = workflowProcess.TicketId;
        message.TicketInfo = workflowProcess.TicketInfo;
        message.OrganizationId = workflowProcess.OrganizationId;
        message.WorkflowTransitionId = workflowProcess.WorkflowTransitionId;
        message.Action = workflowProcess.Action;
        message.Comment = workflowProcess.Comment;
        message.UserId = workflowProcess.UserId;
        message.UserName = workflowProcess.UserName;
        message.CreatedBy = workflowProcess.CreatedBy;
        message.CreatedByName = workflowProcess.CreatedByName;
        message.Files = workflowProcess.Files;
        message.Product = workflowProcess.Product;
        _ = await eventRepository.ApproveWorkflowProcess(message);
    }
}
