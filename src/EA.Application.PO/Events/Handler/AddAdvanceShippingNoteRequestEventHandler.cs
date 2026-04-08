
using EA.Domain.PO.Interfaces;
using MassTransit.Internals;
using MediatR;
namespace EA.Application.PO.Events.Handler;

public class AddAdvanceShippingNoteRequestEventHandler : INotificationHandler<AddAdvanceShippingNoteRequestEvent>
{

    private readonly IEventRepository eventRepository;
    /// <summary>
    /// /protected readonly IContextUser context;
    /// </summary>
    /// <param name="eventRepository"></param>
    public AddAdvanceShippingNoteRequestEventHandler(IEventRepository eventRepository)
    {
        this.eventRepository = eventRepository;
    }

    public async Task Handle(AddAdvanceShippingNoteRequestEvent notification, CancellationToken cancellationToken)
    {
        var message = new EA.Domain.PO.Events.AddAdvanceShippingNoteRequestQueueEvent();
        message.Data = notification.Data;  
        message.Tenant= notification.Tenant;
        message.Data_Zone = notification.Data_Zone; 
        message.ItemData = notification.ItemData; 
        message.Id = notification.Id; 
        _ = await eventRepository.ImportWarehouseAddAsn(message);
    }
}
