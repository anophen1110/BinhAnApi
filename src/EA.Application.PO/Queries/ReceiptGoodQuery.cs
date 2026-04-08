using EA.NetDevPack.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using EA.Domain.PO.Models;

namespace EA.Application.PO.Queries
{
    public class ReceiptGoodQueryAll : IQuery<IEnumerable<ReceiptGoodDto>>
    {
        public ReceiptGoodQueryAll()
        {
        }
    }
    public class ReceiptGoodQueryById : IQuery<ReceiptGoodDto>
    {
        public ReceiptGoodQueryById()
        {
        }

        public ReceiptGoodQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
    public class ReceiptGoodQueryHandler : IQueryHandler<ReceiptGoodQueryAll, IEnumerable<ReceiptGoodDto>>, IQueryHandler<ReceiptGoodQueryById, ReceiptGoodDto>
    {
        private readonly IReceiptGoodRepository _ReceiptGoodRepository;
        public ReceiptGoodQueryHandler(IReceiptGoodRepository groupCategoryRespository)
        {
            _ReceiptGoodRepository = groupCategoryRespository;
        }

        public async Task<IEnumerable<ReceiptGoodDto>> Handle(ReceiptGoodQueryAll request, CancellationToken cancellationToken)
        {
            var ReceiptGood = await _ReceiptGoodRepository.GetAll();
            var result = ReceiptGood.Select(x => new ReceiptGoodDto()
            {
                Code = x.Code,
                Date = x.Date,
                RequestImportWarehouseCode = x.RequestImportWarehouseCode,
                DeliveryCondition = x.DeliveryCondition,
                ShippingUnitId = x.ShippingUnitId,
                ShippingUnitCode = x.ShippingUnitCode,
                ShippingUnitName = x.ShippingUnitName,
                ShippingMethod = x.ShippingMethod,
                PackingMethod = x.PackingMethod,
                DeparturePortCode = x.DeparturePortCode,
                ArrivalPortCode = x.ArrivalPortCode,
                Etd = x.Etd,
                Eta = x.Eta,
                Atd = x.Atd,
                Ata = x.Ata,
                BillOfLadingNumber = x.BillOfLadingNumber,
                DisplayOrder = x.DisplayOrder,
                CreatedDate = x.CreatedDate,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                UpdatedDate = x.UpdatedDate,
                UpdatedByName = x.UpdatedByName,
                CreatedByName = x.CreatedByName
            });
            return result;
        }
        public async Task<ReceiptGoodDto> Handle(ReceiptGoodQueryById request, CancellationToken cancellationToken)
        {
            var ReceiptGood = await _ReceiptGoodRepository.GetById(request.Id);
            var result = new ReceiptGoodDto()
            {
                Code = ReceiptGood.Code,
                Date = ReceiptGood.Date,
                RequestImportWarehouseCode = ReceiptGood.RequestImportWarehouseCode,
                DeliveryCondition = ReceiptGood.DeliveryCondition,
                ShippingUnitId = ReceiptGood.ShippingUnitId,
                ShippingUnitCode = ReceiptGood.ShippingUnitCode,
                ShippingUnitName = ReceiptGood.ShippingUnitName,
                ShippingMethod = ReceiptGood.ShippingMethod,
                PackingMethod = ReceiptGood.PackingMethod,
                DeparturePortCode = ReceiptGood.DeparturePortCode,
                ArrivalPortCode = ReceiptGood.ArrivalPortCode,
                Etd = ReceiptGood.Etd,
                Eta = ReceiptGood.Eta,
                Atd = ReceiptGood.Atd,
                Ata = ReceiptGood.Ata,
                BillOfLadingNumber = ReceiptGood.BillOfLadingNumber,
                DisplayOrder = ReceiptGood.DisplayOrder,
                CreatedDate = ReceiptGood.CreatedDate,
                CreatedBy = ReceiptGood.CreatedBy,
                UpdatedBy = ReceiptGood.UpdatedBy,
                UpdatedDate = ReceiptGood.UpdatedDate,
                UpdatedByName = ReceiptGood.UpdatedByName,
                CreatedByName = ReceiptGood.CreatedByName
            };
            return result;
        }
    }
}