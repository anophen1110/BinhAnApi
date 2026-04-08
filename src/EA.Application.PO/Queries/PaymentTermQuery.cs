using Consul.Filtering;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static EA.Application.PO.Queries.PaymentTermQuery;

namespace EA.Application.PO.Queries
{

    public class PaymentTermQueryAll : IQuery<IEnumerable<PaymentTermDto>>
    {
        public PaymentTermQueryAll()
        {
        }
    }

    public class PaymentTermQueryListBox : IQuery<IEnumerable<NewComboBoxDto>>
    {
        public PaymentTermQueryListBox(int? status, string? keyword, Guid? organizationId)
        {
            Status = status;
            Keyword = keyword;
            OrganizationId = organizationId;
        }
        public int? Status { get; set; }
        public string? Keyword { get; set; }
        public Guid? OrganizationId { get; set; }
    }
    public class PaymentTermQueryCheckExist : IQuery<bool>
    {

        public PaymentTermQueryCheckExist(Guid id)
        {
            Id = id;
        }
        public Guid Id { get; set; }
    }
    public class PaymentTermQueryById : IQuery<PaymentTermDto>
    {
        public PaymentTermQueryById()
        {
        }

        public PaymentTermQueryById(Guid groupCategoryId)
        {
            PaymentTermId = groupCategoryId;
        }

        public Guid PaymentTermId { get; set; }
    }
    public class PaymentTermPagingQuery : ListQuery, IQuery<PagingResponse<PaymentTermDto>>
    {
        public PaymentTermPagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Status = status;
        }

        public PaymentTermPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Status = status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }

    }

    public class PaymentTermQuery : IQueryHandler<PaymentTermQueryListBox, IEnumerable<NewComboBoxDto>>,
                                             IQueryHandler<PaymentTermQueryAll, IEnumerable<PaymentTermDto>>,
                                             IQueryHandler<PaymentTermQueryById, PaymentTermDto>,
                                             IQueryHandler<PaymentTermPagingQuery, PagingResponse<PaymentTermDto>>
    {
        private readonly IPaymentTermRepository _repository;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;

        public PaymentTermQuery(IPaymentTermRepository respository, ISyntaxCodeRepository syntaxCodeRepository)
        {
            _repository = respository;
            _syntaxCodeRepository = syntaxCodeRepository;
        }


        public async Task<PaymentTermDto> Handle(PaymentTermQueryById request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetById(request.PaymentTermId);
            var result = new PaymentTermDto()
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name,
                Description = data.Description,
                Day = data.Day,
                Percent = data.Percent,
                Type = data.Percent is not null ? 0 : data.Value is not null ? 1 : data.Percent is null && data.Value is null ? 2 : null,
                Value = data.Value,
                Status = data.Status,
                CreatedDate = data.CreatedDate,
                UpdatedDate = data.UpdatedDate,
                CreatedBy = data.CreatedBy,
                UpdatedBy = data.UpdatedBy,
                CreatedByName = data.CreatedByName,
                UpdatedByName = data.UpdatedByName,
            };
            return result;
        }

        public async Task<PagingResponse<PaymentTermDto>> Handle(PaymentTermPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<PaymentTermDto>();
            var count = await _repository.FilterCount(request.Keyword, request.Status);
            var paymentTerms = await _repository.Filter(request.Keyword, request.Status, request.PageSize, request.PageIndex);
            var data = paymentTerms.OrderByDescending(x => x.CreatedDate).Select(x => new PaymentTermDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Description = x.Description,
                Day = x.Day,
                Percent = x.Percent,
                Value = x.Value,
                Status = x.Status,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                CreatedByName = x.CreatedByName,
                UpdatedByName = x.UpdatedByName
            }).ToList();
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<IEnumerable<PaymentTermDto>> Handle(PaymentTermQueryAll request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetAll();
            var result = data.Select(x => new PaymentTermDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Description = x.Description,
                Day = x.Day,
                Percent = x.Percent,
                Value = x.Value,
                Status = x.Status,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                CreatedByName = x.CreatedByName,
                UpdatedByName = x.UpdatedByName
            });
            return result;
        }
        public class NewComboBoxDto: ComboBoxDto
        {
            public string? Description { get; set; }
        }
        public async Task<IEnumerable<NewComboBoxDto>> Handle(PaymentTermQueryListBox request, CancellationToken cancellationToken)
        {
            var datas = await _repository.GetListListBox(request.Status, request.Keyword, request.OrganizationId);
            var result = datas.Select(x => new NewComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                Description = x.Description
            });
            return result;
        }
    }
}
