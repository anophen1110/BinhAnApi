using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class PaymentMethodQueryAll : IQuery<IEnumerable<PaymentMethodDto>>
    {
        public PaymentMethodQueryAll()
        {
        }
    }

    public class PaymentMethodQueryListBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public PaymentMethodQueryListBox(Guid? organizationId, int? status, string? keyword)
        {
            OrganizationId = organizationId;
            Status = status;
            Keyword = keyword;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
        public Guid? OrganizationId { get; set; }
    }
    public class PaymentMethodQueryCheckExist : IQuery<bool>
    {

        public PaymentMethodQueryCheckExist(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class PaymentMethodQueryById : IQuery<PaymentMethodDto>
    {
        public PaymentMethodQueryById()
        {
        }

        public PaymentMethodQueryById(Guid groupCategoryId)
        {
            PaymentMethodId = groupCategoryId;
        }

        public Guid PaymentMethodId { get; set; }
    }
    public class PaymentMethodPagingQuery : ListQuery, IQuery<PagingResponse<PaymentMethodDto>>
    {
        public PaymentMethodPagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Filter = new Dictionary<string, object>();
            if (status != null)
            {
                Filter.Add("status", status);
            }
        }

        public PaymentMethodPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Filter = new Dictionary<string, object>();
            if (status != null)
            {
                Filter.Add("status", status);
            }
        }

        public string? Keyword { get; set; }
        public Dictionary<string, object> Filter
        {
            get; set;
        }
    }

    public class PaymentMethodQueryHandler : IQueryHandler<PaymentMethodQueryListBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<PaymentMethodQueryAll, IEnumerable<PaymentMethodDto>>,
                                             IQueryHandler<PaymentMethodQueryById, PaymentMethodDto>,
                                             IQueryHandler<PaymentMethodPagingQuery, PagingResponse<PaymentMethodDto>>
    {
        private readonly IPaymentMethodRepository _groupCategoryRepository;
        public PaymentMethodQueryHandler(IPaymentMethodRepository groupCategoryRespository)
        {
            _groupCategoryRepository = groupCategoryRespository;
        }

        public async Task<PaymentMethodDto> Handle(PaymentMethodQueryById request, CancellationToken cancellationToken)
        {
            var groupCategory = await _groupCategoryRepository.GetById(request.PaymentMethodId);
            var result = new PaymentMethodDto()
            {
                Id = groupCategory.Id,
                Code = groupCategory.Code,
                Name = groupCategory.Name,
                Description= groupCategory.Description,
                Status = groupCategory.Status,
                CreatedBy = groupCategory.CreatedBy,
                CreatedDate = groupCategory.CreatedDate,
                UpdatedBy = groupCategory.UpdatedBy,
                UpdatedDate = groupCategory.UpdatedDate,
                CreatedByName = groupCategory.CreatedByName,
                UpdatedByName = groupCategory.UpdatedByName,
            };
            return result;
        }

        public async Task<PagingResponse<PaymentMethodDto>> Handle(PaymentMethodPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<PaymentMethodDto>();
            var count = await _groupCategoryRepository.FilterCount(request.Keyword, request.Filter);
            var datas = await _groupCategoryRepository.Filter(request.Keyword, request.Filter, request.PageSize, request.PageIndex);
            var data = datas.OrderByDescending(x => x.CreatedDate).Select(groupCategory => new PaymentMethodDto()
            {
                Id = groupCategory.Id,
                Code = groupCategory.Code,
                Name = groupCategory.Name,
                Description = groupCategory.Description,
                DisplayOrder = groupCategory.DisplayOrder,
                Status = groupCategory.Status,
                CreatedBy = groupCategory.CreatedBy,
                CreatedDate = groupCategory.CreatedDate,
                UpdatedBy = groupCategory.UpdatedBy,
                UpdatedDate = groupCategory.UpdatedDate,
                CreatedByName = groupCategory.CreatedByName,
                UpdatedByName = groupCategory.UpdatedByName,
            });
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<IEnumerable<PaymentMethodDto>> Handle(PaymentMethodQueryAll request, CancellationToken cancellationToken)
        {
            var groupCategorys = await _groupCategoryRepository.GetAll();
            var result = groupCategorys.Select(groupCategory => new PaymentMethodDto()
            {
                Id = groupCategory.Id,
                Code = groupCategory.Code,
                Name = groupCategory.Name,
                Description = groupCategory.Description,
                Status = groupCategory.Status,
                CreatedBy = groupCategory.CreatedBy,
                CreatedDate = groupCategory.CreatedDate,
                UpdatedBy = groupCategory.UpdatedBy,
                UpdatedDate = groupCategory.UpdatedDate,
                CreatedByName = groupCategory.CreatedByName,
                UpdatedByName = groupCategory.UpdatedByName,
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(PaymentMethodQueryListBox request, CancellationToken cancellationToken)
        {

            var groupCategorys = await _groupCategoryRepository.GetListListBox(request.OrganizationId, request.Status, request.Keyword);
            var result = groupCategorys.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
