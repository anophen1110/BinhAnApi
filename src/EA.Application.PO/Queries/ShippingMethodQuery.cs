using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Transports;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class ShippingMethodQueryAll : IQuery<IEnumerable<ShippingMethodDto>>
    {
        public ShippingMethodQueryAll()
        {
        }
    }

    public class ShippingMethodQueryListBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ShippingMethodQueryListBox(int? status, string? keyword)
        {
            Status = status;
            Keyword = keyword;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
    }
    public class ShippingMethodQueryCheckExist : IQuery<bool>
    {

        public ShippingMethodQueryCheckExist(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class ShippingMethodQueryById : IQuery<ShippingMethodDto>
    {
        public ShippingMethodQueryById()
        {
        }

        public ShippingMethodQueryById(Guid groupCategoryId)
        {
            ShippingMethodId = groupCategoryId;
        }

        public Guid ShippingMethodId { get; set; }
    }
    public class ShippingMethodPagingQuery : FopQuery, IQuery<PagedResult<List<ShippingMethodDto>>>
    {
        public ShippingMethodPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;

        }




        public string? Keyword { get; set; }

    }

    public class ShippingMethodQueryHandler : IQueryHandler<ShippingMethodQueryListBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<ShippingMethodQueryAll, IEnumerable<ShippingMethodDto>>,
                                             IQueryHandler<ShippingMethodQueryById, ShippingMethodDto>,
                                             IQueryHandler<ShippingMethodPagingQuery, PagedResult<List<ShippingMethodDto>>>
    {
        private readonly IShippingMethodRepository _shippingMethodRepository;
        public ShippingMethodQueryHandler(IShippingMethodRepository shippingMethodRepository)
        {
            _shippingMethodRepository = shippingMethodRepository;
        }

        public async Task<ShippingMethodDto> Handle(ShippingMethodQueryById request, CancellationToken cancellationToken)
        {
            var item = await _shippingMethodRepository.GetById(request.ShippingMethodId);
            var result = new ShippingMethodDto()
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
        public async Task<PagedResult<List<ShippingMethodDto>>> Handle(ShippingMethodPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ShippingMethodDto>>();

            var fopRequest = FopExpressionBuilder<ShippingMethod>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _shippingMethodRepository.Filter(request.Keyword, fopRequest);
            var data = datas.OrderByDescending(x => x.CreatedDate).Select(item => new ShippingMethodDto()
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

        public async Task<IEnumerable<ShippingMethodDto>> Handle(ShippingMethodQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _shippingMethodRepository.GetAll();
            var result = datas.Select(item => new ShippingMethodDto()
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

        public async Task<IEnumerable<ComboBoxDto>> Handle(ShippingMethodQueryListBox request, CancellationToken cancellationToken)
        {

            var datas = await _shippingMethodRepository.GetListListBox(request.Status, request.Keyword);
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
