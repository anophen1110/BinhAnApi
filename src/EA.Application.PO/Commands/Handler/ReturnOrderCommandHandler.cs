using Consul;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MediatR;
using Microsoft.CodeAnalysis;

namespace EA.Application.PO.Commands
{
    internal class ReturnOrderCommandHandler : CommandHandler,
        IRequestHandler<ReturnOrderAddCommand, ValidationResult>,
        IRequestHandler<ReturnOrderDeleteCommand, ValidationResult>,
        IRequestHandler<ReturnOrderEditCommand, ValidationResult>,
        IRequestHandler<ReturnOrderProcessCommand, ValidationResult>,
        IRequestHandler<ReturnOrderDuplicateCommand, ValidationResult>,
        IRequestHandler<ReturnOrderUploadFileCommand, ValidationResult>

    {
        private readonly IReturnOrderRepository _repository;
        private readonly IReturnOrderProductRepository _returnOrderProductRepository;
        private readonly IPurchaseProductRepository _purchaseProductRepository;
        private readonly IContextUser _context;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseDiscountRepository _purchaseDiscountRepository;

        public ReturnOrderCommandHandler(
            IReturnOrderRepository returnOrderRepository,
            IReturnOrderProductRepository returnOrderProductRepository,
            IPurchaseProductRepository purchaseProductRepository,
            IContextUser context,
            IPaymentInfomationRepository paymentInfomationRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IPurchaseDiscountRepository purchaseDiscountRepository)
        {
            _repository = returnOrderRepository;
            _returnOrderProductRepository = returnOrderProductRepository;
            _purchaseProductRepository = purchaseProductRepository;
            _context = context;
            _paymentInfomationRepository = paymentInfomationRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseDiscountRepository = purchaseDiscountRepository;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(ReturnOrderAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReturnOrder(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var item = new ReturnOrder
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
                OrderCode = request.OrderCode,
                CurrencyCode = request.CurrencyCode,
                CurrencyName = request.CurrencyName,
                ExchangeRate = request.ExchangeRate,
                Calculation = request.Calculation,
                Note = request.Note,
                Status = request.Status,
                WarehouseId = request.WarehouseId,
                WarehouseCode = request.WarehouseCode,
                WarehouseName = request.WarehouseName,
                ReturnDate = request.ReturnDate,
                File = request.File,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };
            _repository.Add(item);

            if (request.ListDetail?.Count > 0)
            {
                List<ReturnOrderProduct> listAdd = new List<ReturnOrderProduct>();
                foreach (var x in request.ListDetail)
                {
                    var detail = new ReturnOrderProduct()
                    {
                        Id = x.Id,
                        ReturnOrderId = x.ReturnOrderId,
                        PurchaseProductId = x.PurchaseProductId,
                        PurchaseOrderId = x.PurchaseOrderId,
                        PurchaseOrderCode = x.PurchaseOrderCode,
                        ProductName = x.ProductName,
                        ProductCode = x.ProductCode,
                        ProductId = x.ProductId,
                        ProductImage = x.ProductImage,
                        QuantityReturn = x.QuantityReturn,
                        ReasonReturnId = x.ReasonReturnId,
                        ReasonReturnName = x.ReasonReturnName,
                        TaxCategoryId = x.TaxCategoryId,
                        TaxRate = x.TaxRate,
                        Tax = x.Tax,
                        UnitPrice = x.UnitPrice,
                        UnitId = x.UnitId,
                        UnitCode = x.UnitCode,
                        UnitRate = x.UnitRate,
                        //Tỷ lệ so với đơn vị chính của sản phẩm đơn mua
                        UnitRatePo = x.UnitRatePo,
                        UnitName = x.UnitName,
                        GroupUnitId = x.GroupUnitId,
                        UnitType = x.UnitType,
                        DisplayOrder = x.DisplayOrder
                    };
                    listAdd.Add(detail);
                }
                _returnOrderProductRepository.Add(listAdd);
                //Cập nhật số lượng đề nghị trả(bao gồm chưa được duyệt) của chi tiết đơn mua
                await UpdateQuantityReturned("Add", request.ListDetail);
            }

            return await Commit(_repository.UnitOfWork);
        }


        //Cập nhật số lượng đề nghị trả(bao gồm chưa được duyệt) của chi tiết đơn mua
        private async Task<bool> UpdateQuantityReturned(string action, List<ReturnOrderProduct> details)
        {
            try
            {
                if (details.All(x => x.PurchaseProductId != null) && !string.IsNullOrEmpty(action))
                {
                    List<PurchaseProduct> listUpdate = new List<PurchaseProduct>();
                    foreach (var x in details)
                    {
                        var product = await _purchaseProductRepository.GetById((Guid)x.PurchaseProductId);
                        if (product is not null)
                        {
                            //quy đổi số lượng theo đơn vị tính của đơn mua(nếu đơn vị tính khác nhau)
                            decimal quantityReturn = (decimal)(0);
                            if (x.UnitCode != product.UnitCode)
                            {
                                quantityReturn = (x.QuantityReturn ?? 0) * (x.UnitRate ?? 1) / (x.UnitRatePo ?? 1);
                            }
                            else
                            {
                                quantityReturn = x.QuantityReturn ?? 0;
                            }
                            if (action.Equals("Delete"))
                            {
                                product.QuantityReturned = (product.QuantityReturned ?? 0) - quantityReturn;
                            }
                            else if (action.Equals("Add"))
                            {
                                product.QuantityReturned = (product.QuantityReturned ?? 0) + quantityReturn;
                            }
                            else if (action.Equals("Edit"))
                            {
                                var returnOrderProduct = await _returnOrderProductRepository.GetByParentId(details.Select(x => x.ReturnOrderId ?? Guid.Empty).First());
                                decimal oldQuantityReturn = returnOrderProduct.Where(a => a.Id == x.Id).Select(a => a.QuantityReturn ?? 0).FirstOrDefault();
                                product.QuantityReturned = (product.QuantityReturned ?? 0) - oldQuantityReturn + quantityReturn;
                            }
                            listUpdate.Add(product);
                        }
                    }
                    _purchaseProductRepository.Update(listUpdate);
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        //Cập nhật số lượng trả thực tế(đã được duyệt) của chi tiết đơn mua
        private async Task<bool> UpdateActualQuantityReturned(List<ReturnOrderProduct> details)
        {
            try
            {
                if (details.All(x => x.PurchaseProductId != null))
                {
                    List<PurchaseProduct> listUpdate = new List<PurchaseProduct>();
                    foreach (var x in details)
                    {
                        var product = await _purchaseProductRepository.GetById((Guid)x.PurchaseProductId);
                        if (product is not null)
                        {
                            //quy đổi số lượng theo đơn vị tính của đơn mua(nếu đơn vị tính khác nhau)
                            decimal quantityReturn = (decimal)(0);
                            if (x.UnitCode != product.UnitCode)
                            {
                                quantityReturn = (x.QuantityReturn ?? 0) * (x.UnitRate ?? 1) / (x.UnitRatePo ?? 1);
                            }
                            else
                            {
                                quantityReturn = x.QuantityReturn ?? 0;
                            }
                            product.ActualQuantityReturned = (product.ActualQuantityReturned ?? 0) + quantityReturn;
                            listUpdate.Add(product);
                        }
                    }
                    _purchaseProductRepository.Update(listUpdate);
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
        private async Task<bool> UpdatePaymentStatus(IEnumerable<PurchaseOrder> listPurchaseOrders)
        {
            try
            {
                var listDiscounts = await _purchaseDiscountRepository.GetByOrder(listPurchaseOrders.Select(x => x.Code).ToList(), true);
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

        public async Task<ValidationResult> Handle(ReturnOrderDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReturnOrder(_repository)) return request.ValidationResult;
            var listDetails = await _returnOrderProductRepository.GetByParentId(request.Id);
            var returnOrder = new ReturnOrder
            {
                Id = request.Id
            };

            //Cập nhật số lượng đề nghị trả(bao gồm chưa được duyệt) của chi tiết đơn mua
            await UpdateQuantityReturned("Delete", listDetails.ToList());

            _repository.Remove(returnOrder);

            if (listDetails.All(x => x.PurchaseOrderId != null))
            {
                var listPurchaseOrders = await _purchaseOrderRepository.GetById(listDetails.Select(x => (Guid)x.PurchaseOrderId).ToList(), new List<string>());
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

        public async Task<ValidationResult> Handle(ReturnOrderEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReturnOrder(_repository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var returnOrder = await _repository.GetById(request.Id);
            //var returnOrderProduct = await _returnOrderProductRepository.GetByParentId(request.Id);
            returnOrder.VendorId = request.VendorId;
            returnOrder.VendorCode = request.VendorCode;
            returnOrder.VendorName = request.VendorName;
            returnOrder.VendorAddressId = request.VendorAddressId;
            returnOrder.EmployeeId = request.EmployeeId;
            returnOrder.EmployeeCode = request.EmployeeCode;
            returnOrder.EmployeeName = request.EmployeeName;
            //returnOrder.ObjectId = request.VendorId;
            //returnOrder.ObjectCode = request.VendorCode;
            //returnOrder.ObjectName = request.VendorName;
            //returnOrder.ObjectAddressId = request.VendorAddressId;
            //returnOrder.ObjectEmployeeId = request.EmployeeId;
            //returnOrder.ObjectEmployeeCode = request.EmployeeCode;
            //returnOrder.ObjectEmployeeName = request.EmployeeName;
            returnOrder.OrderCode = request.OrderCode;
            returnOrder.CurrencyCode = request.CurrencyCode;
            returnOrder.CurrencyName = request.CurrencyName;
            returnOrder.ExchangeRate = request.ExchangeRate;
            returnOrder.Calculation = request.Calculation;
            returnOrder.Note = request.Note;
            returnOrder.Status = request.Status;
            returnOrder.WarehouseId = request.WarehouseId;
            returnOrder.WarehouseCode = request.WarehouseCode;
            returnOrder.WarehouseName = request.WarehouseName;
            returnOrder.ReturnDate = request.ReturnDate;
            returnOrder.File = request.File;
            returnOrder.ApproveBy = request.ApproveBy;
            returnOrder.ApproveDate = request.ApproveDate;
            returnOrder.ApproveByName = request.ApproveByName;
            returnOrder.ApproveComment = request.ApproveComment;
            returnOrder.UpdatedByName = updateName;
            returnOrder.UpdatedBy = updatedBy;
            returnOrder.UpdatedDate = updatedDate;

            _repository.Update(returnOrder);

            if (request.ListDeleteDetail?.Count > 0)
            {
                List<ReturnOrderProduct> listDelete = new List<ReturnOrderProduct>();
                foreach (var d in request.ListDeleteDetail)
                {
                    var itemDel = await _returnOrderProductRepository.GetById(d.Id);
                    if (itemDel is not null)
                    {
                        listDelete.Add(itemDel);
                    }
                }
                //Cập nhật số lượng đề nghị trả(bao gồm chưa được duyệt) của chi tiết đơn mua
                _returnOrderProductRepository.Remove(listDelete);
                await UpdateQuantityReturned("Delete", listDelete.ToList());
            }

            if (request.ListDetail?.Count > 0)
            {
                List<ReturnOrderProduct> listAdd = new List<ReturnOrderProduct>();
                List<ReturnOrderProduct> listUpdate = new List<ReturnOrderProduct>();
                foreach (var x in request.ListDetail)
                {
                    var item = await _returnOrderProductRepository.GetById(x.Id);
                    if (item is not null)
                    {
                        item.ProductName = x.ProductName;
                        item.ProductCode = x.ProductCode;
                        item.ProductId = x.ProductId;
                        item.ProductImage = x.ProductImage;
                        item.QuantityReturn = x.QuantityReturn;
                        item.ReasonReturnId = x.ReasonReturnId;
                        item.ReasonReturnName = x.ReasonReturnName;
                        item.TaxCategoryId = x.TaxCategoryId;
                        item.TaxRate = x.TaxRate;
                        item.Tax = x.Tax;
                        item.UnitPrice = x.UnitPrice;
                        item.UnitId = x.UnitId;
                        item.UnitCode = x.UnitCode;
                        item.UnitRate = x.UnitRate;
                        item.UnitRatePo = x.UnitRatePo;
                        item.UnitName = x.UnitName;
                        item.GroupUnitId = x.GroupUnitId;
                        item.UnitType = x.UnitType;
                        item.DisplayOrder = x.DisplayOrder;
                        listUpdate.Add(item);
                    }
                    else
                    {
                        listAdd.Add(new ReturnOrderProduct()
                        {
                            Id = x.Id,
                            ReturnOrderId = x.ReturnOrderId,
                            PurchaseProductId = x.PurchaseProductId,
                            PurchaseOrderId = x.PurchaseOrderId,
                            PurchaseOrderCode = x.PurchaseOrderCode,
                            ProductName = x.ProductName,
                            ProductCode = x.ProductCode,
                            ProductId = x.ProductId,
                            ProductImage = x.ProductImage,
                            QuantityReturn = x.QuantityReturn,
                            ReasonReturnId = x.ReasonReturnId,
                            ReasonReturnName = x.ReasonReturnName,
                            TaxCategoryId = x.TaxCategoryId,
                            TaxRate = x.TaxRate,
                            Tax = x.Tax,
                            UnitPrice = x.UnitPrice,
                            UnitId = x.UnitId,
                            UnitCode = x.UnitCode,
                            UnitRate = x.UnitRate,
                            UnitRatePo = x.UnitRatePo,
                            UnitName = x.UnitName,
                            GroupUnitId = x.GroupUnitId,
                            UnitType = x.UnitType,
                            DisplayOrder = x.DisplayOrder
                        });
                    }
                }

                if (listAdd.Count > 0)
                {
                    _returnOrderProductRepository.Add(listAdd);
                    await UpdateQuantityReturned("Add", listAdd);
                }
                if (listUpdate.Count > 0)
                {
                    _returnOrderProductRepository.Update(listUpdate);
                    await UpdateQuantityReturned("Edit", listUpdate);
                }

            }

            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReturnOrderProcessCommand request, CancellationToken cancellationToken)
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

            if (request.Status == 3)
            {
                var returnOrderProduct = await _returnOrderProductRepository.GetByParentId(request.Id);
                //Cập nhật số lượng đề nghị trả(bao gồm chưa được duyệt) của chi tiết đơn mua
                await UpdateQuantityReturned("Delete", returnOrderProduct.ToList());
            }
            if (request.Status == 2)
            {
                //Cập nhật số lượng trả thực tế(đã được duyệt) của chi tiết đơn mua
                var returnOrderProduct = await _returnOrderProductRepository.GetByParentId(request.Id);
                await UpdateActualQuantityReturned(returnOrderProduct.ToList());

                var listDetails = await _returnOrderProductRepository.GetByParentId(request.Id);
                if (listDetails.All(x => x.PurchaseOrderId != null))
                {
                    var listPurchaseOrders = await _purchaseOrderRepository.GetById(listDetails.Select(x => (Guid)x.PurchaseOrderId).ToList(), new List<string>());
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
            return await Commit(_returnOrderProductRepository.UnitOfWork);

        }

        public async Task<ValidationResult> Handle(ReturnOrderDuplicateCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidReturnOrder(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var item = await _repository.GetById(request.ReturnOrderId);
            item.Id = request.Id;
            item.Code = request.Code;
            item.Status = 0;
            item.ApproveBy = null;
            item.ApproveDate = null;
            item.ApproveByName = null;
            item.ApproveComment = null;
            item.CreatedBy = createdBy;
            item.CreatedByName = createName;
            item.CreatedDate = createdDate;

            _repository.Add(item);

            var details = await _returnOrderProductRepository.GetByParentId(request.ReturnOrderId);
            List<ReturnOrderProduct> list = new List<ReturnOrderProduct>();
            if (details?.Count() > 0)
            {
                foreach (ReturnOrderProduct x in details)
                {
                    x.Id = Guid.NewGuid();
                    x.ReturnOrderId = request.Id;
                    x.QuantityReturn = 0;
                    list.Add(x);
                }
                _returnOrderProductRepository.Add(list);
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReturnOrderUploadFileCommand request, CancellationToken cancellationToken)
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
