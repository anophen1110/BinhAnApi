using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using FluentValidation.Results;
using MassTransit.Components;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Reflection.PortableExecutable;

namespace EA.Application.PO.Commands
{
    internal class PaymentRequestCommandHandler : CommandHandler,
        IRequestHandler<PaymentRequestAddCommand, ValidationResult>,
        IRequestHandler<PaymentRequestDeleteCommand, ValidationResult>,
        IRequestHandler<PaymentRequestEditCommand, ValidationResult>,
        IRequestHandler<PaymentRequestConfirmPaymentCommand, ValidationResult>,
        IRequestHandler<PaymentRequestProcessCommand, ValidationResult>,
        IRequestHandler<PaymentRequestUploadFileCommand, ValidationResult>
    {
        private readonly IPaymentRequestRepository _repository;
        private readonly IPaymentRequestDetailRepository _paymentRequestDetailRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IContextUser _context;

        public PaymentRequestCommandHandler(
            IPaymentRequestRepository paymentRequestRepository,
            IPaymentRequestDetailRepository paymentRequestDetailRepository,
            IContextUser context,
            IPurchaseOrderRepository purchaseOrderRepository
            )
        {
            _repository = paymentRequestRepository;
            _paymentRequestDetailRepository = paymentRequestDetailRepository;
            _context = context;
            _purchaseOrderRepository = purchaseOrderRepository;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(PaymentRequestAddCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPaymentRequest(_repository)) return request.ValidationResult;
            var createName = _context.UserClaims.FullName;
            var createdBy = _context.GetUserId();
            var createdDate = DateTime.Now;
            var PaymentRequest = new PaymentRequest
            {
                Id = request.Id,
                Code = request.Code,
                VendorId = request.VendorId,
                VendorCode = request.VendorCode,
                VendorName = request.VendorName,
                VendorBankId = request.VendorBankId,
                VendorAddressId = request.VendorAddressId,
                EmployeeId = request.EmployeeId,
                EmployeeCode = request.EmployeeCode,
                EmployeeName = request.EmployeeName,
                RequestDate = request.RequestDate,
                ExpectedPaymentDate = request.ExpectedPaymentDate,
                CurrencyCode = request.CurrencyCode,
                CurrencyName = request.CurrencyName,
                ExchangeRate = request.ExchangeRate,
                Calculation = request.Calculation,
                PaymentMethodId = request.PaymentMethodId,
                Payer = request.Payer,
                Note = request.Note,
                Content = request.Content,
                Status = request.Status,
                TotalRequestAmount = request.TotalRequestAmount,
                File = request.File,
                CreatedBy = createdBy,
                CreatedDate = createdDate,
                CreatedByName = createName,
            };
            _repository.Add(PaymentRequest);

            if (request.ListPaymentRequestDetail?.Count > 0)
            {
                List<PaymentRequestDetail> list = new List<PaymentRequestDetail>();
                foreach (var x in request.ListPaymentRequestDetail)
                {
                    var detail = new PaymentRequestDetail()
                    {
                        Id = x.Id,
                        PaymentRequestId = x.PaymentRequestId,
                        PurchaseOrderId = x.PurchaseOrderId,
                        PurchaseOrderCode = x.PurchaseOrderCode,
                        PurchaseDate = x.PurchaseDate,
                        TotalAmount = x.TotalAmount,
                        RequestAmount = x.RequestAmount,
                        AmountPaid = x.AmountPaid,
                        ExchangeRate = x.ExchangeRate,
                        Calculation = x.Calculation,
                        CurrencyCode = x.CurrencyCode,
                        RequestType = x.RequestType,
                        RequestPercent = x.RequestPercent,
                        DisplayOrder = x.DisplayOrder,
                        Note = x.Note
                    };
                    list.Add(detail);
                }
                _paymentRequestDetailRepository.Add(list);

            }

            return await Commit(_repository.UnitOfWork);
        }

        //Chức năng tạm thời không sử dụng nữa
        public async Task<ValidationResult> Handle(PaymentRequestConfirmPaymentCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.IsPaid = 1;
            _repository.Update(item);

            var details = await _paymentRequestDetailRepository.GetByParentId(request.Id);
            if (details?.Count() > 0)
            {
                var listOrderId = details.Select(s => (Guid)s.PurchaseOrderId).ToList();
                var listOrder = await _purchaseOrderRepository.GetById(listOrderId, new List<string>());
                var listPrDetail = await _paymentRequestDetailRepository.GetByOrderId(listOrderId);

                List<PurchaseOrder> orderUpdate = new List<PurchaseOrder>();
                foreach (var detail in details)
                {
                    var totalAmountPaid = listPrDetail.Where(x => x.PurchaseOrderId == detail.PurchaseOrderId).ToList().Sum(x => x.AmountPaid);
                    var order = listOrder.Where(x => x.Id == detail.PurchaseOrderId).FirstOrDefault();
                    var totalAmountOrder = order.PurchaseProducts.Sum(x => x.TotalAmount);
                    if (totalAmountPaid < totalAmountOrder && order.PaymentStatus != 1)
                    {
                        order.PaymentStatus = 1;
                        orderUpdate.Add(order);
                    }
                    if (totalAmountPaid >= totalAmountOrder && order.PaymentStatus != 2)
                    {
                        order.PaymentStatus = 2;
                        orderUpdate.Add(order);
                    }
                }
                if (orderUpdate.Count > 0)
                {
                    _purchaseOrderRepository.Update(orderUpdate);
                }
            }

            return await Commit(_repository.UnitOfWork);
        }
        //
        public async Task<ValidationResult> Handle(PaymentRequestDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPaymentRequest(_repository)) return request.ValidationResult;
            var PaymentRequest = new PaymentRequest
            {
                Id = request.Id
            };

            _repository.Remove(PaymentRequest);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PaymentRequestEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPaymentRequest(_repository)) return request.ValidationResult;
            var updateName = _context.UserClaims.FullName;
            var updatedBy = _context.GetUserId();
            var updatedDate = DateTime.Now;
            var paymentRequest = await _repository.GetById(request.Id);
            paymentRequest.VendorId = request.VendorId;
            paymentRequest.VendorCode = request.VendorCode;
            paymentRequest.VendorName = request.VendorName;
            paymentRequest.VendorBankId = request.VendorBankId;
            paymentRequest.VendorAddressId = request.VendorAddressId;
            paymentRequest.EmployeeId = request.EmployeeId;
            paymentRequest.EmployeeCode = request.EmployeeCode;
            paymentRequest.EmployeeName = request.EmployeeName;
            paymentRequest.RequestDate = request.RequestDate;
            paymentRequest.ExpectedPaymentDate = request.ExpectedPaymentDate;
            paymentRequest.CurrencyCode = request.CurrencyCode;
            paymentRequest.CurrencyName = request.CurrencyName;
            paymentRequest.ExchangeRate = request.ExchangeRate;
            paymentRequest.Calculation = request.Calculation;
            paymentRequest.PaymentMethodId = request.PaymentMethodId;
            paymentRequest.Payer = request.Payer;
            paymentRequest.Note = request.Note;
            paymentRequest.Content = request.Content;
            paymentRequest.Status = request.Status;
            paymentRequest.TotalRequestAmount = request.TotalRequestAmount;
            paymentRequest.File = request.File;
            paymentRequest.UpdatedBy = updatedBy;
            paymentRequest.UpdatedDate = updatedDate;
            paymentRequest.UpdatedByName = updateName;
            _repository.Update(paymentRequest);

            if (request.ListDeleteDetail?.Count > 0)
            {
                List<PaymentRequestDetail> list = new List<PaymentRequestDetail>();
                foreach (var d in request.ListDeleteDetail)
                {
                    var itemDel = await _paymentRequestDetailRepository.GetById(d.Id);
                    if (itemDel is not null)
                    {
                        list.Add(itemDel);
                    }
                }
                _paymentRequestDetailRepository.Remove(list);

            }
            if (request.ListPaymentRequestDetail?.Count > 0)
            {
                List<PaymentRequestDetail> listAdd = new List<PaymentRequestDetail>();
                List<PaymentRequestDetail> listUpdate = new List<PaymentRequestDetail>();
                foreach (var x in request.ListPaymentRequestDetail)
                {
                    var item = await _paymentRequestDetailRepository.GetById((Guid)x.Id);
                    if (item is not null)
                    {
                        item.PurchaseOrderId = x.PurchaseOrderId;
                        item.PurchaseOrderCode = x.PurchaseOrderCode;
                        item.PurchaseDate = x.PurchaseDate;
                        item.TotalAmount = x.TotalAmount;
                        item.RequestAmount = x.RequestAmount;
                        item.AmountPaid = x.AmountPaid;
                        item.ExchangeRate = x.ExchangeRate;
                        item.Calculation = x.Calculation;
                        item.CurrencyCode = x.CurrencyCode;
                        item.RequestType = x.RequestType;
                        item.RequestPercent = x.RequestPercent;
                        item.DisplayOrder = x.DisplayOrder;
                        item.Note = x.Note;
                        //item.UpdatedBy = updatedBy;
                        //item.UpdatedDate = updatedDate;
                        //item.UpdatedByName = updateName;
                        listUpdate.Add(item);
                    }
                    else
                    {
                        listAdd.Add(new PaymentRequestDetail()
                        {
                            Id = (Guid)x.Id,
                            PaymentRequestId = x.PaymentRequestId,
                            PurchaseOrderId = x.PurchaseOrderId,
                            PurchaseOrderCode = x.PurchaseOrderCode,
                            PurchaseDate = x.PurchaseDate,
                            TotalAmount = x.TotalAmount,
                            RequestAmount = x.RequestAmount,
                            AmountPaid = x.AmountPaid,
                            ExchangeRate = x.ExchangeRate,
                            Calculation = x.Calculation,
                            CurrencyCode = x.CurrencyCode,
                            RequestType = x.RequestType,
                            RequestPercent = x.RequestPercent,
                            DisplayOrder = x.DisplayOrder,
                            Note = x.Note
                            //CreatedBy = updatedBy,
                            //CreatedDate = updatedDate,
                            //CreatedByName = updateName,
                        });
                    }
                }
                if (listAdd.Count > 0)
                {
                    _paymentRequestDetailRepository.Add(listAdd);
                }
                if (listUpdate.Count > 0)
                {
                    _paymentRequestDetailRepository.Update(listUpdate);
                }
            }
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PaymentRequestProcessCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);

            item.Status = request.Status;
            item.ApproveBy = request.ApproveBy;
            item.ApproveByName = request.ApproveByName;
            item.ApproveComment = request.ApproveComment;
            item.ApproveDate = request.ApproveDate;
            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PaymentRequestUploadFileCommand request, CancellationToken cancellationToken)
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
