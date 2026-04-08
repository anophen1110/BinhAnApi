using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.MasterModels
{
    public class PushNotification
    {
        public string? Tenant { get; set; }
        public string? NotificationType { get; set; }
        public string Heading { get; set; }
        public string Content { get; set; }
        public string? Subtitle { get; set; }
        public string? Screen { get; set; }
        public Guid? ItemId { get; set; }
        public string? FuctionCode { get; set; }
        public string? Product { get; set; }
        public List<Guid> ListAccountId { get; set; }
        public int? Type { get; set; }
        public string? Data { get; set; }
        public string? NotificationData { get; set; }

        //public string? UserData { get; set; }
    }
}
