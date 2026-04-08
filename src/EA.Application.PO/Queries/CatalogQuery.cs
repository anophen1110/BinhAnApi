using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class CatalogQueryAll : IQuery<IEnumerable<CatalogDto>>
    {
        public CatalogQueryAll()
        {
        }
    }

    public class CatalogQueryCheckCode : IQuery<bool>
    {

        public CatalogQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class CatalogQueryById : IQuery<CatalogDto>
    {
        public CatalogQueryById()
        {
        }
        public CatalogQueryById(Guid warehouseTypeId)
        {
            CatalogId = warehouseTypeId;
        }

        public Guid CatalogId { get; set; }
    }
    public class CatalogPagingFilterQuery : FopQuery, IQuery<PagedResult<List<CatalogDto>>>
    {
        public CatalogPagingFilterQuery(string keyword, int? typeRecord, int? status, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TypeRecord = typeRecord;
            Status = status;
        }
        public string Keyword { get; set; }
        public string Filter { get; set; }
        public string Order { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int? TypeRecord { get; set; }
        public int? Status { get; set; }
    }
    public class CatalogQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public CatalogQueryComboBox(int? status, int? type)
        {
            Status = status;
            Type = type;
        }
        public int? Status { get; set; }
        public int? Type { get; set; }
    }

    public class CatalogQueryHandler : IQueryHandler<CatalogQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<CatalogQueryAll, IEnumerable<CatalogDto>>,
                                             IQueryHandler<CatalogQueryById, CatalogDto>,
                                             IQueryHandler<CatalogPagingFilterQuery, PagedResult<List<CatalogDto>>>
    {
        private readonly ICatalogRepository _repository;
        public CatalogQueryHandler(ICatalogRepository repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(CatalogQueryComboBox request, CancellationToken cancellationToken)
        {

            var Catalogs = await _repository.GetListCbx(request.Status, request.Type);
            var result = Catalogs.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }

        public async Task<CatalogDto> Handle(CatalogQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.CatalogId);
            if (item != null)
            {
                var result = new CatalogDto()
                {
                    Id = item.Id,
                    OrganizationId = item.OrganizationId,
                    Code = item.Code,
                    Name = item.Name,
                    Status = item.Status,
                    Type = item.Type,
                    CheckBoxA = item.CheckBoxA,
                    CheckBoxB = item.CheckBoxB,
                    CreatedDate = item.CreatedDate,
                    CreatedBy = item.CreatedBy,
                    UpdatedBy = item.UpdatedBy,
                    UpdatedDate = item.UpdatedDate,
                    Description = item.Description,
                    CreatedByName = item.CreatedByName,
                    UpdatedByName = item.UpdatedByName,
                };
                return result;
            }
            return null;
        }

        public async Task<PagedResult<List<CatalogDto>>> Handle(CatalogPagingFilterQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<CatalogDto>>();
            var fopRequest = FopExpressionBuilder<Catalog>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, request.TypeRecord, request.Status, fopRequest);
            var result = datas.Select(item =>
            {
                return new CatalogDto()
                {
                    Id = item.Id,
                    OrganizationId = item.OrganizationId,
                    Code = item.Code,
                    Name = item.Name,
                    Value = item.Id,
                    Key = item.Code,
                    Label = item.Name,
                    Status = item.Status,
                    CheckBoxA = item.CheckBoxA,
                    CheckBoxB = item.CheckBoxB,
                    Type = item.Type,
                    CreatedDate = item.CreatedDate,
                    CreatedBy = item.CreatedBy,
                    UpdatedBy = item.UpdatedBy,
                    UpdatedDate = item.UpdatedDate,
                    Description = item.Description,
                    CreatedByName = item.CreatedByName,
                    UpdatedByName = item.UpdatedByName,
                };
            }
            ).ToList();
            response.Items = result;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<CatalogDto>> Handle(CatalogQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _repository.GetAll();
            var result = datas.Select(item => new CatalogDto()
            {
                Id = item.Id,
                OrganizationId = item.OrganizationId,
                Code = item.Code,
                Name = item.Name,
                Status = item.Status,
                CreatedDate = item.CreatedDate,
                CreatedBy = item.CreatedBy,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                Description = item.Description,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
            });
            return result;
        }
    }
}
