using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Transports;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{
    public class ReasonImportQueryAll : IQuery<IEnumerable<ReasonImportDto>>
    {
        public ReasonImportQueryAll()
        {
        }
    }

    public class ReasonImportQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ReasonImportQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }

    public class ReasonImportQueryById : IQuery<ReasonImportDto>
    {
        public ReasonImportQueryById()
        {
        }

        public ReasonImportQueryById(Guid reasonImportId)
        {
            ReasonImportId = reasonImportId;
        }

        public Guid ReasonImportId { get; set; }
    }
    public class ReasonImportPagingQuery : FopQuery,  IQuery<PagedResult<List<ReasonImportDto>>>
    {


        public ReasonImportPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;

        }

        public string? Keyword { get; set; }

    }


    public class ReasonImportQueryHandler : IQueryHandler<ReasonImportQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<ReasonImportQueryAll, IEnumerable<ReasonImportDto>>,
                                             IQueryHandler<ReasonImportQueryById, ReasonImportDto>,
                                             IQueryHandler<ReasonImportPagingQuery, PagedResult<List<ReasonImportDto>>>
    {
        private readonly IReasonImportRepository _reasonImportRepository;
        public ReasonImportQueryHandler(IReasonImportRepository reasonImportRespository)
        {
            _reasonImportRepository = reasonImportRespository;
        }
        public async Task<ReasonImportDto> Handle(ReasonImportQueryById request, CancellationToken cancellationToken)
        {
            var reasonImport = await _reasonImportRepository.GetById(request.ReasonImportId);
            var result = new ReasonImportDto()
            {
                Id = reasonImport.Id,
                Name = reasonImport.Name,
                Description = reasonImport.Description,
                Status = reasonImport.Status,
                CreatedDate = reasonImport.CreatedDate,
                CreatedBy = reasonImport.CreatedBy,
                UpdatedDate = reasonImport.UpdatedDate,
                UpdatedBy = reasonImport.UpdatedBy,
                CreatedByName = reasonImport.CreatedByName,
                UpdatedByName = reasonImport.UpdatedByName
            };
            return result;
        }
        public async Task<PagedResult<List<ReasonImportDto>>> Handle(ReasonImportPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ReasonImportDto>>();

            var fopRequest = FopExpressionBuilder<ReasonImport>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _reasonImportRepository.Filter(request.Keyword, fopRequest);
            var data = datas.OrderByDescending(x => x.CreatedDate).Select(data => new ReasonImportDto()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                Status = data.Status,
                CreatedDate = data.CreatedDate,
                CreatedBy = data.CreatedBy,
                UpdatedDate = data.UpdatedDate,
                UpdatedBy = data.UpdatedBy,
                CreatedByName = data.CreatedByName,
                UpdatedByName = data.UpdatedByName
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<ReasonImportDto>> Handle(ReasonImportQueryAll request, CancellationToken cancellationToken)
        {
            var reasonImports = await _reasonImportRepository.GetAll();
            var result = reasonImports.Select(reasonImport => new ReasonImportDto()
            {
                Id = reasonImport.Id,
                Name = reasonImport.Name,
                Description = reasonImport.Description,
                Status = reasonImport.Status,
                CreatedDate = reasonImport.CreatedDate,
                UpdatedDate = reasonImport.UpdatedDate,
                CreatedBy = reasonImport.CreatedBy,
                UpdatedBy = reasonImport.UpdatedBy,
                CreatedByName = reasonImport.CreatedByName,
                UpdatedByName = reasonImport.UpdatedByName
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(ReasonImportQueryComboBox request, CancellationToken cancellationToken)
        {

            var ReasonImports = await _reasonImportRepository.GetListCbx(request.Status);
            var result = ReasonImports.Select(x => new ComboBoxDto()
            {
                Key = x.Name,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
