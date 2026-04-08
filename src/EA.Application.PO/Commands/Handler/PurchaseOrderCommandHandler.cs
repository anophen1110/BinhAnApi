using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.Context;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using Humanizer;
using MediatR;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace EA.Application.PO.Commands
{

    internal class PurchaseOrderCommandHandler : CommandHandler,
        IRequestHandler<PurchaseOrderAddCommand, ValidationResult>,
        IRequestHandler<PurchaseOrderDeleteCommand, ValidationResult>,
        IRequestHandler<POApproveCommand, ValidationResult>,
        IRequestHandler<ReceiptStatusCommand, ValidationResult>,
        IRequestHandler<PurchaseOrderEditCommand, ValidationResult>,
        IRequestHandler<PurchaseOrderEditRangeInvoiceCommand, ValidationResult>,
        IRequestHandler<PurchaseOrderUploadFileCommand, ValidationResult>,
        IRequestHandler<POCancelCommand, ValidationResult>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseProductRepository _purchaseOrderDetailRepository;
        private readonly IPurchaseRequestMappingOrderRepository _purchaseRequestMappingOrderRepository;
        private readonly IContextUser _contextUser;
        private readonly IOrderInvoiceRepository _orderInvoiceRepository;
        private readonly IExpectedDeliveryRepository _expectedDeliveryRepository;
        private readonly IOrderMappingContractRepository _orderMappingContractRepository;
        private readonly IPaymentPlanRepository _paymentPlanRepository;
        private readonly IPurchaseCostRepository _purchaseCostRepository;
        private readonly IReceiptGoodRepository _receiptGoodRepository;
        private readonly IHrmRepository _hrmRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IPOContextProcedures _pOContextProcedures;
        public PurchaseOrderCommandHandler(
            IPurchaseOrderRepository purchaseOrderRepository,
            IPurchaseProductRepository purchaseOrderDetailRepository,
            IPurchaseRequestMappingOrderRepository purchaseRequestMappingOrderRepository,
            IContextUser contextUser,
            IOrderInvoiceRepository orderInvoiceRepository,
            IExpectedDeliveryRepository expectedDeliveryRepository,
            IOrderMappingContractRepository orderMappingContractRepository,
            IPaymentPlanRepository paymentPlanRepository,
            IPurchaseCostRepository purchaseCostRepository,
            IWorkflowRepository workflowRepository,
            IHrmRepository hrmRepository,
            IReceiptGoodRepository receiptGoodRepository,
            IPOContextProcedures pOContextProcedures)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
            _purchaseRequestMappingOrderRepository = purchaseRequestMappingOrderRepository;
            _contextUser = contextUser;
            _orderInvoiceRepository = orderInvoiceRepository;
            _expectedDeliveryRepository = expectedDeliveryRepository;
            _orderMappingContractRepository = orderMappingContractRepository;
            _paymentPlanRepository = paymentPlanRepository;
            _purchaseCostRepository = purchaseCostRepository;
            _receiptGoodRepository = receiptGoodRepository;
            _hrmRepository = hrmRepository;
            _workflowRepository = workflowRepository;
            _pOContextProcedures = pOContextProcedures;
        }
        public void Dispose()
        {
            _purchaseOrderRepository.Dispose();
        }

        public async Task<ValidationResult> Handle(POApproveCommand request, CancellationToken cancellationToken)
        {
            var create = _contextUser.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _contextUser.UserClaims.FullName;
            var item = await _purchaseOrderRepository.GetById(request.Id);
            item.Status = request.Status;
            item.ApproveComment = request.ApproveComment;
            item.ApproveBy = create;
            item.ApproveDate = createdDate;
            item.ApproveByName = createName;

            _purchaseOrderRepository.Update(item);
            return await Commit(_purchaseOrderRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(ReceiptStatusCommand request, CancellationToken cancellationToken)
        {
            var item = await _purchaseOrderRepository.GetById(request.Id);
            item.ReceiptStatus = request.ReceiptStatus;
            _purchaseOrderRepository.Update(item);
            return await Commit(_purchaseOrderRepository.UnitOfWork);
        }
        public class PurchaseOrderAction
        {
            public string Data { get; set; }
            public string ListPurchaseProduct { get; set; }
            public string ListRequestMappingOrder { get; set; }
            public string ListExpectedDelivery { get; set; }
            public string ListInvoice { get; set; }
            public string ListPaymentPlan { get; set; }
            public string ListPurchaseCost { get; set; }
            public string ListReceiptGood { get; set; }
        }
        public async Task<ValidationResult> Handle(PurchaseOrderAddCommand request, CancellationToken cancellationToken)
        {
            try
            {
                PurchaseOrderAction data = new PurchaseOrderAction();

                var create = _contextUser.GetUserId();
                var createdDate = request.CreatedDate is not null ? (DateTime)request.CreatedDate : DateTime.Now;
                var createName = _contextUser.UserClaims.FullName;
                if (!request.IsValidPurchaseOrder(_purchaseOrderRepository)) return request.ValidationResult;
                string requestCode = String.Join(",", request.Details.Where(x => x.PurchaseRequestId != null).Select(x => x.PurchaseRequestId).Distinct().ToList());
                var item = ObjectMapper<PurchaseOrderAddCommand, PurchaseOrder>.MapToObject<PurchaseOrder>(request);
                item.WatcherId = create.ToString();
                item.CreatedBy = create;
                item.CreatedDate = createdDate;
                item.CreatedByName = createName;
                item.PurchaseRequestCode = requestCode;
                item.IsCreatedByContract = (request.ContractCode is null || request.ContractCode == "") ? false : true;

                data.Data = JsonConvert.SerializeObject(item);

                if (request.Details?.Count > 0)
                {
                    decimal? CalcAmount(decimal? amount, decimal? rate, string calc) =>
                                                !amount.HasValue || !rate.HasValue || rate == 0
                                                    ? amount
                                                    : Math.Round(
                                                        calc == "*"
                                                            ? amount.Value * rate.Value
                                                            : amount.Value / rate.Value,
                                                        2,
                                                        MidpointRounding.AwayFromZero
                                                    ); 
                    List<PurchaseProduct> list = new List<PurchaseProduct>();
                    List<PurchaseRequestMappingOrder> listMapping = new List<PurchaseRequestMappingOrder>();
                    foreach (var x in request.Details)
                    {
                        var detail = ObjectMapper<PurchaseProductDto, PurchaseProduct>.MapToObject<PurchaseProduct>(x);
                        detail.CreatedBy = create;
                        detail.CreatedDate = createdDate;
                        detail.CreatedByName = createName;
                        detail.TotalAmountQD = CalcAmount((decimal)detail.TotalAmount, (decimal)item.ExchangeRate, item.Calculation);
                        detail.QuantityReturned = 0;
                        detail.QuantityImported = 0;
                        list.Add(detail);
                        if (x.PurchaseRequestDetailId != null)
                        {
                            var mapping = new PurchaseRequestMappingOrder()
                            {
                                Id = Guid.NewGuid(),
                                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                                PurchaseProductId = x.Id,
                                QuantityPurchase = x.Quantity,
                                PurchaseOrderId = x.PurchaseOrderId,
                                PurchaseRequestId = x.PurchaseRequestId,
                                PurchaseRequestDetailIdOrigin = x.PurchaseRequestDetailIdOrigin
                            };
                            listMapping.Add(mapping);
                        }
                    }
                    data.ListPurchaseProduct = JsonConvert.SerializeObject(list);
                    data.ListRequestMappingOrder = JsonConvert.SerializeObject(listMapping);
                }

                if (request.ListExpectedDelivery?.Count > 0)
                {
                    List<ExpectedDelivery> list = new List<ExpectedDelivery>();
                    foreach (var x in request.ListExpectedDelivery)
                    {
                        var parent = request.Details.Where(a => a.FieldId == x.PurchaseProductId).FirstOrDefault();
                        list.Add(new ExpectedDelivery()
                        {
                            Id = Guid.NewGuid(),
                            PurchaseProductId = parent.Id,
                            ExpectedDate = x.ExpectedDate,
                            QuantityExpected = x.QuantityExpected,
                            Note = x.Note,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createName
                        });
                    }
                    data.ListExpectedDelivery = JsonConvert.SerializeObject(list);
                }

                if (request.ListInvoice?.Count > 0)
                {
                    List<OrderInvoice> list = new List<OrderInvoice>();
                    foreach (var x in request.ListInvoice)
                    {
                        list.Add(new OrderInvoice()
                        {
                            Id = x.Id,
                            OrderCode = x.OrderCode,
                            OrderId = x.OrderId,
                            Date = x.Date,
                            Note = x.Note,
                            Number = x.Number,
                            FormNo = x.FormNo,
                            Serial = x.Serial,
                            Value = x.Value,
                            DisplayOrder = x.DisplayOrder,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createName
                        });
                    }

                    data.ListInvoice = JsonConvert.SerializeObject(list);
                }
                if (request.ListPaymentPlan?.Count > 0)
                {
                    List<PaymentPlan> list = new List<PaymentPlan>();
                    foreach (var x in request.ListPaymentPlan)
                    {
                        list.Add(new PaymentPlan()
                        {
                            Id = x.Id,
                            PurchaseOrderId = x.PurchaseOrderId,
                            Date = x.Date,
                            TypePayment = x.TypePayment,
                            Amount = x.Amount,
                            Percent = x.Percent,
                            Note = x.Note,
                            DisplayOrder = x.DisplayOrder,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createName
                        });
                    }
                    data.ListPaymentPlan = JsonConvert.SerializeObject(list);
                }

                if (request.ListPurchaseCost?.Count > 0)
                {
                    List<PurchaseCost> list = ObjectMapper<PurchaseCostDto, PurchaseCost>.MapToList<PurchaseCost>(request.ListPurchaseCost).Select(x =>
                    {
                        x.CreatedBy = create;
                        x.CreatedDate = createdDate;
                        x.CreatedByName = createName;
                        return x;
                    }).ToList();

                    data.ListPurchaseCost = JsonConvert.SerializeObject(list);
                }
                if (request.ListReceiptGood?.Count > 0)
                {
                    List<ReceiptGood> list = ObjectMapper<ReceiptGoodDto, ReceiptGood>.MapToList<ReceiptGood>(request.ListReceiptGood).Select(x =>
                    {
                        x.CreatedBy = create;
                        x.CreatedDate = createdDate;
                        x.CreatedByName = createName;
                        return x;
                    }).ToList();
                    data.ListReceiptGood = JsonConvert.SerializeObject(list);
                }

                NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
                var result = await _pOContextProcedures.spAction_Add_Edit_Del(
                        "PurchaseOrder",
                        "Add",
                        data.Data,
                        data.ListPurchaseProduct,
                        data.ListRequestMappingOrder,
                        data.ListExpectedDelivery,
                        data.ListInvoice,
                        data.ListPaymentPlan,
                        data.ListPurchaseCost,
                        data.ListReceiptGood,
                        output
                );
                var _err = (output.Value ?? "").Split(";");
                var _errText = _err.Length == 2 ? _err[1] : _err[0];
                var _errKey = _err.Length == 2 ? _err[0] : "";
                var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };

                ValidationResult rs = new ValidationResult();
                if (output.Value == null || output.Value == "")
                {
                    try
                    {
                        if (request.HasWorkflow == true)
                        {
                            await WorkflowUtilities.Initialize(item, ResourceCodeDefine.DonMuaHang, request.IsTransferProcess, _contextUser, _workflowRepository);
                        }
                    }
                    catch (Exception ex)
                    {
                        return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
                    }
                    return rs;
                }
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", _errText) });
            }
            catch (Exception exception)
            {
                return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", exception.Message) } };
            }

        }

        public async Task<ValidationResult> Handle(PurchaseOrderDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidPurchaseOrder(_purchaseOrderRepository)) return request.ValidationResult;

            var orderCreatedContract = await _orderMappingContractRepository.GetListById(request.Id, 2);
            if (orderCreatedContract.Any())
            {
                return new ValidationResult() { Errors = new List<ValidationFailure>() { new ValidationFailure("errorMessage", "Order created contract. Cannot delete") } };
            }
            var item = await _purchaseOrderRepository.GetById(request.Id);
            var itemDetails = await _purchaseOrderDetailRepository.GetByParentId(request.Id);

            var PurchaseOrder = new PurchaseOrder
            {
                Id = request.Id
            };

            var maps = await _purchaseRequestMappingOrderRepository.GetByPurchaseOrder(request.Id);
            _purchaseRequestMappingOrderRepository.Remove(maps);

            List<PurchaseProduct> list = new List<PurchaseProduct>();
            foreach (var i in itemDetails)
            {
                list.Add(new PurchaseProduct()
                {
                    Id = i.Id
                });
            }
            _purchaseOrderDetailRepository.Remove(list);

            if (item.ContractId == null)
            {
            }
            else
            {
                var mapping = await _orderMappingContractRepository.GetListById(request.Id, 1);
                if (mapping.Count() > 0)
                {
                    _orderMappingContractRepository.Remove(mapping);
                }
            }


            _purchaseOrderRepository.Remove(PurchaseOrder);
            var res = await Commit(_purchaseOrderRepository.UnitOfWork);

            var Action = "AfterDeletePurchaseOrder";
            var Screen = "PurchaseOrder";
            var detailObj = itemDetails.Where(x => x.PurchaseRequestDetailId != null).Select(x => x.PurchaseRequestDetailId).ToList();
            if (detailObj.Count() > 0)
            {
                NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
                var result = await _pOContextProcedures.spUpdateAction(
                    Action,
                        Screen,
                        request.Id.ToString(),
                        String.Join(",", detailObj),
                        output
                );
            }

            return res;
        }

        public async Task<ValidationResult> Handle(PurchaseOrderEditCommand request, CancellationToken cancellationToken)
        {
            try
            {
                PurchaseOrderAction data = new PurchaseOrderAction();
                if (!request.IsValidPurchaseOrder(_purchaseOrderRepository, request.Id)) return request.ValidationResult;

                var actionBy = _contextUser.GetUserId();
                var actionDate = DateTime.UtcNow;
                var actionByName = _contextUser.UserClaims.FullName;

                string requestCode = String.Join(",", request.Details.Where(x => x.PurchaseRequestId != null).Select(x => x.PurchaseRequestId).Distinct().ToList());

                var item = await _purchaseOrderRepository.GetById(request.Id);
                var _ = ObjectMapper<PurchaseOrderEditCommand, PurchaseOrder>.MapToObject<PurchaseOrder>(request);

                _.PurchaseRequestCode = requestCode;
                _.IsCreatedByContract = (request.ContractCode is null || request.ContractCode == "") ? false : true;
                _.CreatedBy = item.CreatedBy;
                _.CreatedDate = item.CreatedDate;
                _.CreatedByName = item.CreatedByName;
                _.UpdatedBy = actionBy;
                _.UpdatedDate = request.UpdatedDate;
                _.UpdatedByName = actionByName;
                _.Id = item.Id;
                data.Data = JsonConvert.SerializeObject(_);

                var mappings = await _purchaseRequestMappingOrderRepository.GetByPurchaseOrder(request.Id);
                if (request.Details?.Count > 0)
                {
                    List<PurchaseRequestMappingOrder> listMappingAdd = new List<PurchaseRequestMappingOrder>();
                    List<PurchaseRequestMappingOrder> listMappingUpdate = new List<PurchaseRequestMappingOrder>();
                    List<PurchaseRequestMappingOrder> listMapping = new List<PurchaseRequestMappingOrder>();
                    List<PurchaseProduct> listAdd = new List<PurchaseProduct>();
                    List<PurchaseProduct> listUpdate = new List<PurchaseProduct>();
                    List<PurchaseProduct> list = new List<PurchaseProduct>();
                    foreach (var x in request.Details)
                    {
                        var record = item.PurchaseProducts?.FirstOrDefault(a => a.Id == x.Id);
                        decimal? CalcAmount(decimal? amount, decimal? rate, string calc) =>
                            !amount.HasValue || !rate.HasValue || rate == 0
                                ? amount
                                : Math.Round(
                                    calc == "*"
                                        ? amount.Value * rate.Value
                                        : amount.Value / rate.Value,
                                    2,
                                    MidpointRounding.AwayFromZero
                                );

                        if (record is null)
                        {
                            var detail = ObjectMapper<PurchaseProductDto, PurchaseProduct>.MapToObject<PurchaseProduct>(x);
                            detail.CreatedBy = actionBy;
                            detail.CreatedDate = actionDate;
                            detail.CreatedByName = actionByName;
                            detail.TotalAmountQD = CalcAmount((decimal)detail.TotalAmount, (decimal)item.ExchangeRate, item.Calculation);
                            detail.QuantityReturned = 0;
                            detail.QuantityImported = 0;
                            listAdd.Add(detail);
                        }
                        else
                        {
                            PurchaseProduct _detail = ObjectMapper<PurchaseProductDto, PurchaseProduct>.MapToObject<PurchaseProduct>(x);
                            _detail.UpdatedBy = actionBy;
                            _detail.UpdatedDate = actionDate;
                            _detail.UpdatedByName = actionByName;
                            _detail.TotalAmountQD = CalcAmount((decimal)_detail.TotalAmount, (decimal)item.ExchangeRate, item.Calculation);
                            _detail.CreatedBy = record.CreatedBy;
                            _detail.CreatedDate = record.CreatedDate;
                            _detail.CreatedByName = record.CreatedByName;
                            _detail.Id = record.Id;

                            listUpdate.Add(_detail);
                        }

                        var itemMapping = mappings?.FirstOrDefault(a => a.PurchaseProductId == x.Id);
                        if (itemMapping is null && x.PurchaseRequestDetailId != null)
                        {
                            var mapping = new PurchaseRequestMappingOrder()
                            {
                                Id = Guid.NewGuid(),
                                PurchaseOrderId = x.PurchaseOrderId,
                                PurchaseRequestId = x.PurchaseRequestId,
                                PurchaseRequestDetailId = x.PurchaseRequestDetailId,
                                PurchaseRequestDetailIdOrigin = x.PurchaseRequestDetailIdOrigin,
                                PurchaseProductId = x.Id,
                                QuantityPurchase = x.Quantity,
                                QuantityPurchased = null
                            };
                            listMappingAdd.Add(mapping);
                        }
                        else if (itemMapping != null && x.PurchaseRequestDetailId != null)
                        {
                            itemMapping.QuantityPurchase = x.Quantity;
                            listMappingUpdate.Add(itemMapping);
                        }
                    }
                    list.AddRange(listAdd);
                    list.AddRange(listUpdate);
                    data.ListPurchaseProduct = JsonConvert.SerializeObject(list);

                    listMapping.AddRange(listMappingAdd);
                    listMapping.AddRange(listMappingUpdate);
                    data.ListRequestMappingOrder = JsonConvert.SerializeObject(listMapping);

                }

                var expectedDelivery = await _expectedDeliveryRepository.GetByPurchaseOrderId(request.Id);
                if (request.ListExpectedDelivery.Count > 0)
                {
                    List<ExpectedDelivery> list = new List<ExpectedDelivery>();
                    List<ExpectedDelivery> listAdd = new List<ExpectedDelivery>();
                    List<ExpectedDelivery> listUpdate = new List<ExpectedDelivery>();
                    List<ExpectedDelivery> listExist = new List<ExpectedDelivery>();
                    foreach (var x in request.ListExpectedDelivery)
                    {
                        var record = expectedDelivery?.Where(y => y.Id == x.Id).FirstOrDefault();
                        if (record is null)
                        {
                            var parent = request.Details.Where(a => a.FieldId == x.PurchaseProductId).FirstOrDefault();
                            listAdd.Add(new ExpectedDelivery
                            {
                                Id = Guid.NewGuid(),
                                PurchaseProductId = parent.Id,
                                ExpectedDate = x.ExpectedDate,
                                QuantityExpected = x.QuantityExpected,
                                Note = x.Note,
                                CreatedBy = actionBy,
                                CreatedDate = actionDate,
                                CreatedByName = actionByName
                            });
                        }
                        else
                        {
                            record.QuantityExpected = x.QuantityExpected;
                            record.Note = x.Note;
                            record.ExpectedDate = x.ExpectedDate;
                            record.UpdatedBy = actionBy;
                            record.UpdatedDate = actionDate;
                            record.UpdatedByName = actionByName;
                            if (x.IsChange == true)
                            {
                                listUpdate.Add(record);
                            }
                            listExist.Add(record);
                        }
                    }
                    list.AddRange(listAdd);
                    list.AddRange(listUpdate);
                    data.ListExpectedDelivery = JsonConvert.SerializeObject(list);
                }

                var invoices = await _orderInvoiceRepository.GetByParentId(request.Id);
                if (request.ListInvoice?.Count > 0)
                {
                    List<OrderInvoice> list = new List<OrderInvoice>();
                    List<OrderInvoice> listAdd = new List<OrderInvoice>();
                    List<OrderInvoice> listUpdate = new List<OrderInvoice>();

                    foreach (var x in request.ListInvoice)
                    {
                        var record = invoices?.FirstOrDefault(a => a.Id == x.Id);
                        var detail = new OrderInvoice();

                        if (record is null)
                        {
                            detail.Id = Guid.NewGuid();
                            detail.OrderId = x.OrderId;
                            detail.OrderCode = x.OrderCode;
                            detail.Date = x.Date;
                            detail.Note = x.Note;
                            detail.Value = x.Value;
                            detail.FormNo = x.FormNo;
                            detail.Serial = x.Serial;
                            detail.Number = x.Number;
                            detail.DisplayOrder = x.DisplayOrder;
                            detail.CreatedBy = actionBy;
                            detail.CreatedDate = actionDate;
                            detail.CreatedByName = actionByName;
                            listAdd.Add(detail);
                        }
                        else
                        {
                            record.Date = x.Date;
                            record.Note = x.Note;
                            record.Number = x.Number;
                            record.FormNo = x.FormNo;
                            record.Serial = x.Serial;
                            record.Value = x.Value;
                            record.DisplayOrder = x.DisplayOrder;
                            record.UpdatedBy = actionBy;
                            record.UpdatedDate = actionDate;
                            record.UpdatedByName = actionByName;
                            listUpdate.Add(record);
                        }
                    }

                    list.AddRange(listAdd);
                    list.AddRange(listUpdate);
                    data.ListInvoice = JsonConvert.SerializeObject(list);
                }

                if (request.ListPurchaseCost?.Count > 0)
                {
                    List<PurchaseCost> list = new List<PurchaseCost>();
                    List<Guid> guids = item.PurchaseCosts.Select(x => x.Id).ToList();
                    List<PurchaseCost> listAdd = ObjectMapper<PurchaseCostDto, PurchaseCost>.MapToList<PurchaseCost>(request.ListPurchaseCost.Where(x => !guids.Contains(x.Id)).ToList())
                        .Select(x =>
                        {
                            x.Id = Guid.NewGuid();
                            x.CreatedBy = actionBy;
                            x.CreatedDate = actionDate;
                            x.CreatedByName = actionByName;
                            return x;
                        }).ToList();
                    List<PurchaseCost> listUpdate = ObjectMapper<PurchaseCostDto, PurchaseCost>.MapToList<PurchaseCost>(request.ListPurchaseCost.Where(x => guids.Contains(x.Id)).ToList())
                        .Select(x =>
                         {
                             var record = item.PurchaseCosts?.FirstOrDefault(a => a.Id == x.Id);
                             x.UpdatedBy = actionBy;
                             x.UpdatedDate = actionDate;
                             x.UpdatedByName = actionByName;
                             x.CreatedBy = record.CreatedBy;
                             x.CreatedByName = record.CreatedByName;
                             x.CreatedDate = record.CreatedDate;
                             x.Id = record.Id;
                             return x;
                         }).ToList();


                    list.AddRange(listAdd);
                    list.AddRange(listUpdate);
                    data.ListPurchaseCost = JsonConvert.SerializeObject(list);
                }

                if (request.ListReceiptGood?.Count > 0)
                {
                    List<ReceiptGood> list = new List<ReceiptGood>();
                    List<Guid> guids = item.ReceiptGoods.Select(x => x.Id).ToList();
                    List<ReceiptGood> listAdd = ObjectMapper<ReceiptGoodDto, ReceiptGood>.MapToList<ReceiptGood>(request.ListReceiptGood.Where(x => !guids.Contains(x.Id)).ToList())
                        .Select(x =>
                        {
                            x.Id = Guid.NewGuid();
                            x.CreatedBy = actionBy;
                            x.CreatedDate = actionDate;
                            x.CreatedByName = actionByName;
                            return x;
                        }).ToList();
                    List<ReceiptGood> listUpdate = ObjectMapper<ReceiptGoodDto, ReceiptGood>.MapToList<ReceiptGood>(request.ListReceiptGood.Where(x => guids.Contains(x.Id)).ToList())
                        .Select(x =>
                        {
                            var record = item.ReceiptGoods?.Where(a => a.Id == x.Id).FirstOrDefault();
                            x.UpdatedBy = actionBy;
                            x.UpdatedDate = actionDate;
                            x.UpdatedByName = actionByName;
                            x.CreatedBy = record.CreatedBy;
                            x.CreatedByName = record.CreatedByName;
                            x.CreatedDate = record.CreatedDate;
                            x.Id = record.Id;
                            return x;
                        }).ToList();

                    list.AddRange(listAdd);
                    list.AddRange(listUpdate);
                    data.ListReceiptGood = JsonConvert.SerializeObject(list);
                }

                var paymentPlan = await _paymentPlanRepository.GetByParentId(request.Id);
                if (request.ListPaymentPlan?.Count > 0)
                {
                    List<PaymentPlan> list = new List<PaymentPlan>();
                    List<PaymentPlan> listAdd = new List<PaymentPlan>();
                    List<PaymentPlan> listUpdate = new List<PaymentPlan>();

                    foreach (var x in request.ListPaymentPlan)
                    {
                        var record = paymentPlan?.FirstOrDefault(a => a.Id == x.Id);
                        var detail = new PaymentPlan();

                        if (record is null)
                        {
                            detail.Id = Guid.NewGuid();
                            detail.PurchaseOrderId = x.PurchaseOrderId;
                            detail.Date = x.Date;
                            detail.Note = x.Note;
                            detail.Percent = x.Percent;
                            detail.Amount = x.Amount;
                            detail.TypePayment = x.TypePayment;
                            detail.DisplayOrder = x.DisplayOrder;
                            detail.CreatedBy = actionBy;
                            detail.CreatedDate = actionDate;
                            detail.CreatedByName = actionByName;
                            listAdd.Add(detail);
                        }
                        else
                        {
                            record.Date = x.Date;
                            record.Note = x.Note;
                            record.Percent = x.Percent;
                            record.Amount = x.Amount;
                            record.TypePayment = x.TypePayment;
                            record.DisplayOrder = x.DisplayOrder;
                            record.UpdatedBy = actionBy;
                            record.UpdatedDate = actionDate;
                            record.UpdatedByName = actionByName;
                            listUpdate.Add(record);
                        }
                    }

                    list.AddRange(listAdd);
                    list.AddRange(listUpdate);
                    data.ListPaymentPlan = JsonConvert.SerializeObject(list);
                }

                NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
                var result = await _pOContextProcedures.spAction_Add_Edit_Del(
                        "PurchaseOrder",
                        "Edit",
                        data.Data,
                        data.ListPurchaseProduct,
                        data.ListRequestMappingOrder,
                        data.ListExpectedDelivery,
                        data.ListInvoice,
                        data.ListPaymentPlan,
                        data.ListPurchaseCost,
                        data.ListReceiptGood,
                        output
                );
                var _err = (output.Value ?? "").Split(";");
                var _errText = _err.Length == 2 ? _err[1] : _err[0];
                var _errKey = _err.Length == 2 ? _err[0] : "";
                var _return = new { errors = _errText, key = _errKey, isValid = output.Value == null || output.Value == "" };
                ValidationResult rs = new ValidationResult();
                if (output.Value == null || output.Value == "")
                {
                    try
                    {
                        if (request.IsTransferProcess == true)
                        {
                            await WorkflowUtilities.Approve(item, _contextUser, _workflowRepository);
                        }
                    }
                    catch (Exception ex)
                    {
                        return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
                    }
                    return rs;
                }
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", _errText) });
            }
            catch (Exception ex)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
            }
        }
        public async Task<ValidationResult> Handle(PurchaseOrderEditRangeInvoiceCommand request, CancellationToken cancellationToken)
        {
            var actionBy = _contextUser.GetUserId();
            var actionDate = DateTime.Now;
            var actionByName = _contextUser.UserClaims.FullName;

            var invoices = await _orderInvoiceRepository.GetByParentId(request.Id);
            if (request.ListInvoice?.Count > 0)
            {
                List<OrderInvoice> listAdd = new List<OrderInvoice>();
                List<OrderInvoice> listUpdate = new List<OrderInvoice>();

                foreach (var x in request.ListInvoice)
                {
                    var record = invoices?.FirstOrDefault(a => a.Id == x.Id);
                    var detail = new OrderInvoice();

                    if (record is null)
                    {
                        detail.Id = Guid.NewGuid();
                        detail.OrderId = x.OrderId;
                        detail.OrderCode = x.OrderCode;
                        detail.Date = x.Date;
                        detail.Note = x.Note;
                        detail.Value = x.Value;
                        detail.FormNo = x.FormNo;
                        detail.Serial = x.Serial;
                        detail.Number = x.Number;
                        detail.DisplayOrder = x.DisplayOrder;
                        detail.CreatedBy = actionBy;
                        detail.CreatedDate = actionDate;
                        detail.CreatedByName = actionByName;
                        listAdd.Add(detail);
                    }
                    else
                    {
                        record.Date = x.Date;
                        record.Note = x.Note;
                        record.Number = x.Number;
                        record.FormNo = x.FormNo;
                        record.Serial = x.Serial;
                        record.Value = x.Value;
                        record.DisplayOrder = x.DisplayOrder;
                        record.UpdatedBy = actionBy;
                        record.UpdatedDate = actionDate;
                        record.UpdatedByName = actionByName;
                        listUpdate.Add(record);
                    }
                    if (listUpdate?.Count > 0)
                    {
                        _orderInvoiceRepository.Update(listUpdate);
                    }

                    var listDelete = invoices.Where(x => listUpdate.Count == 0 || !listUpdate.Select(l => l.Id).ToList().Contains(x.Id)).ToList();
                    if (listDelete.Count > 0)
                    {
                        _orderInvoiceRepository.Remove(listDelete);
                    }

                    if (listAdd?.Count > 0)
                    {
                        _orderInvoiceRepository.Add(listAdd);
                    }
                }
            }

            return await Commit(_orderInvoiceRepository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(PurchaseOrderUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _purchaseOrderRepository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _contextUser.GetUserId();
            item.UpdatedByName = _contextUser.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _purchaseOrderRepository.Update(item);

            return await Commit(_purchaseOrderRepository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(POCancelCommand request, CancellationToken cancellationToken)
        {
            var item = await _purchaseOrderRepository.GetById(request.Id);
            var createdBy = _contextUser.GetUserId();
            //var em = await _hrmRepository.GetEmployeeByUserId(createdBy);
            if (request.IsStatusCancel == 0 || request.IsStatusCancel is null)
            {
                item.DateCancel = DateTime.Now;
                item.StatusCancel = request.StatusCancel;
                item.IsStatusCancel = request.IsStatusCancel;
                item.Reason = request.Reason;
                item.ContentCancel = request.ContentCancel;
                item.UserIdCancel = request.UserIdCancel;
                item.UserNameCancel = request.UserNameCancel;
                item.DepartmentIdCancel = request.DepartmentIdCancel;
                item.DepartmentNameCancel = request.DepartmentNameCancel;
            }
            else
            {
                if (item.StatusCancel == 1 && request.IsStatusCancel == 1)
                {
                    item.Status = 0;
                    item.ReceiptStatus = 0;
                }
                else
                if (item.StatusCancel == 2 && request.IsStatusCancel == 1)
                {
                    item.Status = 3;
                }
                item.IsStatusCancel = request.IsStatusCancel;
                item.CommentCancel = request.CommentCancel;
            }
            _purchaseOrderRepository.Update(item);
            return await Commit(_purchaseOrderRepository.UnitOfWork);
        }
    }
}
