using EA.Domain.PO.Events;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using MassTransit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Globalization;
namespace EA.Infra.PO.MassTransit.Consumers
{
    public class UpdateRpSCTMHQueueConsumer : IConsumer<UpdateRpSCTMHQueueEvent>
    {
        private readonly ILogger<UpdateRpSCTMHQueueEvent> _logger;
        private readonly IServiceProvider _serviceFactory;
        private  IReportRepository? _reportRepository;
        private  IPurchaseOrderRepository? _purchaseOrderRepository;
        private  IPurchaseProductRepository? _purchaseProductRepository;

        public UpdateRpSCTMHQueueConsumer(
            ILogger<UpdateRpSCTMHQueueEvent> logger,
            IServiceProvider serviceFactory
            )
        {
            _logger = logger; _serviceFactory = serviceFactory;
        }

        public async Task Consume(ConsumeContext<UpdateRpSCTMHQueueEvent> context)
        {
            var request = context.Message;
            IContextUser? contextUser = _serviceFactory.GetService(typeof(IContextUser)) as IContextUser;
            if (contextUser is null) return;
            contextUser.SetEnvTenant(request.Tenant, request.Data_Zone, request.Data);
            object? db = _serviceFactory.GetService(typeof(SqlCoreContext));

            _reportRepository = _serviceFactory.GetService(typeof(IReportRepository)) as IReportRepository;
            _purchaseOrderRepository = _serviceFactory.GetService(typeof(IPurchaseOrderRepository)) as IPurchaseOrderRepository;
            _purchaseProductRepository = _serviceFactory.GetService(typeof(IPurchaseProductRepository)) as IPurchaseProductRepository;

            if (_reportRepository is null ||
               _purchaseOrderRepository is null ||
               _purchaseProductRepository is null)
                return;

            Report? report = request.Report;
            try
            {
                if (report is null)
                {
                    return;
                }
                Thread.Sleep(10000);
                report.Status = 0;
                _reportRepository.Update(report);
                await _reportRepository.UnitOfWork.Commit();
            }
            catch
            {
            }
        }
    }
}
