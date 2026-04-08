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
    public class PurchaseCostQueryAll : IQuery<IEnumerable<PurchaseCostDto>>
    {
        public PurchaseCostQueryAll()
        {
        }
    }
    public class PurchaseCostQueryById : IQuery<PurchaseCostDto>
    {
        public PurchaseCostQueryById()
        {
        }

        public PurchaseCostQueryById(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
    public class PurchaseCostQueryHandler : IQueryHandler<PurchaseCostQueryAll, IEnumerable<PurchaseCostDto>>, IQueryHandler<PurchaseCostQueryById, PurchaseCostDto>
    {
        private readonly IPurchaseCostRepository _PurchaseCostRepository;
        public PurchaseCostQueryHandler(IPurchaseCostRepository groupCategoryRespository)
        {
            _PurchaseCostRepository = groupCategoryRespository;
        }

        public async Task<IEnumerable<PurchaseCostDto>> Handle(PurchaseCostQueryAll request, CancellationToken cancellationToken)
        {
            var PurchaseCost = await _PurchaseCostRepository.GetAll();
            var result = PurchaseCost.Select(x => new PurchaseCostDto()
            {
                 CostId = x.CostId,
                CostCode = x.CostCode,
                CostName = x.CostName,
                AmountCost = x.AmountCost,
                AmountCostQd = x.AmountCostQd,
                CurrencyCode = x.CurrencyCode,
                Calculation = x.Calculation,
                ExchangeRate = x.ExchangeRate,
                TaxId = x.TaxId,
                Tax = x.Tax,
                TaxRate = x.TaxRate,
                AmountTax = x.AmountTax,
                CustomsDeclarationNumber = x.CustomsDeclarationNumber,
                BillOfLadingNumber = x.BillOfLadingNumber,
                InvoiceCode = x.InvoiceCode,
                InvoiceDate = x.InvoiceDate,
                InvoiceForm = x.InvoiceForm,
                InvoiceSymbol = x.InvoiceSymbol,
                ServiceProviderId = x.ServiceProviderId,
                ServiceProviderCode = x.ServiceProviderCode,
                ServiceProviderName = x.ServiceProviderName,
                ShippingUnitId = x.ShippingUnitId,
                ShippingUnitCode = x.ShippingUnitCode,
                ShippingUnitName = x.ShippingUnitName,
                ShippingDate = x.ShippingDate,
                Note = x.Note,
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
        public async Task<PurchaseCostDto> Handle(PurchaseCostQueryById request, CancellationToken cancellationToken)
        {
            var PurchaseCost = await _PurchaseCostRepository.GetById(request.Id);
            var result = new PurchaseCostDto()
            {
                CostId = PurchaseCost.CostId,
                CostCode = PurchaseCost.CostCode,
                CostName = PurchaseCost.CostName,
                AmountCost = PurchaseCost.AmountCost,
                AmountCostQd = PurchaseCost.AmountCostQd,
                CurrencyCode = PurchaseCost.CurrencyCode,
                Calculation = PurchaseCost.Calculation,
                ExchangeRate = PurchaseCost.ExchangeRate,
                TaxId = PurchaseCost.TaxId,
                Tax = PurchaseCost.Tax,
                TaxRate = PurchaseCost.TaxRate,
                AmountTax = PurchaseCost.AmountTax,
                CustomsDeclarationNumber = PurchaseCost.CustomsDeclarationNumber,
                BillOfLadingNumber = PurchaseCost.BillOfLadingNumber,
                InvoiceCode = PurchaseCost.InvoiceCode,
                InvoiceDate = PurchaseCost.InvoiceDate,
                InvoiceForm = PurchaseCost.InvoiceForm,
                InvoiceSymbol = PurchaseCost.InvoiceSymbol,
                ServiceProviderId = PurchaseCost.ServiceProviderId,
                ServiceProviderCode = PurchaseCost.ServiceProviderCode,
                ServiceProviderName = PurchaseCost.ServiceProviderName,
                ShippingUnitId = PurchaseCost.ShippingUnitId,
                ShippingUnitCode = PurchaseCost.ShippingUnitCode,
                ShippingUnitName = PurchaseCost.ShippingUnitName,
                ShippingDate = PurchaseCost.ShippingDate,
                Note = PurchaseCost.Note,
                DisplayOrder = PurchaseCost.DisplayOrder,
                CreatedDate = PurchaseCost.CreatedDate,
                CreatedBy = PurchaseCost.CreatedBy,
                UpdatedBy = PurchaseCost.UpdatedBy,
                UpdatedDate = PurchaseCost.UpdatedDate,
                UpdatedByName = PurchaseCost.UpdatedByName,
                CreatedByName = PurchaseCost.CreatedByName
            };
            return result;
        }
    }
}