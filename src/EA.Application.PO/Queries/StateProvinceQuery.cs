using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Queries
{

    public class StateProvinceQueryAll : IQuery<IEnumerable<StateProvinceDto>>
    {
        public StateProvinceQueryAll()
        {
        }
    }
    public class StateProvinceQueryCombobox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public StateProvinceQueryCombobox(string? countryId)
        {
            CountryId = countryId;
        }
        public string? CountryId { get; set; }
    }
    public class StateProvinceQueryHaveActive : IQuery<IEnumerable<StateProvinceDto>>
    {
        public StateProvinceQueryHaveActive()
        {
        }
    }
    public class StateProvinceQueryById : IQuery<StateProvinceDto>
    {
        public StateProvinceQueryById()
        {
        }

        public StateProvinceQueryById(Guid countryId)
        {
            StateProvinceId = countryId;
        }

        public Guid StateProvinceId { get; set; }
    }
    public class StateProvincePagingQuery : ListQuery, IQuery<PagingResponse<StateProvinceDto>>
    {
        public StateProvincePagingQuery(string? keyword, int? status, int pageSize, int pageIndex, string? countryId) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            CountryId = countryId;
                Status= status;
        }

        public StateProvincePagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos, string? countryId) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            CountryId = countryId;
                Status= status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }
        public string? CountryId { get; set; }
    }

    public class StateProvinceQueryHandler : IQueryHandler<StateProvinceQueryCombobox, IEnumerable<ComboBoxDto>>, IQueryHandler<StateProvinceQueryAll, IEnumerable<StateProvinceDto>>, IQueryHandler<StateProvinceQueryHaveActive, IEnumerable<StateProvinceDto>>, IQueryHandler<StateProvinceQueryById, StateProvinceDto>, IQueryHandler<StateProvincePagingQuery, PagingResponse<StateProvinceDto>>
    {
        private readonly ICountryRepository _countryRepositoryRepository;
        private readonly IStateProvinceRepository _stateProvinceRepository;
        public StateProvinceQueryHandler(IStateProvinceRepository stateProvinceRespository, ICountryRepository countryRepositoryRepository)
        {
            _stateProvinceRepository = stateProvinceRespository;
            _countryRepositoryRepository = countryRepositoryRepository;
        }

        public async Task<StateProvinceDto> Handle(StateProvinceQueryById request, CancellationToken cancellationToken)
        {
            var stateProvince = await _stateProvinceRepository.GetById(request.StateProvinceId);
            var result = new StateProvinceDto()
            {
                Id = stateProvince.Id,
                Code = stateProvince.Code,
                Name = stateProvince.Name,
                ShortName = stateProvince.ShortName,
                CountryId = stateProvince.CountryId,
                CountryName = _countryRepositoryRepository.GetById(stateProvince.CountryId).Result.Name,
                Note = stateProvince.Note,
                Status = stateProvince.Status,
                CreatedBy = stateProvince.CreatedBy,
                CreatedDate = stateProvince.CreatedDate,
                UpdatedBy = stateProvince.UpdatedBy,
                UpdatedDate = stateProvince.UpdatedDate
            };
            return result;
        }

        public async Task<PagingResponse<StateProvinceDto>> Handle(StateProvincePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<StateProvinceDto>();
            var count = await _stateProvinceRepository.FilterCount(request.Keyword, request.Status, request.CountryId);
            var stateProvinces = await _stateProvinceRepository.Filter(request.Keyword, request.Status, request.CountryId, request.PageSize, request.PageIndex);
            var data = stateProvinces.Select(x => new StateProvinceDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                CountryId = x.CountryId,
                CountryName = _countryRepositoryRepository.GetById(x.CountryId).Result.Name,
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

        public async Task<IEnumerable<StateProvinceDto>> Handle(StateProvinceQueryAll request, CancellationToken cancellationToken)
        {
            var stateProvinces = await _stateProvinceRepository.GetAll();
            var result = stateProvinces.Select(x => new StateProvinceDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                CountryId = x.CountryId,
                CountryName = _countryRepositoryRepository.GetById(x.CountryId).Result.Name,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<StateProvinceDto>> Handle(StateProvinceQueryHaveActive request, CancellationToken cancellationToken)
        {
            var stateProvinces = await _stateProvinceRepository.GetAllHaveActive();
            var result = stateProvinces.Select(x => new StateProvinceDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                CountryId = x.CountryId,
                CountryName = _countryRepositoryRepository.GetById(x.CountryId).Result.Name,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(StateProvinceQueryCombobox request, CancellationToken cancellationToken)
        {
            var stateProvinces = await _stateProvinceRepository.GetByCountryId(request.CountryId);
            var result = stateProvinces.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
