using EA.NetDevPack.Messaging;

namespace EA.Application.PO.Events;

public class ReportStoreEvent : Event
{
    public ReportStoreEvent()
    {
        base.MessageType = GetType().Name;
    }
    public Guid? Id { set; get; }
    public string StoreName { set; get; }

}
public class ReportStoreLoadNowEvent : Event
{
    public ReportStoreLoadNowEvent()
    {
        base.MessageType = GetType().Name; 
    }
    public string? DataPara { set; get; }
    public string StoreName { set; get; }

}