
using EA.Domain.PO.MasterModels;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;
using FluentValidation.Results;

namespace EA.Domain.PO.Interfaces
{
    public interface IPushNotificationRepository
    {
        Task<ValidationResult> Send(PushNotification notification);
    }
}
