using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Application.PO.Queries
{

    public class CountryQueryAll : IQuery<IEnumerable<CountryDto>>
    {
        public CountryQueryAll()
        {
        }
    }

    public class CountryQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public CountryQueryComboBox()
        {
        }
    }

    public class CountryQueryHaveActive : IQuery<IEnumerable<CountryDto>>
    {
        public CountryQueryHaveActive()
        { }
    }

    public class CountryQueryById : IQuery<CountryDto>
    {
        public CountryQueryById()
        {
        }

        public CountryQueryById(Guid countryId)
        {
            CountryId = countryId;
        }

        public Guid CountryId { get; set; }
    }
    public class CountryPagingQuery : ListQuery, IQuery<PagingResponse<CountryDto>>
    {
        public CountryPagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Status = status;
        }

        public CountryPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Status = status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }
    }

    public class CountryQueryHandler : IQueryHandler<CountryQueryComboBox, IEnumerable<ComboBoxDto>>, IQueryHandler<CountryQueryAll, IEnumerable<CountryDto>>, IQueryHandler<CountryQueryHaveActive, IEnumerable<CountryDto>>, IQueryHandler<CountryQueryById, CountryDto>, IQueryHandler<CountryPagingQuery, PagingResponse<CountryDto>>
    {
        private readonly ICountryRepository _countryRepository;
        public CountryQueryHandler(ICountryRepository countryRespository)
        {
            _countryRepository = countryRespository;
        }

        public async Task<CountryDto> Handle(CountryQueryById request, CancellationToken cancellationToken)
        {
            var country = await _countryRepository.GetById(request.CountryId);
            var result = new CountryDto()
            {
                Id = country.Id,
                Code = country.Code,
                Name = country.Name,
                ShortName = country.ShortName,
                DisplayOrder = country.DisplayOrder,
                LocalName = country.LocalName,
                Note = country.Note,
                Status = country.Status,
                CreatedBy = country.CreatedBy,
                CreatedDate = country.CreatedDate,
                UpdatedBy = country.UpdatedBy,
                UpdatedDate = country.UpdatedDate
            };
            return result;
        }

        public async Task<PagingResponse<CountryDto>> Handle(CountryPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<CountryDto>();
            var count = await _countryRepository.FilterCount(request.Keyword, request.Status);
            var countrys = await _countryRepository.Filter(request.Keyword, request.Status, request.PageSize, request.PageIndex);
            var data = countrys.Select(x => new CountryDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                DisplayOrder = x.DisplayOrder,
                LocalName = x.LocalName,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<IEnumerable<CountryDto>> Handle(CountryQueryAll request, CancellationToken cancellationToken)
        {
            var countrys = await _countryRepository.GetAll();
            var result = countrys.Select(x => new CountryDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                DisplayOrder = x.DisplayOrder,
                LocalName = x.LocalName,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<CountryDto>> Handle(CountryQueryHaveActive request, CancellationToken cancellationToken)
        {
            var countrys = await _countryRepository.GetAllHaveActive();
            var result = countrys.Select(x => new CountryDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                DisplayOrder = x.DisplayOrder,
                LocalName = x.LocalName,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(CountryQueryComboBox request, CancellationToken cancellationToken)
        {

            var countrys = await _countryRepository.GetAll();
            var result = countrys.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
