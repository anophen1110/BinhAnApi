using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using Microsoft.CodeAnalysis;
using EA.Application.PO.Commands.Handler;

namespace EA.Application.PO.Commands
{
    internal class PurchaseDiscountCommandHandler : CommandHandler,
        IRequestHandler<PurchaseDiscountAddCommand, ValidationResult>,
        IRequestHandler<PurchaseDiscountDeleteCommand, ValidationResult>,
        IRequestHandler<PurchaseDiscountEditCommand, ValidationResult>,
        IRequestHandler<PurchaseDiscountProcessCommand, ValidationResult>,
        IRequestHandler<PurchaseDiscountDuplicateCommand, ValidationResult>,
        IRequestHandler<PurchaseDiscountUploadFileCommand, ValidationResult>

    {
        private readonly IPurchaseDiscountRepository _repository;
        private readonly IPurchaseDiscountProductRepository _purchaseDiscountProductRepository;
        private readonly IContextUser _context;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IReturnOrderProductRepository _returnOrderProductRepository;

        public PurchaseDiscountCommandHandler(
            IPurchaseDiscountRepository purchaseDiscountRepository,
            IPurchaseDiscountProductRepository purchaseDiscountProductRepository,
            IContextUser context,
            IPaymentInfomationRepository paymentInfomationRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IReturnOrderProductRepository returnOrderProductRepository
            )
        {
            _repository = purchaseDiscountRepository;
            _purchaseDiscountProductRepository = purchaseDiscountProductRepository;
            _context = context;
            _paymentInfomationRepository = paymentInfomationRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _returnOrderProductRepository = returnOrderProductRepository;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(PurchaseDiscountAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseDiscount(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var item = new PurchaseDiscount
            {
                Id = request.Id,
                Code = request.Code,
                VendorId = request.VendorId,
                VendorCode = request.VendorCode,
                VendorName = request.VendorName,
                VendorAddressId = request.VendorAddressId,
                EmployeeId = request.EmployeeId,
                EmployeeCode = request.EmployeeCode,
                EmployeeName = request.EmployeeName,
                //ObjectId = request.VendorId,
                //ObjectCode = request.VendorCode,
                //ObjectName = request.VendorName,
                //ObjectAddressId = request.VendorAddressId,
                //ObjectEmployeeId = request.EmployeeId,
                //ObjectEmployeeCode = request.EmployeeCode,
                //ObjectEmployeeName = request.EmployeeName,
                PurchaseOrderCode = request.PurchaseOrderCode,
                CurrencyCode = request.CurrencyCode,
                CurrencyName = request.CurrencyName,
                ExchangeRate = request.ExchangeRate,
                Calculation = request.Calculation,
                Note = request.Note,
                Status = request.Status,
                DiscountDate = request.DiscountDate,
                File = request.File,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName
            };
            _repository.Add(item);

            if (request.ListDetail?.Count > 0)
            {
                List<PurchaseDiscountProduct> list = new List<PurchaseDiscountProduct>();
                foreach (var x in request.ListDetail)
                {
                    var detail = new PurchaseDiscountProduct()
                    {
                        Id = x.Id,
                        PurchaseDiscountId = x.PurchaseDiscountId,
                        PurchaseOrderId = x.PurchaseOrderId,
                        PurchaseOrderCode = x.PurchaseOrderCode,
                        PurchaseProductId = x.PurchaseProductId,
                        ProductName = x.ProductName,
                        ProductCode = x.ProductCode,
                        ProductId = x.ProductId,
                        ProductImage = x.ProductImage,
                        Quantity = x.Quantity,
                        ReasonDiscount = x.ReasonDiscount,
                        TaxCategoryId = x.TaxCategoryId,
                        TaxRate = x.TaxRate,
                        Tax = x.Tax,
                        UnitPrice = x.UnitPrice,
                        UnitId = x.UnitId,
                        UnitCode = x.UnitCode,
                        UnitName = x.UnitName,
                        GroupUnitId = x.GroupUnitId,
                        UnitType = x.UnitType,
                        DisplayOrder = x.DisplayOrder
                    };
                    list.Add(detail);
                }
                _purchaseDiscountProductRepository.Add(list);
            }

            return await Commit(_repository.UnitOfWork);
        }

        private async Task<bool> UpdatePaymentStatus(IEnumerable<PurchaseOrder> listPurchaseOrders)
        {
            try
            {
                var listDiscounts = await _repository.GetByOrder(listPurchaseOrders.Select(x => x.Code).ToList(), true);
                var listReturnOrderProducts = await _returnOrderProductRepository.GetByOrderCode(listPurchaseOrders.Select(x => x.Code).ToList());

                var listPaymentInfo = await _paymentInfomationRepository.GetByListRecordId(listPurchaseOrders.Select(x => x.Id).ToList());
                List<PaymentInfomation> listAllPaymentInfo = new List<PaymentInfomation>();
                if (listPaymentInfo.Count() > 0)
                {
                    foreach (var x in listPaymentInfo)
                    {
                        listAllPaymentInfo.Add(x);
                        listAllPaymentInfo.AddRange(x.PaymentInfomations.ToList());
                    }
                }

                listPurchaseOrders.Select(order =>
                {
                    var totalAmount = order.PurchaseProducts.Sum(x => x.TotalAmount);
                    var paidAmount = listAllPaymentInfo.Where(x => x.RecordId == order.Id && x.Status == 2 && (x.Type == 1 || x.Type == 2 || x.Type == 3)).ToList().Sum(x => x.Amount);
                    var refundAmount = listAllPaymentInfo.Where(x => x.RecordId == order.Id && x.Status == 2 && (x.Type == 4 || x.Type == 5)).ToList().Sum(x => x.Amount);
                    var disAmount = listDiscounts.Where(x => x.PurchaseOrderId == order.Id && x.Status == 2)
                        .Select(x => new { Amount = x.PurchaseDiscountProducts?.Sum(s => (decimal)(s.Quantity ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice) * (decimal)(s.TaxRate ?? 0) / 100) })
                        .Sum(x => x.Amount);
                    var returnAmount = listReturnOrderProducts?.Where(s => s.ReturnOrder.Status == 2 && s.PurchaseOrderCode == order.Code)
                        .Sum(s => (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) + (decimal)(s.QuantityReturn ?? 0) * (s.UnitPrice ?? 0) * (decimal)(s.TaxRate ?? 0) / 100);

                    var check = (totalAmount ?? 0) - (paidAmount ?? 0) - (disAmount ?? 0) - (returnAmount ?? 0) + (refundAmount ?? 0);
                    if ((paidAmount ?? 0) == 0)
                    {
                        order.PaymentStatus = 0;
                    }
                    else if (check <= 0)
                    {
                        order.PaymentStatus = 2;
                    }
                    else if (check > 0)
                    {
                        order.PaymentStatus = 1;
                    }
                    return order;
                }).ToList();
                _purchaseOrderRepository.Update(listPurchaseOrders);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task<ValidationResult> Handle(PurchaseDiscountDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseDiscount(_repository)) return request.ValidationResult;
            var item = await _repository.GetById(request.Id);
            var PurchaseDiscount = new PurchaseDiscount
            {
                Id = request.Id
            };

            _repository.Remove(PurchaseDiscount);

            if (item.PurchaseOrderId is not null)
            {
                var listPurchaseOrders = await _purchaseOrderRepository.GetListById((Guid)item.PurchaseOrderId);
                if (listPurchaseOrders != null)
                {
                    await _repository.UnitOfWork.Commit();
                    var check = await UpdatePaymentStatus(listPurchaseOrders);
                    if (check)
                    {
                        return await Commit(_purchaseOrderRepository.UnitOfWork);
                    }
                    else
                    {
                        return new ValidationResult();
                    }
                }
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseDiscountProcessCommand request, CancellationToken cancellationToken)
        {
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _repository.GetById(request.Id);

            item.Status = request.Status;
            item.ApproveBy = updatedBy;
            item.ApproveByName = updateName;
            item.ApproveComment = request.ApproveComment;
            item.ApproveDate = updatedDate;
            _repository.Update(item);
            if (request.Status == 2)
            {
                if (item.PurchaseOrderId != null)
                {
                    var listPurchaseOrders = await _purchaseOrderRepository.GetListById((Guid)item.PurchaseOrderId);
                    if (listPurchaseOrders != null)
                    {
                        await _repository.UnitOfWork.Commit();
                        var check = await UpdatePaymentStatus(listPurchaseOrders);
                        if (check)
                        {
                            return await Commit(_purchaseOrderRepository.UnitOfWork);
                        }
                        else
                        {
                            return new ValidationResult();
                        }
                    }
                }
            }
            return await Commit(_repository.UnitOfWork);

        }
        public async Task<ValidationResult> Handle(PurchaseDiscountEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseDiscount(_repository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var item = await _repository.GetById(request.Id);

            item.VendorId = request.VendorId;
            item.VendorCode = request.VendorCode;
            item.VendorName = request.VendorName;
            item.VendorAddressId = request.VendorAddressId;
            item.EmployeeId = request.EmployeeId;
            item.EmployeeCode = request.EmployeeCode;
            item.EmployeeName = request.EmployeeName;

            //item.ObjectId = request.VendorId;
            //item.ObjectCode = request.VendorCode;
            //item.ObjectName = request.VendorName;
            //item.ObjectAddressId = request.VendorAddressId;
            //item.ObjectEmployeeId = request.EmployeeId;
            //item.ObjectEmployeeCode = request.EmployeeCode;
            //item.ObjectEmployeeName = request.EmployeeName;
            item.PurchaseOrderCode = request.PurchaseOrderCode;
            item.PurchaseOrderId = request.PurchaseOrderId;
            item.CurrencyCode = request.CurrencyCode;
            item.CurrencyName = request.CurrencyName;
            item.ExchangeRate = request.ExchangeRate;
            item.Calculation = request.Calculation;
            item.Note = request.Note;
            item.Status = request.Status;
            item.DiscountDate = request.DiscountDate;
            item.File = request.File;
            item.UpdatedByName = updateName;
            item.UpdatedBy = updatedBy;
            item.UpdatedDate = updatedDate;

            _repository.Update(item);

            if (request.ListDeleteDetail?.Count > 0)
            {
                List<PurchaseDiscountProduct> list = new List<PurchaseDiscountProduct>();
                foreach (var d in request.ListDeleteDetail)
                {
                    var itemDel = await _purchaseDiscountProductRepository.GetById(d.Id);
                    if (itemDel is not null)
                    {
                        list.Add(itemDel);
                    }
                }
                _purchaseDiscountProductRepository.Remove(list);
            }

            if (request.ListDetail?.Count > 0)
            {
                List<PurchaseDiscountProduct> listAdd = new List<PurchaseDiscountProduct>();
                List<PurchaseDiscountProduct> listUpdate = new List<PurchaseDiscountProduct>();
                foreach (var x in request.ListDetail)
                {
                    var itemDetail = await _purchaseDiscountProductRepository.GetById(x.Id);
                    if (itemDetail is not null)
                    {
                        itemDetail.PurchaseDiscountId = x.PurchaseDiscountId;
                        itemDetail.PurchaseOrderId = x.PurchaseOrderId;
                        itemDetail.PurchaseOrderCode = x.PurchaseOrderCode;
                        itemDetail.PurchaseProductId = x.PurchaseProductId;
                        itemDetail.ProductName = x.ProductName;
                        itemDetail.ProductCode = x.ProductCode;
                        itemDetail.ProductId = x.ProductId;
                        itemDetail.ProductImage = x.ProductImage;
                        itemDetail.Quantity = x.Quantity;
                        itemDetail.ReasonDiscount = x.ReasonDiscount;
                        itemDetail.TaxCategoryId = x.TaxCategoryId;
                        itemDetail.TaxRate = x.TaxRate;
                        itemDetail.Tax = x.Tax;
                        itemDetail.UnitPrice = x.UnitPrice;
                        itemDetail.UnitId = x.UnitId;
                        itemDetail.UnitCode = x.UnitCode;
                        itemDetail.UnitName = x.UnitName;
                        itemDetail.GroupUnitId = x.GroupUnitId;
                        itemDetail.UnitType = x.UnitType;
                        itemDetail.DisplayOrder = x.DisplayOrder;
                        listUpdate.Add(itemDetail);
                    }
                    else
                    {
                        listAdd.Add(new PurchaseDiscountProduct()
                        {
                            Id = x.Id,
                            PurchaseDiscountId = x.PurchaseDiscountId,
                            PurchaseOrderId = x.PurchaseOrderId,
                            PurchaseOrderCode = x.PurchaseOrderCode,
                            PurchaseProductId = x.PurchaseProductId,
                            ProductName = x.ProductName,
                            ProductCode = x.ProductCode,
                            ProductId = x.ProductId,
                            ProductImage = x.ProductImage,
                            Quantity = x.Quantity,
                            ReasonDiscount = x.ReasonDiscount,
                            TaxCategoryId = x.TaxCategoryId,
                            TaxRate = x.TaxRate,
                            Tax = x.Tax,
                            UnitPrice = x.UnitPrice,
                            UnitId = x.UnitId,
                            UnitCode = x.UnitCode,
                            UnitName = x.UnitName,
                            GroupUnitId = x.GroupUnitId,
                            UnitType = x.UnitType,
                            DisplayOrder = x.DisplayOrder
                        });
                    }

                }
                if (listAdd.Count > 0)
                {
                    _purchaseDiscountProductRepository.Add(listAdd);
                }
                if (listUpdate.Count > 0)
                {
                    _purchaseDiscountProductRepository.Update(listUpdate);
                }

            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseDiscountDuplicateCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseDiscount(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var item = await _repository.GetById(request.PurchaseDiscountId);
            item.Id = request.Id;
            item.Code = request.Code;
            item.Status = 0;
            item.CreatedBy = createdBy;
            item.CreatedByName = createName;
            item.CreatedDate = createdDate;

            _repository.Add(item);

            var details = await _purchaseDiscountProductRepository.GetByParentId(request.PurchaseDiscountId);
            List<PurchaseDiscountProduct> list = new List<PurchaseDiscountProduct>();
            if (details?.Count() > 0)
            {
                foreach (PurchaseDiscountProduct x in details)
                {
                    x.Id = Guid.NewGuid();
                    x.PurchaseDiscountId = request.Id;
                    x.Quantity = 0;
                    list.Add(x);
                }
                _purchaseDiscountProductRepository.Add(list);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseDiscountUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }
    }
}
