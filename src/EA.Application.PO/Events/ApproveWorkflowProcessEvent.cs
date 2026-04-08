using EA.Application.PO.DTOs;
using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Events;

public class ApproveWorkflowProcessEvent : Event
{
    public ApproveWorkflowProcessEvent()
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
