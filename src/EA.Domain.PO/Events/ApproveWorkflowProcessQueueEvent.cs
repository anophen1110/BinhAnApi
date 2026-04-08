using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.NetDevPack.Messaging;
using MediatR;

namespace EA.Domain.PO.Events;

public class ApproveWorkflowProcessQueueEvent : QueueEvent
{
    public ApproveWorkflowProcessQueueEvent()
    {
        base.MessageType = GetType().Name;
    }
    public Guid TicketId { get; set; }
    public string? TicketInfo { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid? WorkflowTransitionId { get; set; }
    public string? Action { get; set; }
    public string? Comment { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public Guid? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public string? Files { get; set; }
    public string? Product { get; set; }
}
