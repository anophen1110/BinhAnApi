using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Application.PO.Queries
{

    public class DistrictQueryCombobox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public DistrictQueryCombobox(string? stateProvinceId)
        {
            StateProvinceId = stateProvinceId;
        }
        public string? StateProvinceId { get; set; }
    }
    public class DistrictQueryAll : IQuery<IEnumerable<DistrictDto>>
    {
        public DistrictQueryAll()
        {
        }
    }

    public class DistrictQueryHaveActive : IQuery<IEnumerable<DistrictDto>>
    {
        public DistrictQueryHaveActive()
        {
        }
    }

    public class DistrictQueryById : IQuery<DistrictDto>
    {
        public DistrictQueryById()
        {
        }

        public DistrictQueryById(Guid countryId)
        {
            DistrictId = countryId;
        }

        public Guid DistrictId { get; set; }
    }
    public class DistrictPagingQuery : ListQuery, IQuery<PagingResponse<DistrictDto>>
    {
        public DistrictPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, string? stateProvinceId) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            StateProvinceId = stateProvinceId;
            Status = status;
        }

        public DistrictPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos, string? stateProvinceId) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            StateProvinceId = stateProvinceId;
        Status= status;
        }

        public string? Keyword { get; set; }
        public string? StateProvinceId { get; set; }
        public int? Status { get; set; }
    }

    public class DistrictQueryHandler : IQueryHandler<DistrictQueryCombobox, IEnumerable<ComboBoxDto>>, IQueryHandler<DistrictQueryAll, IEnumerable<DistrictDto>>, IQueryHandler<DistrictQueryById, DistrictDto>, IQueryHandler<DistrictPagingQuery, PagingResponse<DistrictDto>>
    {
        private readonly IDistrictRepository _districtRepository;
        private readonly IStateProvinceRepository _stateProvinceRepository;
        public DistrictQueryHandler(IDistrictRepository districtRespository, IStateProvinceRepository stateProvinceRepository)
        {
            _districtRepository = districtRespository;
            _stateProvinceRepository = stateProvinceRepository;
        }

        public async Task<DistrictDto> Handle(DistrictQueryById request, CancellationToken cancellationToken)
        {
            var district = await _districtRepository.GetById(request.DistrictId);
            var result = new DistrictDto()
            {
                Id = district.Id,
                Code = district.Code,
                Name = district.Name,
                ShortName = district.ShortName,
                StateProvinceId = district.StateProvinceId,
                StateProvinceName = _stateProvinceRepository.GetById(district.StateProvinceId).Result.Name,
                Note = district.Note,
                Status = district.Status,
                CreatedBy = district.CreatedBy,
                CreatedDate = district.CreatedDate,
                UpdatedBy = district.UpdatedBy,
                UpdatedDate = district.UpdatedDate
            };
            return result;
        }

        public async Task<PagingResponse<DistrictDto>> Handle(DistrictPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<DistrictDto>();
            var count = await _districtRepository.FilterCount(request.Keyword, request.Status, request.StateProvinceId);
            var districts = await _districtRepository.Filter(request.Keyword, request.Status, request.StateProvinceId, request.PageSize, request.PageIndex);
            var data = districts.Select(x => new DistrictDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                StateProvinceId = x.StateProvinceId,
                StateProvinceName = _stateProvinceRepository.GetById(x.StateProvinceId).Result.Name,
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

        public async Task<IEnumerable<DistrictDto>> Handle(DistrictQueryAll request, CancellationToken cancellationToken)
        {
            var districts = await _districtRepository.GetAll();
            var result = districts.Select(x => new DistrictDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                StateProvinceId = x.StateProvinceId,
                ShortName = x.ShortName,
                StateProvinceName = _stateProvinceRepository.GetById(x.StateProvinceId).Result.Name,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(DistrictQueryCombobox request, CancellationToken cancellationToken)
        {

            var countrys = await _districtRepository.GetByStateProvinceId(request.StateProvinceId);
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
