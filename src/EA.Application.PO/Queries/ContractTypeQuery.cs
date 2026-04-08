using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Net;

namespace EA.Application.PO.Queries
{

    public class ContractTypeQueryAll : IQuery<IEnumerable<ContractTypeDto>>
    {
        public ContractTypeQueryAll()
        {
        }
    }

    public class ContractTypeQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public ContractTypeQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class ContractTypeQueryCheckCode : IQuery<bool>
    {

        public ContractTypeQueryCheckCode(string code)
        {
            Number = code;
        }

        public string Number { get; set; }
    }
    public class ContractTypeQueryById : IQuery<ContractTypeDto>
    {
        public ContractTypeQueryById()
        {
        }

        public ContractTypeQueryById(Guid Id)
        {
            ContractTypeId = Id;
        }

        public Guid ContractTypeId { get; set; }
    }

    public class ContractTypePagingQuery : ListQuery, IQuery<PagingResponse<ContractTypeDto>>
    {
        public ContractTypePagingQuery(string? keyword, int? status, int pageSize, int pageIndex) : base(pageSize, pageIndex)
        {
            Keyword = keyword;
            Status = status;
        }

        public ContractTypePagingQuery(string? keyword, int? status, int pageSize, int pageIndex, SortingInfo[] sortingInfos) : base(pageSize, pageIndex, sortingInfos)
        {
            Keyword = keyword;
            Status = status;
        }

        public string? Keyword { get; set; }
        public int? Status { get; set; }
    }

    public class ContractTypeQueryHandler : IQueryHandler<ContractTypeQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<ContractTypeQueryAll, IEnumerable<ContractTypeDto>>,
                                             IQueryHandler<ContractTypeQueryCheckCode, bool>,
                                             IQueryHandler<ContractTypeQueryById, ContractTypeDto>,
                                            IQueryHandler<ContractTypePagingQuery, PagingResponse<ContractTypeDto>>
    {
        private readonly IContractTypeRepository _contractTypeRepository;
        public ContractTypeQueryHandler(
            IContractTypeRepository contractTypeRepository
            )
        {
            _contractTypeRepository = contractTypeRepository;
        }
        public async Task<bool> Handle(ContractTypeQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _contractTypeRepository.GetByCode(request.Number);
            if (data is null)
            {
                return false;
            }
            return true;
        }
        public async Task<PagingResponse<ContractTypeDto>> Handle(ContractTypePagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagingResponse<ContractTypeDto>();
            var count = await _contractTypeRepository.FilterCount(request.Keyword, request.Status);
            var ContractTypes = await _contractTypeRepository.Filter(request.Keyword, request.Status, request.PageSize, request.PageIndex);
            var data = ContractTypes.OrderByDescending(x => x.CreatedDate).Select(ContractType => new ContractTypeDto()
            {
                Id = ContractType.Id,
                Code = ContractType.Code,
                Name = ContractType.Name,
                Description = ContractType.Description,
                CheckBoxA = ContractType.CheckBoxA,
                CheckBoxB = ContractType.CheckBoxB,
                Status = ContractType.Status,
                CreatedBy = ContractType.CreatedBy,
                CreatedDate = ContractType.CreatedDate,
                UpdatedBy = ContractType.UpdatedBy,
                UpdatedDate = ContractType.UpdatedDate,
                CreatedByName= ContractType.CreatedByName,
                UpdatedByName= ContractType.UpdatedByName,
                OrganizationId = ContractType.OrganizationId,
            });
            response.Items = data;
            response.Total = count; response.Count = count;
            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.Successful();
            return response;
        }

        public async Task<ContractTypeDto> Handle(ContractTypeQueryById request, CancellationToken cancellationToken)
        {
            var item = await _contractTypeRepository.GetById(request.ContractTypeId);

            var result = new ContractTypeDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Description = item.Description,
                CheckBoxA = item.CheckBoxA,
                CheckBoxB = item.CheckBoxB,
                Status = item.Status,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedDate = item.UpdatedDate,
                CreatedByName = item.CreatedByName,
                UpdatedByName = item.UpdatedByName,
                OrganizationId = item.OrganizationId,
            };
            return result;
        }

        public async Task<IEnumerable<ContractTypeDto>> Handle(ContractTypeQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _contractTypeRepository.GetAll();
            var result = datas.Select(a => new ContractTypeDto()
            {
                Id = a.Id,
                Code = a.Code,
                Name = a.Name,
                Description = a.Description,
                Status = a.Status,
                CreatedBy = a.CreatedBy,
                CreatedDate = a.CreatedDate,
                UpdatedBy = a.UpdatedBy,
                UpdatedDate = a.UpdatedDate,
                CreatedByName = a.CreatedByName,
                UpdatedByName = a.UpdatedByName,
                OrganizationId = a.OrganizationId,
            });
            return result;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(ContractTypeQueryComboBox request, CancellationToken cancellationToken)
        {
            var ContractTypes = await _contractTypeRepository.GetListCbx(request.Status);
            var result = ContractTypes.Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Name,
                Type= x.CheckBoxA == true&& x.CheckBoxB == true ? 3:x.CheckBoxA==true ? 0: x.CheckBoxB == true ? 1:null//0:Hợp đồng 3 bên ;1: Hợp đồng nguyên tắc
            });
            return result;
        }
    }
}
