using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Domain.PO.MasterModels;
using EA.NetDevPack.Messaging;
using MediatR;

namespace EA.Domain.PO.Events;

public class InitWorkflowProcessQueueEvent : QueueEvent
{
    public InitWorkflowProcessQueueEvent()
    {
        base.MessageType = GetType().Name;
    }
    public Guid TicketId { get; set; }
    public string? TicketInfo { get; set; }
    public List<WorkflowProcessTicket>? ListTicket { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public string? WorkflowDefinitionCode { get; set; }
    public Boolean? IsTransferProcess { get; set; }
    public bool? IsInitMultiProcess { get; set; }
    public string? Files { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? Product { get; set; }
}
