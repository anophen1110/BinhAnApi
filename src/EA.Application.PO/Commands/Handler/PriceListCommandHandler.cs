using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EA.Application.PO.Commands
{
    internal class PriceListCommandHandler : CommandHandler,
        IRequestHandler<PriceListAddCommand, ValidationResult>,
        IRequestHandler<PriceListDeleteCommand, ValidationResult>,
        IRequestHandler<PriceListEditCommand, ValidationResult>,
        IRequestHandler<PriceListUploadFileCommand, ValidationResult>
    {
        private readonly IPriceListRepository _repository;
        private readonly IPriceListDetailRepository _priceListDetailRepository;
        private readonly IContextUser _context;

        public PriceListCommandHandler(
            IPriceListRepository priceListRepository,
            IPriceListDetailRepository priceListDetailRepository,
            IContextUser context
            )
        {
            _repository = priceListRepository;
            _priceListDetailRepository = priceListDetailRepository;
            _context = context;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(PriceListAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPriceList(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdByname = _context.UserClaims.FullName;
            var createdDate = DateTime.Now;
            var PriceList = new PriceList
            {
                Id = request.Id,
                OrganizationId= request.OrganizationId,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Currency = request.Currency,
                CurrencyName = request.CurrencyName,
                DisplayOrder = request.DisplayOrder,
                Type = request.Type,
                ObjectGroupId = request.ObjectGroupId,
                ObjectGroupCode = request.ObjectGroupCode,
                ObjectGroupName = request.ObjectGroupName,
                ObjectId = request.ObjectId,
                ObjectCode = request.ObjectCode,
                ObjectName = request.ObjectName,
                ParentId = request.ParentId,
                CreatedDate = createdDate,
                CreatedBy = createdBy,
                CreatedByName = createdByname,
                DataOption1 = request.DataOption1,
                DataOption2 = request.DataOption2,
                DataOption3 = request.DataOption3,
                DataOption4 = request.DataOption4,
                DataOption5 = request.DataOption5,
                DataOption6 = request.DataOption6,
                DataOption7 = request.DataOption7,
                DataOption8 = request.DataOption8,
                DataOption9 = request.DataOption9,
                DataOption10 = request.DataOption10,
                DataOption11 = request.DataOption11,
                DataOption12 = request.DataOption12,
                DataOption13 = request.DataOption13,
                DataOption14 = request.DataOption14,
                DataOption15 = request.DataOption15,
                DataOption16 = request.DataOption16,
                DataOption17 = request.DataOption17,
                DataOption18 = request.DataOption18,
                DataOption19 = request.DataOption19,
                DataOption20 = request.DataOption20,
                DataOption21 = request.DataOption21,
                DataOption22 = request.DataOption22,
                DataOption23 = request.DataOption23,
                DataOption24 = request.DataOption24,
                DataOption25 = request.DataOption25,
                DataOption26 = request.DataOption26,
                DataOption27 = request.DataOption27,
                DataOption28 = request.DataOption28,
                DataOption29 = request.DataOption29,
                DataOption30 = request.DataOption30,
            };

            _repository.Add(PriceList);

            if (request.PriceListDetail?.Count > 0)
            {
                List<PriceListDetail> list = new List<PriceListDetail>();
                foreach (var u in request.PriceListDetail)
                {
                    var detail = new PriceListDetail()
                    {
                        Id = Guid.NewGuid(),
                        PriceListId = request.Id,
                        ProductId = u.ProductId,
                        ProductCode = u.ProductCode,
                        ProductName = u.ProductName,
                        UnitType = u.UnitType,
                        UnitCode = u.UnitCode,
                        UnitName = u.UnitName,
                        CurrencyCode = u.CurrencyCode,
                        CurrencyName = u.CurrencyName,
                        QuantityMin = u.QuantityMin,
                        Type = u.Type,
                        FixPrice = u.FixPrice,
                        TypeDiscount = u.TypeDiscount,
                        DiscountRate = u.DiscountRate,
                        DiscountValue = u.DiscountValue,
                        DisplayOrder = u.DisplayOrder,
                        Moq = u.Moq,
                        IsMoq = u.IsMoq,
                        UnitPriceBuy = u.UnitPriceBuy,
                        Ratio = u.Ratio,
                        ShippingCostsPercent = u.ShippingCostsPercent,
                        TaxImportPercent = u.TaxImportPercent,
                        TaxTTDBPercent = u.TaxTTDBPercent,
                        TaxBVMTPercent = u.TaxBVMTPercent,
                        TaxOtherPercent1 = u.TaxOtherPercent1,
                        TaxOtherPercent2 = u.TaxOtherPercent2,
                        Price = u.Price,
                        Note = u.Note,
                        CreatedDate = createdDate,
                        CreatedBy = createdBy,
                        CreatedByName = createdByname
                    };
                    list.Add(detail);
                }
                _priceListDetailRepository.Add(list);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PriceListDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPriceList(_repository)) return request.ValidationResult;
            var PriceList = new PriceList
            {
                Id = request.Id
            };

            _repository.Remove(PriceList);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PriceListEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPriceList(_repository)) return request.ValidationResult;
            var updatedBy = _context.GetUserId();
            var updatedByname = _context.UserClaims.FullName;
            var updatedDate = DateTime.Now;
            var obj = await _repository.GetById(request.Id);

            if (request.IsUploadFile == true)
            {
                obj.File = request.File;
                _repository.Update(obj);
                return await Commit(_repository.UnitOfWork);
            }

            obj.Code = request.Code;
            obj.Name = request.Name;
            obj.Description = request.Description;
            obj.Status = request.Status;
            obj.StartDate = request.StartDate;
            obj.EndDate = request.EndDate;
            obj.Currency = request.Currency;
            obj.CurrencyName = request.CurrencyName;
            obj.DisplayOrder = request.DisplayOrder;
            obj.Type = request.Type;
            obj.ObjectGroupId = request.ObjectGroupId;
            obj.ObjectGroupCode = request.ObjectGroupCode;
            obj.ObjectGroupName = request.ObjectGroupName;
            obj.ObjectId = request.ObjectId;
            obj.ObjectCode = request.ObjectCode;
            obj.ObjectName = request.ObjectName;
            obj.ParentId = request.ParentId;
            obj.UpdatedDate = updatedDate;
            obj.UpdatedBy = updatedBy;
            obj.UpdatedByName = updatedByname;
            obj.File = request.File;
            obj.DataOption1 = request.DataOption1;
            obj.DataOption2 = request.DataOption2;
            obj.DataOption3 = request.DataOption3;
            obj.DataOption4 = request.DataOption4;
            obj.DataOption5 = request.DataOption5;
            obj.DataOption6 = request.DataOption6;
            obj.DataOption7 = request.DataOption7;
            obj.DataOption8 = request.DataOption8;
            obj.DataOption9 = request.DataOption9;
            obj.DataOption10 = request.DataOption10;
            obj.DataOption11 = request.DataOption11;
            obj.DataOption12 = request.DataOption12;
            obj.DataOption13 = request.DataOption13;
            obj.DataOption14 = request.DataOption14;
            obj.DataOption15 = request.DataOption15;
            obj.DataOption16 = request.DataOption16;
            obj.DataOption17 = request.DataOption17;
            obj.DataOption18 = request.DataOption18;
            obj.DataOption19 = request.DataOption19;
            obj.DataOption20 = request.DataOption20;
            obj.DataOption21 = request.DataOption21;
            obj.DataOption22 = request.DataOption22;
            obj.DataOption23 = request.DataOption23;
            obj.DataOption24 = request.DataOption24;
            obj.DataOption25 = request.DataOption25;
            obj.DataOption26 = request.DataOption26;
            obj.DataOption27 = request.DataOption27;
            obj.DataOption28 = request.DataOption28;
            obj.DataOption29 = request.DataOption29;
            obj.DataOption30 = request.DataOption30;

            _repository.Update(obj);

            if (request.DeletePriceListDetail?.Count > 0)
            {
                foreach (var d in request.DeletePriceListDetail)
                {
                    var itemDel = await _priceListDetailRepository.GetById(d.Id);
                    if (itemDel is not null)
                    {
                        _priceListDetailRepository.Remove(itemDel);
                    }
                }
            }

            if (request.PriceListDetail?.Count > 0)
            {
                foreach (var d in request.PriceListDetail)
                {
                    var detail = await _priceListDetailRepository.GetById(d.Id);
                    if (detail is null)
                    {
                        var data = new PriceListDetail()
                        {
                            Id = Guid.NewGuid(),
                            PriceListId = request.Id,
                            ProductId = d.ProductId,
                            ProductCode = d.ProductCode,
                            ProductName = d.ProductName,
                            UnitType = d.UnitType,
                            UnitCode = d.UnitCode,
                            UnitName = d.UnitName,
                            CurrencyCode = d.CurrencyCode,
                            CurrencyName = d.CurrencyName,
                            QuantityMin = d.QuantityMin,
                            Type = d.Type,
                            FixPrice = d.FixPrice,
                            TypeDiscount = d.TypeDiscount,
                            DiscountRate = d.DiscountRate,
                            DiscountValue = d.DiscountValue,
                            Moq = d.Moq,
                            IsMoq = d.IsMoq,
                            UnitPriceBuy = d.UnitPriceBuy,
                            Ratio = d.Ratio,
                            ShippingCostsPercent = d.ShippingCostsPercent,
                            TaxImportPercent = d.TaxImportPercent,
                            TaxTTDBPercent = d.TaxTTDBPercent,
                            TaxBVMTPercent = d.TaxBVMTPercent,
                            TaxOtherPercent1 = d.TaxOtherPercent1,
                            TaxOtherPercent2 = d.TaxOtherPercent2,
                            Price = d.Price,
                            Note = d.Note,
                            UpdatedBy = updatedBy,
                            UpdatedDate = updatedDate,
                            UpdatedByName = updatedByname,
                            DisplayOrder = d.DisplayOrder

                        };
                        _priceListDetailRepository.Add(data);
                    }
                    else
                    {
                        detail.ProductId = d.ProductId;
                        detail.ProductCode = d.ProductCode;
                        detail.ProductName = d.ProductName;
                        detail.UnitType = d.UnitType;
                        detail.UnitCode = d.UnitCode;
                        detail.UnitName = d.UnitName;
                        detail.CurrencyCode = d.CurrencyCode;
                        detail.CurrencyName = d.CurrencyName;
                        detail.QuantityMin = d.QuantityMin;
                        detail.Type = d.Type;
                        detail.FixPrice = d.FixPrice;
                        detail.TypeDiscount = d.TypeDiscount;
                        detail.DiscountRate = d.DiscountRate;
                        detail.DiscountValue = d.DiscountValue;
                        detail.Moq = d.Moq;
                        detail.IsMoq = d.IsMoq;
                        detail.UnitPriceBuy = d.UnitPriceBuy;
                        detail.Ratio = d.Ratio;
                        detail.ShippingCostsPercent = d.ShippingCostsPercent;
                        detail.TaxImportPercent = d.TaxImportPercent;
                        detail.TaxTTDBPercent = d.TaxTTDBPercent;
                        detail.TaxBVMTPercent = d.TaxBVMTPercent;
                        detail.TaxOtherPercent1 = d.TaxOtherPercent1;
                        detail.TaxOtherPercent2 = d.TaxOtherPercent2;
                        detail.Price = d.Price;
                        detail.Note = d.Note;
                        detail.UpdatedBy = updatedBy;
                        detail.UpdatedDate = updatedDate;
                        detail.UpdatedByName = updatedByname;
                        detail.DisplayOrder = d.DisplayOrder;

                        _priceListDetailRepository.Update(detail);
                    }
                }
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PriceListUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
    }
}
