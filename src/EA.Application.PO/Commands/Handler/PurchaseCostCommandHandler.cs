using EA.NetDevPack.Messaging;
using MediatR;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;

namespace EA.Application.PO.Commands.Handler
{
    internal class PurchaseCostCommandHandler : CommandHandler,
        IRequestHandler<PurchaseCostAddCommand, ValidationResult>,
        IRequestHandler<PurchaseCostDeleteCommand, ValidationResult>,
        IRequestHandler<PurchaseCostEditCommand, ValidationResult>
    {
        private readonly IPurchaseCostRepository _PurchaseCostRepository;
        public PurchaseCostCommandHandler(IPurchaseCostRepository PurchaseCostRepository)
        {
            _PurchaseCostRepository = PurchaseCostRepository;
        }
        public void Dispose()
        {
            _PurchaseCostRepository.Dispose();
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(PurchaseCostAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseCost(_PurchaseCostRepository)) return request.ValidationResult;
            var PurchaseCost = new PurchaseCost
            {
                CostId = request.CostId,
                CostCode = request.CostCode,
                CostName = request.CostName,
                AmountCost = request.AmountCost,
                AmountCostQd = request.AmountCostQd,
                CurrencyCode = request.CurrencyCode,
                Calculation = request.Calculation,
                ExchangeRate = request.ExchangeRate,
                TaxId = request.TaxId,
                Tax = request.Tax,
                TaxRate = request.TaxRate,
                AmountTax = request.AmountTax,
                CustomsDeclarationNumber = request.CustomsDeclarationNumber,
                BillOfLadingNumber = request.BillOfLadingNumber,
                InvoiceCode = request.InvoiceCode,
                InvoiceDate = request.InvoiceDate,
                InvoiceForm = request.InvoiceForm,
                InvoiceSymbol = request.InvoiceSymbol,
                ServiceProviderId = request.ServiceProviderId,
                ServiceProviderCode = request.ServiceProviderCode,
                ServiceProviderName = request.ServiceProviderName,
                ShippingUnitId = request.ShippingUnitId,
                ShippingUnitCode = request.ShippingUnitCode,
                ShippingUnitName = request.ShippingUnitName,
                ShippingDate = request.ShippingDate,
                Note = request.Note,
                DisplayOrder = request.DisplayOrder,
                CreatedDate = request.CreatedDate,
                CreatedBy = request.CreatedBy,
                CreatedByName = request.CreatedByName
            };

            //add domain event
            //PurchaseCost.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _PurchaseCostRepository.Add(PurchaseCost);
            return await Commit(_PurchaseCostRepository.UnitOfWork);
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(PurchaseCostEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseCost(_PurchaseCostRepository)) return request.ValidationResult;
            PurchaseCost item = await _PurchaseCostRepository.GetById(request.Id);
            item.CostId = request.CostId;
            item.CostCode = request.CostCode;
            item.CostName = request.CostName;
            item.AmountCost = request.AmountCost;
            item.AmountCostQd = request.AmountCostQd;
            item.CurrencyCode = request.CurrencyCode;
            item.Calculation = request.Calculation;
            item.ExchangeRate = request.ExchangeRate;
            item.TaxId = request.TaxId;
            item.Tax = request.Tax;
            item.TaxRate = request.TaxRate;
            item.AmountTax = request.AmountTax;
            item.CustomsDeclarationNumber = request.CustomsDeclarationNumber;
            item.BillOfLadingNumber = request.BillOfLadingNumber;
            item.InvoiceCode = request.InvoiceCode;
            item.InvoiceDate = request.InvoiceDate;
            item.InvoiceForm = request.InvoiceForm;
            item.InvoiceSymbol = request.InvoiceSymbol;
            item.ServiceProviderId = request.ServiceProviderId;
            item.ServiceProviderCode = request.ServiceProviderCode;
            item.ServiceProviderName = request.ServiceProviderName;
            item.ShippingUnitId = request.ShippingUnitId;
            item.ShippingUnitCode = request.ShippingUnitCode;
            item.ShippingUnitName = request.ShippingUnitName;
            item.ShippingDate = request.ShippingDate;
            item.Note = request.Note;
            item.DisplayOrder = request.DisplayOrder;
            item.UpdatedBy = request.UpdatedBy;
            item.UpdatedDate = request.UpdatedDate;
            item.UpdatedByName = request.UpdatedByName;
            
            //add domain event
            //PurchaseCost.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _PurchaseCostRepository.Update(item);
            return await Commit(_PurchaseCostRepository.UnitOfWork);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(PurchaseCostDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseCost(_PurchaseCostRepository)) return request.ValidationResult;
            var PurchaseCost = new PurchaseCost
            {
                Id = request.Id
            };

            //add domain event
            //PurchaseCost.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _PurchaseCostRepository.Remove(PurchaseCost);
            return await Commit(_PurchaseCostRepository.UnitOfWork);
        }
    }
}
