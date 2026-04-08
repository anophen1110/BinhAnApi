using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;

namespace EA.Application.PO.Commands
{
    internal class PurchaseRequestDetailCommandHandler : CommandHandler, IRequestHandler<PurchaseRequestDetailEditMultiCommand, ValidationResult>, IRequestHandler<ApprovalPRDCommand, ValidationResult>
    {
        private readonly IPurchaseRequestDetailRepository _repository;

        public PurchaseRequestDetailCommandHandler(
            IPurchaseRequestDetailRepository repository
            )
        {
            _repository = repository;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }
        public async Task<ValidationResult> Handle(PurchaseRequestDetailEditMultiCommand request, CancellationToken cancellationToken)
        {

            List<PurchaseRequestDetail> list = new List<PurchaseRequestDetail>();
            List<PurchaseRequestDetail> listAdd = new List<PurchaseRequestDetail>();

            var listdetail = await _repository.GetById(request.ListEditMulti.Select(x => x.Id).ToList());
            if (request.TypeEdit == "AssignedWork")
            {
                var lEdit = listdetail.Select(x =>
                {
                    var newI = request.ListEditMulti?.FirstOrDefault(y => y.Id == x.Id);
                    x.AsignedEmployeeId = newI.AsignedEmployeeId;
                    x.AsignedEmployeeCode= newI.AsignedEmployeeCode;
                    x.AsignedEmployeeName= newI.AsignedEmployeeName;
                    return x;
                }).ToList();
                _repository.Update(lEdit);
                return await Commit(_repository.UnitOfWork);
            }
            if (request.TypeEdit == "UpdateStatusPurchase")
            {
                var lEdit = listdetail.Select(x =>
                {
                    var newI = request.ListEditMulti?.FirstOrDefault(y => y.Id == x.Id);
                    x.StatusPurchase = newI.StatusPurchase;
                    return x;
                }).ToList();
                _repository.Update(lEdit);
                return await Commit(_repository.UnitOfWork);
            }
            for (var i = 0; i < request.ListEditMulti.Count; i++)
            {
                var item = request.ListEditMulti[i];
                var newI = listdetail?.FirstOrDefault(x => x.Id == item.Id);
                newI.PurchaseRequestDetailId = item.Id;
                newI.QuantityApproved = item.QuantityApproved;
                newI.Quantity = item.Quantity;
                newI.ChooseVendorId = item.ChooseVendorId;
                newI.ChooseVendorCode = item.ChooseVendorCode;
                newI.ChooseVendorName = item.ChooseVendorName;
                newI.ChooseQuantity = item.ChooseQuantity;
                newI.ChoosePrice = item.ChoosePrice;
                newI.ChooseServiceFee = item.ChooseServiceFee;
                newI.ChooseCurrency = item.ChooseCurrency;
                newI.ChooseBy = item.ChooseBy;
                newI.ChooseByName = item.ChooseByName;
                newI.ChooseByDate = item.ChooseByDate;
                newI.PriceListDetailId = item.PriceListDetailId;
                newI.PriceListName = item.PriceListName;
                list.Add(newI);
            }
            _repository.Update(list);

            for (var i = 0; i < request.ListAddMulti.Count; i++)
            {
                var item = request.ListAddMulti[i];
                var newI = new PurchaseRequestDetail();
                newI.Id = item.Id;
                newI.PurchaseRequestDetailId = item.PurchaseRequestDetailId;
                newI.PurchaseRequestId = item.PurchaseRequestId;
                newI.ProductId = item.ProductId;
                newI.ProductCode = item.ProductCode;
                newI.ProductName = item.ProductName;
                newI.ProductCodeNcc = item.ProductCodeNcc;
                newI.ProductNameNcc = item.ProductNameNcc;
                newI.Origin = item.Origin;
                newI.SubQuantity = item.SubQuantity;
                newI.SubUnitCode = item.SubUnitCode;
                newI.SubUnitName = item.SubUnitName;
                newI.ExchangeRate = item.ExchangeRate;
                newI.Calculation = item.Calculation;
                newI.UnitCode = item.UnitCode;
                newI.UnitName = item.UnitName;
                newI.UnitRate = item.UnitRate;
                newI.UnitId = item.UnitId;
                newI.GroupUnitId = item.GroupUnitId;
                newI.Quantity = item.Quantity;
                newI.QuantityApproved = item.QuantityApproved;
                newI.QuantityPurchase = item.QuantityPurchase;
                newI.QuantityPurchased = item.QuantityPurchased;
                newI.StatusPurchase = item.StatusPurchase;
                newI.UnitPrice = item.UnitPrice;
                newI.ServiceFee = item.ServiceFee;
                newI.CurrencyCode = item.CurrencyCode;
                newI.DeliveryDate = item.DeliveryDate;
                newI.PriorityLevel = item.PriorityLevel;
                newI.Socode = item.Socode;
                newI.SoId = item.SoId;
                newI.Status = item.Status;
                newI.Note = item.Note;
                newI.VendorId = item.VendorId;
                newI.VendorCode = item.VendorCode;
                newI.VendorName = item.VendorName;
                //chuyển sang Object
                //newI.ObjectId = item.VendorId;
                //newI.ObjectCode = item.VendorCode;
                //newI.ObjectName = item.VendorName;
                newI.DisplayOrder = item.DisplayOrder;
                newI.CreatedBy = item.CreatedBy;
                newI.CreatedDate = item.CreatedDate;
                newI.UpdatedBy = item.UpdatedBy;
                newI.UpdatedDate = item.UpdatedDate;
                newI.UpdatedByName = item.UpdatedByName;
                newI.CreatedByName = item.CreatedByName;
                newI.ChooseVendorId = item.ChooseVendorId;
                newI.ChooseVendorCode = item.ChooseVendorCode;
                newI.ChooseVendorName = item.ChooseVendorName;
                newI.ChooseQuantity = item.ChooseQuantity;
                newI.ChoosePrice = item.ChoosePrice;
                newI.ChooseServiceFee = item.ChooseServiceFee;
                newI.ChooseCurrency = item.ChooseCurrency;
                newI.ChooseBy = item.ChooseBy;
                newI.ChooseByName = item.ChooseByName;
                newI.ChooseByDate = item.ChooseByDate;
                newI.PriceListDetailId = item.PriceListDetailId;
                newI.PriceListName = item.PriceListName;
                listAdd.Add(newI);
            }
            _repository.Add(listAdd);
            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(ApprovalPRDCommand request, CancellationToken cancellationToken)
        {

            var _purchaseRequest = await _repository.GetById(request.Id);
            var detail = new PurchaseRequestDetail()
            {
                Id = request.Id,
                PurchaseRequestId = _purchaseRequest.PurchaseRequestId,
                ProductId = _purchaseRequest.ProductId,
                ProductCode = _purchaseRequest.ProductCode,
                ProductName = _purchaseRequest.ProductName,
                Origin = _purchaseRequest.Origin,
                UnitCode = _purchaseRequest.UnitCode,
                UnitName = _purchaseRequest.UnitName,
                Quantity = _purchaseRequest.Quantity,
                QuantityApproved = _purchaseRequest.QuantityApproved,
                QuantityPurchase = request.QuantityPurchase,
                QuantityPurchased = request.QuantityPurchased,
                StatusPurchase = request.StatusPurchase,
                UnitPrice = _purchaseRequest.UnitPrice,
                ServiceFee = _purchaseRequest.ServiceFee,
                CurrencyCode = _purchaseRequest.CurrencyCode,
                DeliveryDate = _purchaseRequest.DeliveryDate,
                PriorityLevel = _purchaseRequest.PriorityLevel,
                Socode = _purchaseRequest.Socode,
                SoId = _purchaseRequest.SoId,
                Status = _purchaseRequest.Status,
                Note = _purchaseRequest.Note,

                VendorId = _purchaseRequest.VendorId,
                VendorCode = _purchaseRequest.VendorCode,
                VendorName = _purchaseRequest.VendorName,
                WarehouseCode= _purchaseRequest.WarehouseCode,
                WarehouseId= _purchaseRequest.WarehouseId,
                WarehouseName= _purchaseRequest.WarehouseName,
                //
                //ObjectId = _purchaseRequest.VendorId,
                //ObjectCode = _purchaseRequest.VendorCode,
                //ObjectName = _purchaseRequest.VendorName,
                DisplayOrder = _purchaseRequest.DisplayOrder,
                CreatedBy = _purchaseRequest.CreatedBy,
                CreatedDate = _purchaseRequest.CreatedDate,
                UpdatedBy = request.UpdatedBy,
                UpdatedDate = request.UpdatedDate,
                UpdatedByName = request.UpdatedByName,
                CreatedByName = _purchaseRequest.CreatedByName,
                ChooseVendorId = _purchaseRequest.ChooseVendorId,
                ChooseVendorCode = _purchaseRequest.ChooseVendorCode,
                ChooseVendorName = _purchaseRequest.ChooseVendorName,
                ChooseQuantity = _purchaseRequest.ChooseQuantity,
                ChoosePrice = _purchaseRequest.ChoosePrice,
                ChooseServiceFee = _purchaseRequest.ChooseServiceFee,
                ChooseCurrency = _purchaseRequest.ChooseCurrency,
                ChooseBy = _purchaseRequest.ChooseBy,
                ChooseByName = _purchaseRequest.ChooseByName,
                ChooseByDate = _purchaseRequest.ChooseByDate,
            };
            _repository.Update(detail);
            return await Commit(_repository.UnitOfWork);
        }
    }
}
