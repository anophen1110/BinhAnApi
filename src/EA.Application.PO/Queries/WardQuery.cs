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

    public class WardQueryAll : IQuery<IEnumerable<WardDto>>
    {
        public WardQueryAll()
        {
        }
    }


    public class WardQueryCombobox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public WardQueryCombobox(string? districtId)
        {
            DistrictId = districtId;
        }
        public string? DistrictId { get; set; }
    }

    public class WardQueryHaveActive : IQuery<IEnumerable<WardDto>>
    {
        public WardQueryHaveActive()
        {
        }
    }

    public class WardQueryById : IQuery<WardDto>
    {
        public WardQueryById()
        {
        }

        public WardQueryById(Guid countryId)
        {
            WardId = countryId;
        }

        public Guid WardId { get; set; }
    }
    public class WardPagingQuery : ListQuery, IQuery<PagingResponse<WardDto>>
    {
        public WardPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, string? districtId) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Status = status;
            DistrictId = districtId;
        }

        public WardPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos, string? districtId) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            DistrictId = districtId;
            Status = status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }
        public string? DistrictId { get; set; }
    }

    public class WardQueryHandler : IQueryHandler<WardQueryCombobox, IEnumerable<ComboBoxDto>>, IQueryHandler<WardQueryAll, IEnumerable<WardDto>>, IQueryHandler<WardQueryHaveActive, IEnumerable<WardDto>>, IQueryHandler<WardQueryById, WardDto>, IQueryHandler<WardPagingQuery, PagingResponse<WardDto>>
    {
        private readonly IDistrictRepository _districtRepository;
        private readonly IWardRepository _wardRepository;
        public WardQueryHandler(IWardRepository wardRespository, IDistrictRepository districtRepository)
        {
            _wardRepository = wardRespository;
            _districtRepository = districtRepository;
        }

        public async Task<WardDto> Handle(WardQueryById request, CancellationToken cancellationToken)
        {
            var ward = await _wardRepository.GetById(request.WardId);
            var result = new WardDto()
            {
                Id = ward.Id,
                Code = ward.Code,
                Name = ward.Name,
                ShortName = ward.ShortName,
                DistrictId = ward.DistrictId,
                DistrictName = _districtRepository.GetById(ward.DistrictId).Result.Name,
                Note = ward.Note,
                Status = ward.Status,
                CreatedBy = ward.CreatedBy,
                CreatedDate = ward.CreatedDate,
                UpdatedBy = ward.UpdatedBy,
                UpdatedDate = ward.UpdatedDate
            };
            return result;
        }

        public async Task<PagingResponse<WardDto>> Handle(WardPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<WardDto>();
            var count = await _wardRepository.FilterCount(request.Keyword, request.Status, request.DistrictId);
            var wards = await _wardRepository.Filter(request.Keyword, request.Status, request.DistrictId, request.PageSize, request.PageIndex);
            var data = wards.Select(x => new WardDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                DistrictId = x.DistrictId,
                DistrictName = _districtRepository.GetById(x.DistrictId).Result.Name,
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

        public async Task<IEnumerable<WardDto>> Handle(WardQueryAll request, CancellationToken cancellationToken)
        {
            var wards = await _wardRepository.GetAll();
            var result = wards.Select(x => new WardDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                DistrictId = x.DistrictId,
                DistrictName = _districtRepository.GetById(x.DistrictId).Result.Name,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<WardDto>> Handle(WardQueryHaveActive request, CancellationToken cancellationToken)
        {
            var wards = await _wardRepository.GetAllHaveActive();
            var result = wards.Select(x => new WardDto()
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                ShortName = x.ShortName,
                DistrictId = x.DistrictId,
                DistrictName = _districtRepository.GetById(x.DistrictId).Result.Name,
                Note = x.Note,
                Status = x.Status,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(WardQueryCombobox request, CancellationToken cancellationToken)
        {
            var wards = await _wardRepository.GetByDistrictId(request.DistrictId);
            var result = wards.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
