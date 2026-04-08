using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Filter;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Transports;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class DeliveryMethodQueryAll : IQuery<IEnumerable<DeliveryMethodDto>>
    {
        public DeliveryMethodQueryAll()
        {
        }
    }

    public class DeliveryMethodQueryListBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public DeliveryMethodQueryListBox(int? status, string? keyword)
        {
            Status = status;
            Keyword = keyword;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
    }
    public class DeliveryMethodQueryCheckExist : IQuery<bool>
    {

        public DeliveryMethodQueryCheckExist(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class DeliveryMethodQueryById : IQuery<DeliveryMethodDto>
    {
        public DeliveryMethodQueryById()
        {
        }

        public DeliveryMethodQueryById(Guid groupCategoryId)
        {
            DeliveryMethodId = groupCategoryId;
        }

        public Guid DeliveryMethodId { get; set; }
    }
    public class DeliveryMethodPagingQuery : FopQuery, IQuery<PagedResult<List<DeliveryMethodDto>>>
    {
        public DeliveryMethodPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;

        }



        public string? Keyword { get; set; }

    }

    public class DeliveryMethodQueryHandler : IQueryHandler<DeliveryMethodQueryListBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<DeliveryMethodQueryAll, IEnumerable<DeliveryMethodDto>>,
                                             IQueryHandler<DeliveryMethodQueryById, DeliveryMethodDto>,
                                             IQueryHandler<DeliveryMethodPagingQuery, PagedResult<List<DeliveryMethodDto>>>
    {
        private readonly IDeliveryMethodRepository _deliveryMethodRepository;
        public DeliveryMethodQueryHandler(IDeliveryMethodRepository deliveryMethodRepository)
        {
            _deliveryMethodRepository = deliveryMethodRepository;
        }

        public async Task<DeliveryMethodDto> Handle(DeliveryMethodQueryById request, CancellationToken cancellationToken)
        {
            var item = await _deliveryMethodRepository.GetById(request.DeliveryMethodId);
            var result = new DeliveryMethodDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            };
            return result;
        }

        public async Task<PagedResult<List<DeliveryMethodDto>>> Handle(DeliveryMethodPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<DeliveryMethodDto>>();

            var fopRequest = FopExpressionBuilder<DeliveryMethod>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _deliveryMethodRepository.Filter(request.Keyword, fopRequest);
            var data = datas.OrderByDescending(x => x.CreatedDate).Select(item => new DeliveryMethodDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<DeliveryMethodDto>> Handle(DeliveryMethodQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _deliveryMethodRepository.GetAll();
            var result = datas.Select(item => new DeliveryMethodDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(DeliveryMethodQueryListBox request, CancellationToken cancellationToken)
        {

            var datas = await _deliveryMethodRepository.GetListListBox(request.Status, request.Keyword);
            var result = datas.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
