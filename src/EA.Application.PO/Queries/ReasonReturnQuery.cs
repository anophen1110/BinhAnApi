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
    public class ReasonReturnQueryAll : IQuery<IEnumerable<ReasonReturnDto>>
    {
        public ReasonReturnQueryAll()
        {
        }
    }

    public class ReasonReturnQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ReasonReturnQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
 
    public class ReasonReturnQueryById : IQuery<ReasonReturnDto>
    {
        public ReasonReturnQueryById()
        {
        }

        public ReasonReturnQueryById(Guid reasonReturnId)
        {
            ReasonReturnId = reasonReturnId;
        }

        public Guid ReasonReturnId { get; set; }
    }
    public class ReasonReturnPagingQuery : FopQuery,IQuery<PagedResult<List<ReasonReturnDto>>>
    {


        public ReasonReturnPagingQuery(string? keyword, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public string? Keyword { get; set; }

    }


    public class ReasonReturnQueryHandler : IQueryHandler<ReasonReturnQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<ReasonReturnQueryAll, IEnumerable<ReasonReturnDto>>,
                                             IQueryHandler<ReasonReturnQueryById, ReasonReturnDto>,
                                             IQueryHandler<ReasonReturnPagingQuery, PagedResult<List<ReasonReturnDto>>>

    {
        private readonly IReasonReturnRepository _reasonReturnRepository;
        public ReasonReturnQueryHandler(IReasonReturnRepository reasonReturnRespository)
        {
            _reasonReturnRepository = reasonReturnRespository;
        }

        public async Task<ReasonReturnDto> Handle(ReasonReturnQueryById request, CancellationToken cancellationToken)
        {
            var reasonReturn = await _reasonReturnRepository.GetById(request.ReasonReturnId);
            var result = new ReasonReturnDto()
            {
                Id = reasonReturn.Id,
                Name = reasonReturn.Name,
                Description = reasonReturn.Description,
                Status = reasonReturn.Status,
                CreatedDate = reasonReturn.CreatedDate,
                CreatedBy = reasonReturn.CreatedBy,
                UpdatedDate = reasonReturn.UpdatedDate,
                UpdatedBy = reasonReturn.UpdatedBy,
                CreatedByName = reasonReturn.CreatedByName,
                UpdatedByName = reasonReturn.UpdatedByName
            };
            return result;
        }
        public async Task<PagedResult<List<ReasonReturnDto>>> Handle(ReasonReturnPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<ReasonReturnDto>>();

            var fopRequest = FopExpressionBuilder<ReasonReturn>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _reasonReturnRepository.Filter(request.Keyword, fopRequest);
            var data = datas.OrderByDescending(x => x.CreatedDate).Select(data => new ReasonReturnDto()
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

        public async Task<IEnumerable<ReasonReturnDto>> Handle(ReasonReturnQueryAll request, CancellationToken cancellationToken)
        {
            var reasonReturns = await _reasonReturnRepository.GetAll();
            var result = reasonReturns.Select(reasonReturn => new ReasonReturnDto()
            {
                Id = reasonReturn.Id,
                Name = reasonReturn.Name,
                Description = reasonReturn.Description,
                Status = reasonReturn.Status,
                CreatedDate = reasonReturn.CreatedDate,
                UpdatedDate = reasonReturn.UpdatedDate,
                CreatedBy = reasonReturn.CreatedBy,
                UpdatedBy = reasonReturn.UpdatedBy,
                CreatedByName = reasonReturn.CreatedByName,
                UpdatedByName = reasonReturn.UpdatedByName
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(ReasonReturnQueryComboBox request, CancellationToken cancellationToken)
        {

            var reasonReturns = await _reasonReturnRepository.GetListCbx(request.Status);
            var result = reasonReturns.Select(x => new ComboBoxDto()
            {
                Key = x.Name,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
