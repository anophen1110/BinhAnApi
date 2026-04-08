using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Events
{
    public class UpdateRpSCTMHQueueEvent : QueueEvent
    {
        public UpdateRpSCTMHQueueEvent()
        {
            base.MessageType = GetType().Name;
        }
        public DateTime? StartDateUpdate { get; set; }
        public DateTime? EndDateUpdate { get; set; }
        public bool? UpdateEdited { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public UpdateRpSCTMHQueueEvent(Report report,
                                         Guid? updatedBy,
                                         string? updatedByName)
        {
            Report = report;
            UpdatedBy = updatedBy;
            UpdatedByName = updatedByName;

            base.MessageType = GetType().Name;
        }
        public Report Report { get; set; }

    }
}
