
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Events;
using EA.NetDevPack.Messaging;

namespace EA.Infra.PO.Repository
{
    public class EventRepository : IEventRepository
    {
        private readonly ILogger<EventRepository> _logger;
        private readonly IPublishEndpoint _publishEndpoint;

        public EventRepository()
        {
        }

        public EventRepository(ILogger<EventRepository> logger, IPublishEndpoint publishEndpoint = null)
        {
            _logger = logger;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<bool> InitWorkflowProcess(InitWorkflowProcessQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }

        public async Task<bool> ApproveWorkflowProcess(ApproveWorkflowProcessQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }
        public async Task<bool> TestFunction(ExampleQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }

        public async Task<bool> UpdateRpSCTMH(UpdateRpSCTMHQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }
        public async Task<bool> ImportWarehouseAddAsn(AddAdvanceShippingNoteRequestQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }
        public async Task<bool> AddLog(ELogWriteQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }
        public async Task<bool> ReportStoreLoadNow(ReportStoreLoadNowQueueEvent message)
        {
            await _publishEndpoint.Publish(message);
            return true;
        }
    }
}
