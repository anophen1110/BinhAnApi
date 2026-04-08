using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Events
{
    public class AddAdvanceShippingNoteRequestQueueEvent : QueueEvent
    {
        public AddAdvanceShippingNoteRequestQueueEvent()
        {
            base.MessageType = GetType().Name;
        }

        public AddAdvanceShippingNoteRequest ItemData { get; set; }
        public Guid Id { get; set; }
    }
}
