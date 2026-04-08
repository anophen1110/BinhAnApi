using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.NetDevPack.Messaging;
using MediatR;

namespace EA.Domain.PO.Events;

public class ReportStoreQueueEvent : QueueEvent
{
    public ReportStoreQueueEvent()
    {
        base.MessageType = GetType().Name;
    }
    public Guid? Id { set; get; }
    public string StoreName { set; get; }

}
public class ReportStoreLoadNowQueueEvent : QueueEvent
{
    public ReportStoreLoadNowQueueEvent()
    {
        base.MessageType = GetType().Name;
    }
    public string? DataPara { set; get; }
    public string StoreName { set; get; }

}
