using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Cryptography.X509Certificates;

namespace EA.Application.PO.Queries
{

    public class OrganizationInfoQueryAll : IQuery<IEnumerable<OrganizationInfoDto>>
    {
        public OrganizationInfoQueryAll()
        {
        }
    }

    public class OrganizationInfoQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public OrganizationInfoQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class OrganizationInfoQueryCheckCode : IQuery<bool>
    {

        public OrganizationInfoQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class OrganizationInfoQueryById : IQuery<OrganizationInfoDto>
    {
        public OrganizationInfoQueryById()
        {
        }

        public OrganizationInfoQueryById(Guid Id)
        {
            OrganizationInfoId = Id;
        }

        public Guid OrganizationInfoId { get; set; }
    }
    public class OrganizationInfoPagingQuery : ListQuery, IQuery<PagingResponse<OrganizationInfoDto>>
    {
        public OrganizationInfoPagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Status = status;
        }

        public OrganizationInfoPagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Status = status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }
    }

    public class OrganizationInfoQueryHandler : IQueryHandler<OrganizationInfoQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<OrganizationInfoQueryAll, IEnumerable<OrganizationInfoDto>>,
                                             IQueryHandler<OrganizationInfoQueryCheckCode, bool>,
                                             IQueryHandler<OrganizationInfoQueryById, OrganizationInfoDto>,
                                             IQueryHandler<OrganizationInfoPagingQuery, PagingResponse<OrganizationInfoDto>>
    {
        private readonly IOrganizationInfoRepository _OrganizationInfoRepository;
        public OrganizationInfoQueryHandler(IOrganizationInfoRepository OrganizationInfoRespository)
        {
            _OrganizationInfoRepository = OrganizationInfoRespository;
        }
        public async Task<bool> Handle(OrganizationInfoQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _OrganizationInfoRepository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<OrganizationInfoDto> Handle(OrganizationInfoQueryById request, CancellationToken cancellationToken)
        {
            var x = await _OrganizationInfoRepository.GetById(request.OrganizationInfoId);
            var result = new OrganizationInfoDto()
            {
                //Id = x.Id,
                //VendorId = x.VendorId,
                //Code = x.Code,
                //Name = x.Name,
                //MainOrganization = x.MainOrganization,
                //OrganizationId = x.OrganizationId,
                //Representative = x.Representative,
                //Phone = x.Phone,
                //Status = x.Status,
                //DisplayOrder = x.DisplayOrder,
                //CreatedBy = x.CreatedBy,
                //CreatedDate = x.CreatedDate,
                //UpdatedBy = x.UpdatedBy,
                //UpdatedDate = x.UpdatedDate
            };
            return result;
        }

        public async Task<PagingResponse<OrganizationInfoDto>> Handle(OrganizationInfoPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<OrganizationInfoDto>();
            var count = await _OrganizationInfoRepository.FilterCount(request.Keyword, request.Status);
            var OrganizationInfos = await _OrganizationInfoRepository.Filter(request.Keyword, request.Status, request.PageSize, request.PageIndex);
            var data = OrganizationInfos.Select(x => new OrganizationInfoDto()
            {
                //Id = x.Id,
                //VendorId = x.VendorId,
                //Code = x.Code,
                //Name = x.Name,
                //MainOrganization = x.MainOrganization,
                //OrganizationId = x.OrganizationId,
                //Representative = x.Representative,
                //Phone = x.Phone,
                //Status = x.Status,
                //DisplayOrder = x.DisplayOrder,
                //CreatedBy = x.CreatedBy,
                //CreatedDate = x.CreatedDate,
                //UpdatedBy = x.UpdatedBy,
                //UpdatedDate = x.UpdatedDate
            });
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<IEnumerable<OrganizationInfoDto>> Handle(OrganizationInfoQueryAll request, CancellationToken cancellationToken)
        {
            var OrganizationInfos = await _OrganizationInfoRepository.GetAll();
            var result = OrganizationInfos.Select(x => new OrganizationInfoDto()
            {
                //Id = x.Id,
                //VendorId = x.VendorId,
                //Code = x.Code,
                //Name = x.Name,
                //MainOrganization = x.MainOrganization,
                //OrganizationId = x.OrganizationId,
                //Representative = x.Representative,
                //Phone = x.Phone,
                //Status = x.Status,
                //DisplayOrder = x.DisplayOrder,
                //CreatedBy = x.CreatedBy,
                //CreatedDate = x.CreatedDate,
                //UpdatedBy = x.UpdatedBy,
                //UpdatedDate = x.UpdatedDate
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(OrganizationInfoQueryComboBox request, CancellationToken cancellationToken)
        {

            var OrganizationInfos = await _OrganizationInfoRepository.GetListCbx(request.Status);
            var result = OrganizationInfos.Where(x => x.Status == 1).Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name
            });
            return result;
        }
    }
}
