using AutoMapper.Execution;
using DocumentFormat.OpenXml.Office2010.Excel;
using EA.Application.PO.DTOs;
using EA.Application.PO.Queries;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MassTransit.Initializers;
using MassTransit.Mediator;
using MassTransit.Transports;
using MediatR;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace EA.Application.PO.Commands
{
    internal class PaymentInfomationCommandHandler : CommandHandler, 
        IRequestHandler<PaymentInfomationAddCommand, ValidationResult>, 
        IRequestHandler<PaymentInfomationAddRangeCommand, ValidationResult>, 
        IRequestHandler<PaymentInfomationDeleteCommand, ValidationResult>, 
        IRequestHandler<PaymentInfomationEditCommand, ValidationResult>,
        IRequestHandler<PaymentInfomationEditRangeCommand, ValidationResult>,
        IRequestHandler<PaymentInfomationUploadFileCommand, ValidationResult>
    {
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseDiscountRepository _purchaseDiscountRepository;
        private readonly IReturnOrderProductRepository _returnOrderProductRepository;
        private readonly IAdvanceRequestRepository _advanceRequestRepository;
        private readonly IContextUser _context;

        public PaymentInfomationCommandHandler(
            IPaymentInfomationRepository paymentInfomationRepository,
            IContextUser contextUser,
            IPurchaseOrderRepository purchaseOrderRepository,
            IPurchaseDiscountRepository purchaseDiscountRepository,
            IReturnOrderProductRepository returnOrderProductRepository,
            IAdvanceRequestRepository advanceRequestRepository
            )
        {
            _paymentInfomationRepository = paymentInfomationRepository;
            _context = contextUser;
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseDiscountRepository = purchaseDiscountRepository;
            _returnOrderProductRepository = returnOrderProductRepository;
            _advanceRequestRepository = advanceRequestRepository;
        }
        public void Dispose()
        {
            _paymentInfomationRepository.Dispose();
        }

        //Cập nhập trạng thái thanh toán của đề nghị thanh toán (tạm thời không sử dụng)
        //private async Task<bool> UpdatePaymentStatus(Guid paymentRequestId, decimal amount)
        //{
        //    try
        //    {
        //        if (paymentRequestId != Guid.Empty && amount >= 0)
        //        {
        //            IEnumerable<PaymentInfomation> paymentInfomations = await _paymentInfomationRepository.GetByParentId(paymentRequestId);
        //            //Tổng tiền phiếu chi
        //            decimal totalPaymentAmount = (decimal)paymentInfomations.Where(p => p.RecordId == paymentRequestId && p.Status == 2 && p.Type == 2).Sum(x => x.Amount ?? 0);
        //            //Tổng tiền phiếu thu
        //            decimal totalReceiptAmount = (decimal)paymentInfomations.Where(p => p.RecordId == paymentRequestId && p.Status == 2 && p.Type == 1).Sum(x => x.Amount ?? 0);
        //            //Tổng tiền đã thanh toán
        //            decimal totalAmountPaid = totalPaymentAmount - totalReceiptAmount;
        //            var detail = await _paymentRequestDetailRepository.GetByParentId(paymentRequestId);
        //            decimal totalAmountRequest = (decimal)detail.Sum(x => x.RequestAmount ?? 0);

        //            var data = await _paymentRequestRepository.GetById(paymentRequestId);
        //            if (data is not null)
        //            {
        //                if (totalAmountPaid == 0)
        //                {
        //                    data.PaymentStatus = 0;
        //                }
        //                else if (totalAmountPaid < totalAmountRequest)
        //                {
        //                    data.PaymentStatus = 1;
        //                }
        //                else if (totalAmountPaid >= totalAmountRequest)
        //                {
        //                    data.PaymentStatus = 2;
        //                }
        //                _paymentRequestRepository.Update(data);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }

        //    return true;
        //}

        public async Task<ValidationResult> Handle(PaymentInfomationUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _paymentInfomationRepository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _context.GetUserId();
            item.UpdatedByName = _context.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _paymentInfomationRepository.Update(item);

            return await Commit(_paymentInfomationRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PaymentInfomationAddCommand x, CancellationToken cancellationToken)
        {
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            List<PaymentInfomation> childs = new List<PaymentInfomation>();

            var items = new PaymentInfomation()
            {
                Id = x.Id,
                Code = x.Code,
                VendorId = x.VendorId,
                VendorCode = x.VendorCode,
                VendorName = x.VendorName,
                AccBankReceiveId = x.AccBankReceiveId,
                AccBankReceiveName = x.AccBankReceiveName,
                AccBankReceiveNumber = x.AccBankReceiveNumber,
                BankId= x.BankId,
                BankCode= x.BankCode,
                BankName= x.BankName,
                BankBranch= x.BankBranch,
                BankShortName= x.BankShortName,
                Amount = x.Amount,
                Date = x.Date,
                EmployeeCode = x.EmployeeCode,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeName,
                CurrencyCode= x.CurrencyCode,
                ExchangeRate= x.ExchangeRate,
                Calculation= x.Calculation,
                PaymentMethodId = x.PaymentMethodId,
                PaymentMethodCode = x.PaymentMethodCode,
                PaymentMethodName = x.PaymentMethodName,
                RecordCode = x.RecordCode,
                RecordId = x.RecordId,
                TypeRecord = x.TypeRecord,
                Reason = x.Reason,
                Status = x.Status,
                Type = x.Type,
                File=x.File,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName
            };
            childs.Add(items);
            if (x.Child.Count >0)
            {
                foreach (var y in x.Child)
                {
                    var a = new PaymentInfomation();
                    a.Id = y.Id;
                    a.Code = y.Code;
                    a.RecordCode= y.RecordCode;
                    a.RecordId= y.RecordId;
                    a.Type= y.Type;
                    a.Amount= y.Amount;
                    a.Date= y.Date;
                    a.PaymentMethodId = y.PaymentMethodId;
                    a.PaymentMethodCode = y.PaymentMethodCode;
                    a.PaymentMethodName = y.PaymentMethodName;
                    a.VendorId = y.VendorId;
                    a.VendorCode = y.VendorCode;
                    a.VendorName = y.VendorName;
                    a.AccBankReceiveId = y.AccBankReceiveId;
                    a.AccBankReceiveName = y.AccBankReceiveName;
                    a.AccBankReceiveNumber = y.AccBankReceiveNumber;
                    a.BankId = y.BankId;
                    a.BankCode = y.BankCode;
                    a.BankName = y.BankName;
                    a.BankBranch = y.BankBranch;
                    a.BankShortName = y.BankShortName;
                    a.EmployeeId = y.EmployeeId;
                    a.EmployeeCode = y.EmployeeCode;
                    a.EmployeeName = y.EmployeeName;
                    a.CurrencyCode = y.CurrencyCode;
                    a.Calculation = y.Calculation;
                    a.ExchangeRate = y.ExchangeRate;
                    a.Reason = y.Reason;
                    a.Status = y.Status;
                    a.PaymentInfomationId = y.PaymentInfomationId;
                    a.CreatedBy = createdBy;
                    a.CreatedDate = DateTime.Now;
                    a.CreatedByName = createName;
                    childs.Add(a);
                }
            }

            _paymentInfomationRepository.Add(childs);
            if (x.Status== 2)
            {
                var listPurchaseOrders = await _purchaseOrderRepository.GetById(childs.Select(x => (Guid)x.RecordId).ToList(), new List<string>());
                if (listPurchaseOrders.Count() > 0)
                {
                    await _paymentInfomationRepository.UnitOfWork.Commit();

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
            
            return await Commit(_paymentInfomationRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PaymentInfomationEditCommand x, CancellationToken cancellationToken)
        {
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            
            var item = await _paymentInfomationRepository.GetById(x.Id);
            if (item == null) return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", "PaymentInfomation not exists") } };

            item.VendorId = x.VendorId;
            item.VendorCode = x.VendorCode;
            item.VendorName = x.VendorName;
            item.AccBankReceiveId = x.AccBankReceiveId;
            item.AccBankReceiveName = x.AccBankReceiveName;
            item.AccBankReceiveNumber = x.AccBankReceiveNumber;
            item.BankId= x.BankId;
            item.BankCode= x.BankCode;
            item.BankName= x.BankName;
            item.BankBranch= x.BankBranch;
            item.BankShortName= x.BankShortName;
            item.Amount = x.Amount;
            item.Date = x.Date;
            item.EmployeeCode = x.EmployeeCode;
            item.EmployeeId = x.EmployeeId;
            item.EmployeeName = x.EmployeeName;
            item.CurrencyCode= x.CurrencyCode;
            item.ExchangeRate= x.ExchangeRate;
            item.Calculation= x.Calculation;
            item.PaymentMethodId = x.PaymentMethodId;
            item.PaymentMethodCode = x.PaymentMethodCode;
            item.PaymentMethodName = x.PaymentMethodName;
            item.RecordCode = x.RecordCode;
            item.RecordId = x.RecordId;
            item.TypeRecord = x.TypeRecord;
            item.Reason = x.Reason;
            item.Status = x.Status;
            item.Type = x.Type;
            item.File = x.File;
            item.UpdatedBy = createdBy;
            item.UpdatedDate = createdDate;
            item.UpdatedByName = createName;
            _paymentInfomationRepository.Update(item);

            var listChild = await _paymentInfomationRepository.GetByParentId(x.Id);
            List<PaymentInfomation> childsAdd = new List<PaymentInfomation>();
            List<PaymentInfomation> childsEdit = new List<PaymentInfomation>();
            List<PaymentInfomation> listUpdPaymentStatus = new List<PaymentInfomation>();
            listUpdPaymentStatus.Add(item);
            if (x.Child.Count >0)
            {
                foreach (var y in x.Child)
                {
                    var exist = listChild.Where(z => z.Id == y.Id).FirstOrDefault();
                    if (exist == null)
                    {
                        var a = new PaymentInfomation();
                        a.Id = y.Id;
                        a.Code = y.Code;
                        a.RecordCode= y.RecordCode;
                        a.RecordId= y.RecordId;
                        a.Type= y.Type;
                        a.Amount= y.Amount;
                        a.Date= y.Date;
                        a.PaymentMethodId = y.PaymentMethodId;
                        a.PaymentMethodCode = y.PaymentMethodCode;
                        a.PaymentMethodName = y.PaymentMethodName;
                        a.VendorId = y.VendorId;
                        a.VendorCode = y.VendorCode;
                        a.VendorName = y.VendorName;
                        a.AccBankReceiveId = y.AccBankReceiveId;
                        a.AccBankReceiveName = y.AccBankReceiveName;
                        a.AccBankReceiveNumber = y.AccBankReceiveNumber;
                        a.BankId = y.BankId;
                        a.BankCode = y.BankCode;
                        a.BankName = y.BankName;
                        a.BankBranch = y.BankBranch;
                        a.BankShortName = y.BankShortName;
                        a.EmployeeId = y.EmployeeId;
                        a.EmployeeCode = y.EmployeeCode;
                        a.EmployeeName = y.EmployeeName;
                        a.CurrencyCode = y.CurrencyCode;
                        a.Calculation = y.Calculation;
                        a.ExchangeRate = y.ExchangeRate;
                        a.Reason = y.Reason;
                        a.Status = y.Status;
                        a.PaymentInfomationId = y.PaymentInfomationId;
                        a.CreatedBy = createdBy;
                        a.CreatedDate = DateTime.Now;
                        a.CreatedByName = createName;
                        childsAdd.Add(a);
                    } else
                    {
                        exist.Id = y.Id;
                        exist.Code = y.Code;
                        exist.RecordCode= y.RecordCode;
                        exist.RecordId= y.RecordId;
                        exist.Type= y.Type;
                        exist.Amount= y.Amount;
                        exist.Date= y.Date;
                        exist.PaymentMethodId = y.PaymentMethodId;
                        exist.PaymentMethodCode = y.PaymentMethodCode;
                        exist.PaymentMethodName = y.PaymentMethodName;
                        exist.VendorId = y.VendorId;
                        exist.VendorCode = y.VendorCode;
                        exist.VendorName = y.VendorName;
                        exist.AccBankReceiveId = y.AccBankReceiveId;
                        exist.AccBankReceiveName = y.AccBankReceiveName;
                        exist.AccBankReceiveNumber = y.AccBankReceiveNumber;
                        exist.BankId = y.BankId;
                        exist.BankCode = y.BankCode;
                        exist.BankName = y.BankName;
                        exist.BankBranch = y.BankBranch;
                        exist.BankShortName = y.BankShortName;
                        exist.EmployeeId = y.EmployeeId;
                        exist.EmployeeCode = y.EmployeeCode;
                        exist.EmployeeName = y.EmployeeName;
                        exist.CurrencyCode = y.CurrencyCode;
                        exist.Calculation = y.Calculation;
                        exist.ExchangeRate = y.ExchangeRate;
                        exist.Reason = y.Reason;
                        exist.Status = y.Status;
                        exist.PaymentInfomationId = y.PaymentInfomationId;
                        exist.UpdatedBy = createdBy;
                        exist.UpdatedDate = DateTime.Now;
                        exist.UpdatedByName = createName;

                        childsEdit.Add(exist);
                    }
                    
                }
                if (childsEdit?.Count > 0)
                {
                    listUpdPaymentStatus.AddRange(childsEdit);
                    _paymentInfomationRepository.Update(childsEdit);
                }

                var listDelete = listChild.Where(x => childsEdit.Count == 0 || !childsEdit.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                if (listDelete.Count > 0)
                {
                    _paymentInfomationRepository.Remove(listDelete);
                }

                if (childsAdd?.Count > 0)
                {
                    listUpdPaymentStatus.AddRange(childsAdd);
                    _paymentInfomationRepository.Add(childsAdd);
                }
            }

            if (x.Status== 2)
            {
                var listPurchaseOrders = await _purchaseOrderRepository.GetById(listUpdPaymentStatus.Select(x => (Guid)x.RecordId).ToList(), new List<string>());
                if (listPurchaseOrders.Count() > 0)
                {
                    await _paymentInfomationRepository.UnitOfWork.Commit();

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
            return await Commit(_paymentInfomationRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(PaymentInfomationAddRangeCommand request, CancellationToken cancellationToken)
        {
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;

            var items = request.List.Select(x => new PaymentInfomation()
            {
                Id = x.Id,
                AccBankReceiveId = x.AccBankReceiveId,
                AccBankReceiveName = x.AccBankReceiveName,
                AccBankReceiveNumber = x.AccBankReceiveNumber,
                BankId= x.BankId,
                BankCode= x.BankCode,
                BankName= x.BankName,
                BankBranch= x.BankBranch,
                BankShortName= x.BankShortName,
                Amount = x.Amount,
                Date = x.Date,
                EmployeeCode = x.EmployeeCode,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeName,
                CurrencyCode= x.CurrencyCode,
                ExchangeRate= x.ExchangeRate,
                Calculation= x.Calculation,
                PaymentMethodId = x.PaymentMethodId,
                PaymentMethodName = x.PaymentMethodName,
                RecordCode = x.RecordCode,
                RecordId = x.RecordId,
                TypeRecord = x.TypeRecord,
                Reason = x.Reason,
                Status = x.Status,
                Type = x.Type,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName
            }).ToList();
            _paymentInfomationRepository.Add(items);
            return await Commit(_paymentInfomationRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PaymentInfomationDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValid(_paymentInfomationRepository)) return request.ValidationResult;
            var item = await _paymentInfomationRepository.GetById(request.Id);
            var itemchild = await _paymentInfomationRepository.GetByParentId(request.Id);

            var child = itemchild?.Select(x => new PaymentInfomation
            {
                Id = (Guid)x.Id
            }).ToList();
            if (child.Count > 0)
            {
                _paymentInfomationRepository.Remove(child);
            }
            await _paymentInfomationRepository.UnitOfWork.Commit();
            var PaymentInfomation = new PaymentInfomation
            {
                Id = (Guid)request.Id
            };

            _paymentInfomationRepository.Remove(PaymentInfomation);

            var all = new List<PaymentInfomation>();
            all.Add(item);
            if (itemchild.Count() > 0)
            {
                all.AddRange(itemchild);
            }
            var listPurchaseOrders = await _purchaseOrderRepository.GetById(all.Select(x => (Guid)x.RecordId).ToList(), new List<string>());
            if (listPurchaseOrders.Count() > 0)
            {
                await _paymentInfomationRepository.UnitOfWork.Commit();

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

            return await Commit(_paymentInfomationRepository.UnitOfWork);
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
                    var refundAmount = listAllPaymentInfo.Where(x => x.RecordId == order.Id &&  x.Status == 2 && (x.Type == 4 || x.Type == 5)).ToList().Sum(x => x.Amount);
                    var disAmount = listDiscounts.Where(x => x.PurchaseOrderId == order.Id && x.Status == 2)
                        .Select(x => new { Amount = x.PurchaseDiscountProducts?.Sum(s => (decimal)(s.Quantity ?? 0) *(s.UnitPrice ?? 0) + (decimal)(s.Quantity ?? 0) * (s.UnitPrice) * (decimal)(s.TaxRate ?? 0) / 100) })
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
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task<ValidationResult> Handle(PaymentInfomationEditRangeCommand request, CancellationToken cancellationToken)
        {
            List<PaymentInfomation> listEnd = new List<PaymentInfomation>();
            List<PaymentInfomation> listAll = new List<PaymentInfomation>();
            var list = await _paymentInfomationRepository.GetByRecordId(request.Id);
            if (list.Count() > 0)
            {
                foreach (var x in list)
                {
                    listAll.Add(x);
                    listAll.AddRange(x.PaymentInfomations.ToList());
                }
            }
            var actioname = _context.UserClaims.FullName;
            var actionBy = _context.GetUserId();
            var actionDate = DateTime.Now;
            List<PaymentInfomation> listAdd = new List<PaymentInfomation>();
            List<PaymentInfomation> listEdit = new List<PaymentInfomation>();
            List<PaymentInfomation> listExist = new List<PaymentInfomation>();
            if (request.List.Count > 0)
            {
                foreach (var x in request.List)
                {
                    var exist = listAll?.Where(a => a.Id == x.Id).FirstOrDefault();
                    if (exist != null)
                    {
                        exist.AccBankReceiveId = x.AccBankReceiveId;
                        exist.AccBankReceiveName = x.AccBankReceiveName;
                        exist.AccBankReceiveNumber = x.AccBankReceiveNumber;
                        exist.BankId = x.BankId;
                        exist.BankCode = x.BankCode;
                        exist.BankName = x.BankName;
                        exist.BankBranch = x.BankBranch;
                        exist.BankShortName = x.BankShortName;
                        exist.Amount = x.Amount;
                        exist.Date = x.Date;
                        exist.EmployeeCode = x.EmployeeCode;
                        exist.EmployeeId = x.EmployeeId;
                        exist.EmployeeName = x.EmployeeName;
                        exist.CurrencyCode= x.CurrencyCode;
                        exist.ExchangeRate= x.ExchangeRate;
                        exist.Calculation= x.Calculation;
                        exist.PaymentMethodId = x.PaymentMethodId;
                        exist.PaymentMethodName = x.PaymentMethodName;
                        exist.RecordCode = x.RecordCode;
                        exist.RecordId = x.RecordId;
                        exist.TypeRecord = x.TypeRecord;
                        exist.Reason = x.Reason;
                        exist.Status = x.Status;
                        exist.UpdatedBy = actionBy;
                        exist.UpdatedDate = actionDate;
                        exist.UpdatedByName = actioname;
                        if (x.IsChange == true)
                        {
                            listEdit.Add(exist);
                        }
                        listExist.Add(exist);
                    }
                    else
                    {
                        listAdd.Add(new PaymentInfomation()
                        {
                            Id = x.Id,
                            Code= x.Code,
                            AccBankReceiveId = x.AccBankReceiveId,
                            AccBankReceiveName = x.AccBankReceiveName,
                            AccBankReceiveNumber = x.AccBankReceiveNumber,
                            BankId= x.BankId,
                            BankCode= x.BankCode,
                            BankName= x.BankName,
                            BankBranch= x.BankBranch,
                            BankShortName= x.BankShortName,
                            Amount = x.Amount,
                            Date = x.Date,
                            EmployeeCode = x.EmployeeCode,
                            EmployeeId = x.EmployeeId,
                            EmployeeName = x.EmployeeName,
                            CurrencyCode= x.CurrencyCode,
                            ExchangeRate= x.ExchangeRate,
                            Calculation= x.Calculation,
                            PaymentMethodId = x.PaymentMethodId,
                            PaymentMethodCode= x.PaymentMethodCode,
                            PaymentMethodName = x.PaymentMethodName,
                            RecordCode = x.RecordCode,
                            RecordId = x.RecordId,
                            TypeRecord = x.TypeRecord,
                            Reason = x.Reason,
                            Status = x.Status,
                            Type = x.Type,
                            VendorCode= x.VendorCode,
                            VendorId= x.VendorId,
                            VendorName= x.VendorName,
                            PaymentInfomationId = request.List.Where(l => x.PaymentInfomationId != null && l.FieldId == x.PaymentInfomationId).FirstOrDefault()?.Id,
                            CreatedBy = actionBy,
                            CreatedDate = actionDate,
                            CreatedByName = actioname
                        });
                    }
                }
            }
            var listDel = listAll.Where(x => !listExist.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
            if (listDel.Count > 0)
            {
                _paymentInfomationRepository.Remove(listDel);
            }
            if (listEdit.Count > 0)
            {
                listEnd.AddRange(listEdit);
                _paymentInfomationRepository.Update(listEdit);
            }
            if (listAdd.Count > 0)
            {
                listEnd.AddRange(listAdd);
                _paymentInfomationRepository.Add(listAdd);
            }
            await Commit(_paymentInfomationRepository.UnitOfWork);

            var paymentInfomation = await _paymentInfomationRepository.GetByRecordId(request.Id);
            if (paymentInfomation.Count() > 0)
            {
                var listadvanceRequest = await _advanceRequestRepository.GetById(request.Id);
                if (listadvanceRequest is not null)
                {
                    if (listadvanceRequest.TotalAmountRequest <= paymentInfomation.Sum(x => x.Amount))
                    {
                        listadvanceRequest.PaymentStatus = 2;
                    }
                    else
                    if (listadvanceRequest.TotalAmountRequest > paymentInfomation.Sum(x => x.Amount))
                    {
                        listadvanceRequest.PaymentStatus = 1;
                    }
                    listadvanceRequest.TotalAmountAdvance = paymentInfomation.Sum(x => x.Amount) * (listadvanceRequest.ExchangeRate ?? 1);
                    _advanceRequestRepository.Update(listadvanceRequest);
                }
            }
            else
            {
                var listadvanceRequest = await _advanceRequestRepository.GetById(request.Id);
                if (listadvanceRequest is not null)
                {
                    listadvanceRequest.PaymentStatus = 0;
                    listadvanceRequest.TotalAmountAdvance = paymentInfomation.Sum(x => x.Amount);
                    _advanceRequestRepository.Update(listadvanceRequest);
                }
            }
            //if (listEnd.Count > 0)
            //{
            //    var listPurchaseOrders = await _purchaseOrderRepository.GetById(listEnd.Select(x => (Guid)x.RecordId).ToList());
            //    if (listPurchaseOrders.Count() > 0)
            //    {
            //        await _paymentInfomationRepository.UnitOfWork.Commit();

            //        var check = await UpdatePaymentStatus(listPurchaseOrders);
            //        if (check)
            //        {
            //            return await Commit(_purchaseOrderRepository.UnitOfWork);
            //        } else
            //        {
            //            return new ValidationResult();
            //        }
            //    }
            //}
            if (listDel.Count == 0 && listEdit.Count == 0 && listAdd.Count == 0)
            {
                return new ValidationResult();
            }
            return await Commit(_advanceRequestRepository.UnitOfWork);
        }
    }
}
