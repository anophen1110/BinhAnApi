using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Application.po.DTOs;
using EA.Domain.po.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using EA.Domain.po.Models;
using EA.Application.PO.DTOs;
using Newtonsoft.Json;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.NetDevPack.Context;

namespace EA.Application.po.Queries
{
    public class PurchaseRecommendQuery : IQuery<IEnumerable<PurchaseRecommendDto>>
    {
        public PurchaseRecommendQuery()
        {
        }
    }
    public class PurchaseRecommendQueryById : IQuery<PurchaseRecommendDto>
    {
        public PurchaseRecommendQueryById()
        {
        }

        public PurchaseRecommendQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
    public class PurchaseRecommendQueryHandler : IQueryHandler<PurchaseRecommendQuery, IEnumerable<PurchaseRecommendDto>>, IQueryHandler<PurchaseRecommendQueryById, PurchaseRecommendDto>
    {
        private readonly IPurchaseRecommendRepository _PurchaseRecommendRepository;
        private readonly IPurchaseRecommendDetailRepository _PurchaseRecommendDetailRepository;
        private readonly IContextUser _context;
        private readonly IWorkflowRepository _workflowRepository;
        public PurchaseRecommendQueryHandler(IPurchaseRecommendRepository groupCategoryRespository, IPurchaseRecommendDetailRepository purchaseRecommendDetailRepository,
             IContextUser context,
             IWorkflowRepository workflowRepository)
        {
            _PurchaseRecommendRepository = groupCategoryRespository;
            _PurchaseRecommendDetailRepository = purchaseRecommendDetailRepository;
            _context = context;
            _workflowRepository = workflowRepository;
        }

        public async Task<IEnumerable<PurchaseRecommendDto>> Handle(PurchaseRecommendQuery request, CancellationToken cancellationToken)
        {
            var PurchaseRecommend = await _PurchaseRecommendRepository.GetAll();
            var result = PurchaseRecommend.Select(x => new PurchaseRecommendDto()
            {
                Code = x.Code,
                CurrencyCode = x.CurrencyCode,
                CurrencyName = x.CurrencyName,
                TypeWorkflow = x.TypeWorkflow,
                Status = x.Status,
                Note = x.Note,
                CreatedBy = x.CreatedBy,
                CreatedDate = x.CreatedDate,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                CreatedByName = x.CreatedByName,
                UpdatedByName = x.UpdatedByName
            });
            return result;
        }
        public async Task<PurchaseRecommendDto> Handle(PurchaseRecommendQueryById request, CancellationToken cancellationToken)
        {
            var PurchaseRecommend = await _PurchaseRecommendRepository.GetById(request.Id);
            var details = await _PurchaseRecommendDetailRepository.GetByPurchaseRecommendId(request.Id);
            var result = new PurchaseRecommendDto()
            {
                Id = PurchaseRecommend.Id,
                Code = PurchaseRecommend.Code,
                Date = PurchaseRecommend.Date,
                CurrencyCode = PurchaseRecommend.CurrencyCode,
                CurrencyName = PurchaseRecommend.CurrencyName,
                TypeWorkflow = PurchaseRecommend.TypeWorkflow,
                Status = PurchaseRecommend.Status,
                Note = PurchaseRecommend.Note,
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(PurchaseRecommend.File) ? "" : PurchaseRecommend.File),
                CreatedBy = PurchaseRecommend.CreatedBy,
                CreatedDate = PurchaseRecommend.CreatedDate,
                UpdatedBy = PurchaseRecommend.UpdatedBy,
                UpdatedDate = PurchaseRecommend.UpdatedDate,
                CreatedByName = PurchaseRecommend.CreatedByName,
                UpdatedByName = PurchaseRecommend.UpdatedByName,
                Details = details.Select((x, i) => new PurchaseRecommendDetailDto()
                {
                    Id = x.Id,
                    PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                    QuantityRecommende = x.QuantityRecommende,
                    Note = x.Note,
                    VendorId1 = x.VendorId1,
                    VendorName1 = x.VendorName1,
                    UnitPrice1 = x.UnitPrice1,
                    Note1 = x.Note1,
                    VendorId2 = x.VendorId2,
                    VendorName2 = x.VendorName2,
                    UnitPrice2 = x.UnitPrice2,
                    Note2 = x.Note2,
                    VendorId3 = x.VendorId3,
                    VendorName3 = x.VendorName3,
                    UnitPrice3 = x.UnitPrice3,
                    Note3 = x.Note3,
                    Checkbox1 = x.Checkbox1,
                    Checkbox2 = x.Checkbox2,
                    Checkbox3 = x.Checkbox3,
                    DisplayOrder = x.DisplayOrder,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedDate = x.UpdatedDate,
                    CreatedByName = x.CreatedByName,
                    UpdatedByName = x.UpdatedByName,
                    ProductId = x.PurchaseRequestDetail.ProductId,
                    ProductCode = x.PurchaseRequestDetail.ProductCode,
                    ProductName = x.PurchaseRequestDetail.ProductName,
                    ProductCodeNcc = x.PurchaseRequestDetail.ProductCodeNcc,
                    ProductNameNcc = x.PurchaseRequestDetail.ProductNameNcc,
                    SubUnitCode = x.PurchaseRequestDetail.SubUnitCode,
                    SubUnitName = x.PurchaseRequestDetail.SubUnitName,
                    SubQuantity = x.PurchaseRequestDetail.SubQuantity,
                }).OrderBy(x => x.DisplayOrder).ToList()
            };
            return await WorkflowUtilities.GetAndMapWorkflowProcess(result, _context.UserId, _workflowRepository);
        }
    }
}