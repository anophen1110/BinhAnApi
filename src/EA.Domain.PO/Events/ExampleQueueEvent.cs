using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Events
{
    public class ExampleQueueEvent : QueueEvent
    {
        public ExampleQueueEvent()
        {
            base.MessageType = GetType().Name;
        }

        public string Name { get; set; }
    }
}
