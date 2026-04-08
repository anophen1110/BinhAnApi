
using EA.Domain.PO.Events;
using EA.NetDevPack.Data;
using EA.NetDevPack.Messaging;

namespace EA.Domain.PO.Interfaces
{
    public interface IEventRepository
    {
        Task<Boolean> InitWorkflowProcess(InitWorkflowProcessQueueEvent message);
        Task<Boolean> ApproveWorkflowProcess(ApproveWorkflowProcessQueueEvent message);
        Task<Boolean> TestFunction(ExampleQueueEvent message);
        Task<Boolean> UpdateRpSCTMH(UpdateRpSCTMHQueueEvent message);

        Task<Boolean> ReportStoreLoadNow(ReportStoreLoadNowQueueEvent message);
        Task<Boolean> ImportWarehouseAddAsn(AddAdvanceShippingNoteRequestQueueEvent message);
        #region uisng for log
        /// <summary>
        /// Ghi log nhật ký hệ thống
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Task<bool> AddLog(ELogWriteQueueEvent message);
        #endregion
    }
}
