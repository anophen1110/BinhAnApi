using EA.NetDevPack.Messaging;
using MediatR;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;

namespace EA.Application.PO.Commands.Handler
{
    internal class ReceiptGoodCommandHandler : CommandHandler,
        IRequestHandler<ReceiptGoodAddCommand, ValidationResult>,
        IRequestHandler<ReceiptGoodDeleteCommand, ValidationResult>,
        IRequestHandler<ReceiptGoodEditCommand, ValidationResult>
    {
        private readonly IReceiptGoodRepository _ReceiptGoodRepository;
        public ReceiptGoodCommandHandler(IReceiptGoodRepository ReceiptGoodRepository)
        {
            _ReceiptGoodRepository = ReceiptGoodRepository;
        }
        public void Dispose()
        {
            _ReceiptGoodRepository.Dispose();
        }
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(ReceiptGoodAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReceiptGood(_ReceiptGoodRepository)) return request.ValidationResult;
            var ReceiptGood = new ReceiptGood
            {
                Code = request.Code,
                Date = request.Date,
                RequestImportWarehouseCode = request.RequestImportWarehouseCode,
                DeliveryCondition = request.DeliveryCondition,
                ShippingUnitId = request.ShippingUnitId,
                ShippingUnitCode = request.ShippingUnitCode,
                ShippingUnitName = request.ShippingUnitName,
                ShippingMethod = request.ShippingMethod,
                PackingMethod = request.PackingMethod,
                DeparturePortCode = request.DeparturePortCode,
                ArrivalPortCode = request.ArrivalPortCode,
                Etd = request.Etd,
                Eta = request.Eta,
                Atd = request.Atd,
                Ata = request.Ata,
                BillOfLadingNumber = request.BillOfLadingNumber,
                DisplayOrder = request.DisplayOrder,
                CreatedDate = request.CreatedDate,
                CreatedBy = request.CreatedBy,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate,
                UpdatedByName = request.UpdatedByName,
                CreatedByName = request.CreatedByName
            };

            //add domain event
            //ReceiptGood.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _ReceiptGoodRepository.Add(ReceiptGood);
            return await Commit(_ReceiptGoodRepository.UnitOfWork);
        }
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(ReceiptGoodEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReceiptGood(_ReceiptGoodRepository)) return request.ValidationResult;
            var ReceiptGood = new ReceiptGood
            {
                Code = request.Code,
                Date = request.Date,
                RequestImportWarehouseCode = request.RequestImportWarehouseCode,
                DeliveryCondition = request.DeliveryCondition,
                ShippingUnitId = request.ShippingUnitId,
                ShippingUnitCode = request.ShippingUnitCode,
                ShippingUnitName = request.ShippingUnitName,
                ShippingMethod = request.ShippingMethod,
                PackingMethod = request.PackingMethod,
                DeparturePortCode = request.DeparturePortCode,
                ArrivalPortCode = request.ArrivalPortCode,
                Etd = request.Etd,
                Eta = request.Eta,
                Atd = request.Atd,
                Ata = request.Ata,
                BillOfLadingNumber = request.BillOfLadingNumber,
                DisplayOrder = request.DisplayOrder,
                CreatedDate = request.CreatedDate,
                CreatedBy = request.CreatedBy,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate,
                UpdatedByName = request.UpdatedByName,
                CreatedByName = request.CreatedByName
            };

            //add domain event
            //ReceiptGood.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _ReceiptGoodRepository.Update(ReceiptGood);
            return await Commit(_ReceiptGoodRepository.UnitOfWork);
        }
        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(ReceiptGoodDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReceiptGood(_ReceiptGoodRepository)) return request.ValidationResult;
            var ReceiptGood = new ReceiptGood
            {
                Id = request.Id
            };

            //add domain event
            //ReceiptGood.AddDomainEvent(new UserAddEvent(user.Id, user.LoginId, user.FullName));

            _ReceiptGoodRepository.Remove(ReceiptGood);
            return await Commit(_ReceiptGoodRepository.UnitOfWork);
        }
    }
}
