using EA.Application.PO.DTOs;
using EA.Domain.PO.MasterModels;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Events;

public class InitWorkflowProcessEvent : Event
{
    public InitWorkflowProcessEvent()
    {
        base.MessageType = GetType().Name;
    }
    public Guid TicketId { get; set; }
    public string? TicketInfo { get; set; }
    public List<WorkflowProcessTicket>? ListTicket { get; set; }
    public Guid? OrganizationId { get; set; }
    public string? WorkflowDefinitionCode { get; set; }
    public Guid? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }
    public bool? IsTransferProcess { get; set; }
    public bool? IsInitMultiProcess { get; set; }
    public string? Files { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? Product { get; set; }
}
