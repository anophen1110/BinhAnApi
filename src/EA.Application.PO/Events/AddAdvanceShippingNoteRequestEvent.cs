using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using MediatR;

namespace EA.Application.PO.Events;

public class AddAdvanceShippingNoteRequestEvent : Event
{

    public AddAdvanceShippingNoteRequestEvent()
    {
        base.MessageType = GetType().Name;
    }
    public AddAdvanceShippingNoteRequest ItemData { set; get; }
    public Guid Id { set; get; }
}
