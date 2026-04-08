
using EA.Application.PO.Events;
using EA.Domain.PO.Events;
using EA.Domain.PO.Interfaces;
using MassTransit.Internals;
using MediatR;
namespace EA.Application.PO.Events.Handler;

public class ReportStoreLoadNowQueueHandler : INotificationHandler<ReportStoreLoadNowEvent>
{

    private readonly IEventRepository eventRepository;
    /// <summary>
    /// /protected readonly IContextUser context;
    /// </summary>
    /// <param name="eventRepository"></param>
    public ReportStoreLoadNowQueueHandler(IEventRepository eventRepository)
    {
        this.eventRepository = eventRepository;
    }

    public async Task Handle(ReportStoreLoadNowEvent notification, CancellationToken cancellationToken)
    {
        var message = new EA.Domain.PO.Events.ReportStoreLoadNowQueueEvent();
        message.Tenant = notification.Tenant;
        message.Data = notification.Data;
        message.Data_Zone = notification.Data_Zone;
        message.DataPara = notification.DataPara;
        message.StoreName = notification.StoreName;
        _ = await eventRepository.ReportStoreLoadNow(message);
    }
}
