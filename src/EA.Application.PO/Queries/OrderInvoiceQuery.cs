using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class OrderInvoiceQueryByOrder : IQuery<IEnumerable<OrderInvoiceDto>>
    {
        public OrderInvoiceQueryByOrder(Guid id)
        {
            OrderId= id;
        }
        public Guid OrderId { get; set; }
    }

    public class OrderInvoiceQueryHandler : IQueryHandler<OrderInvoiceQueryByOrder, IEnumerable<OrderInvoiceDto>>
    {
        private readonly IOrderInvoiceRepository _Repository;
        public OrderInvoiceQueryHandler(IOrderInvoiceRepository respository)
        {
            _Repository = respository;
        }

        public async Task<IEnumerable<OrderInvoiceDto>> Handle(OrderInvoiceQueryByOrder request, CancellationToken cancellationToken)
        {
            var items = await _Repository.GetByParentId(request.OrderId);
            var result = items.Select(x => new OrderInvoiceDto()
            {
                Id = x.Id,
                OrderId= x.OrderId,
                Date= x.Date,
                CreatedDate= x.CreatedDate,
                Serial= x.Serial,
                FormNo= x.FormNo,
                Number= x.Number,
                Note= x.Note,
                Value= x.Value,
                OrderCode= x.OrderCode,
                DisplayOrder= x.DisplayOrder,
            }).OrderBy(x=>x.DisplayOrder).ToList();
            return result;
        }

    }
}
