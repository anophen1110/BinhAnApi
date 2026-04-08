using DocumentFormat.OpenXml.InkML;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Context;
using EA.NetDevPack.Mediator;
using EA.NetDevPack.Messaging;
using EA.NetDevPack.Utilities;
using FluentValidation.Results;
using MediatR;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace EA.Application.PO.Commands
{
    internal class AdvanceRequestCommandHandler : CommandHandler,
        IRequestHandler<AdvanceRequestAddCommand, ValidationResult>,
        IRequestHandler<AdvanceRequestDeleteCommand, ValidationResult>,
        IRequestHandler<AdvanceRequestApproveCommand, ValidationResult>,
        IRequestHandler<AdvanceRequestEditCommand, ValidationResult>,
        IRequestHandler<AdvanceRequestUploadFileCommand, ValidationResult>,
        IRequestHandler<AdvanceRequestStatusCommand, ValidationResult>,
        IRequestHandler<UpdateAdvancePayCommand, ValidationResult>,
        IRequestHandler<UpdateAdvancePayStatusCommand, ValidationResult>,
        IRequestHandler<AdvanceRequestUpdateAmountPaymentCommand, ValidationResult>
    {
        private readonly IAdvanceRequestRepository _repository;
        private readonly IAdvanceRequestDetailRepository _advanceRequestDetailRepository;
        private readonly IAdvanceRequestAttachRepository _advanceRequestAttachRepository;
        private readonly IAdvanceRequestDeductionRepository _advanceRequestDeductionRepository;
        private readonly IAdvanceRequestInvoiceRepository _advanceRequestInvoiceRepository;
        private readonly ISyntaxCodeRepository _syntaxCodeRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IContextUser _contextUser;
        private readonly IPOContextProcedures _contextProcedures;

        public AdvanceRequestCommandHandler(
            IAdvanceRequestRepository advanceRequestRepository,
            IAdvanceRequestDetailRepository advanceRequestDetailRepository,
            IAdvanceRequestAttachRepository advanceRequestAttachRepository,
            IAdvanceRequestDeductionRepository advanceRequestDeductionRepository,
            IAdvanceRequestInvoiceRepository advanceRequestInvoiceRepository,
            ISyntaxCodeRepository syntaxCodeRepository,
            IPurchaseOrderRepository purchaseOrderRepository,
            IWorkflowRepository workflowRepository,
            IContextUser contextUser,
            IPOContextProcedures contextProcedures)
        {
            _repository = advanceRequestRepository;
            _advanceRequestDetailRepository = advanceRequestDetailRepository;
            _advanceRequestAttachRepository = advanceRequestAttachRepository;
            _advanceRequestDeductionRepository = advanceRequestDeductionRepository;
            _advanceRequestInvoiceRepository = advanceRequestInvoiceRepository;
            _syntaxCodeRepository = syntaxCodeRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _workflowRepository = workflowRepository;
            _contextUser = contextUser;
            _contextProcedures = contextProcedures;
        }
        public void Dispose()
        {
            _repository.Dispose();
        }

        public async Task<ValidationResult> Handle(AdvanceRequestApproveCommand request, CancellationToken cancellationToken)
        {
            var create = _contextUser.GetUserId();
            var createdDate = DateTime.Now;
            var createName = _contextUser.UserClaims.FullName;
            var item = await _repository.GetById(request.Id);
            item.Status = request.Status;
            item.ApproveComment = request.ApproveComment;
            item.ApproveBy = create;
            item.ApproveDate = createdDate;
            item.ApproveByName = createName;

            _repository.Update(item);
            return await Commit(_repository.UnitOfWork);
        }
        public async Task<ValidationResult> Handle(AdvanceRequestAddCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (!request.IsValidAdvanceRequest(_repository)) return request.ValidationResult;
                var organizationId = await _syntaxCodeRepository.GetOrganization();
                var create = _contextUser.GetUserId();
                var createdDate = DateTime.Now;
                var createdName = _contextUser.UserClaims.FullName;
                List<AdvanceRequestDetail> listAddDetail = new List<AdvanceRequestDetail>();
                List<PurchaseOrder> listEditPurchaseOrder = new List<PurchaseOrder>();
                if (request.ListDetailAdd?.Count > 0)
                {
                    var payment = await _advanceRequestDetailRepository.GetByOrderId(request.ListDetailAdd.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList());
                    var purchaseeOrder = await _purchaseOrderRepository.GetById(request.ListDetailAdd.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList(), new List<string>());
                    foreach (var d in request.ListDetailAdd)
                    {
                        listAddDetail.Add(new AdvanceRequestDetail()
                        {
                            Id = d.Id,
                            AdvanceRequestId = d.AdvanceRequestId,
                            AdvanceRequestCode = d.AdvanceRequestCode,
                            VoucherTypeId = d.VoucherTypeId,
                            VoucherTypeCode = d.VoucherTypeCode,
                            VoucherTypeName = d.VoucherTypeName,
                            VendorId = d.VendorId,
                            VendorCode = d.VendorCode,
                            VendorName = d.VendorName,
                            TypeObject = d.TypeObject,
                            ObjectId = d.ObjectId,
                            ObjectCode = d.ObjectCode,
                            ObjectName = d.ObjectName,
                            VendorBankId = d.VendorBankId,
                            VendorBankName = d.VendorBankName,
                            VendorBankNumber = d.VendorBankNumber,
                            VendorBankOwner = d.VendorBankOwner,
                            PaymentMethodId = d.PaymentMethodId,
                            PaymentMethodCode = d.PaymentMethodCode,
                            PaymentMethodName = d.PaymentMethodName,
                            PurchaseOrderId = d.PurchaseOrderId,
                            PurchaseOrderCode = d.PurchaseOrderCode,
                            PurchaseDate = d.PurchaseDate,
                            SoId = d.SoId,
                            SoCode = d.SoCode,
                            Amount = d.Amount,
                            AmountPayment = d.AmountPayment,
                            AmountOk = d.AmountOk,
                            AdvanceAmount = d.AdvanceAmount,
                            RequestAmount = d.RequestAmount,
                            RequestAmountQd = d.RequestAmountQd,
                            AdvanceAmountQd = d.AdvanceAmountQd,
                            RequestPercent = d.RequestPercent,
                            RequestType = d.RequestType,
                            Note = d.Note,
                            Status = 0,
                            ExchangeRate = d.ExchangeRate,
                            Calculation = d.Calculation,
                            CurrencyCode = d.CurrencyCode,
                            SortOrder = d.SortOrder,
                            ImportCode = d.ImportCode,
                            InvoiceId = d.InvoiceId,
                            InvoiceCode = d.InvoiceCode,
                            InvoiceDate = d.InvoiceDate,
                            InvoiceForm = d.InvoiceForm,
                            InvoiceSymbol = d.InvoiceSymbol,
                            CostType = d.CostType,
                            InvoiceReceive = d.InvoiceReceive,
                            DeclarationDate = d.DeclarationDate,
                            BillNumber = d.BillNumber,
                            CostId = d.CostId,
                            CostCode = d.CostCode,
                            CostName = d.CostName,
                            ServiceProviderId = d.ServiceProviderId,
                            ServiceProviderCode = d.ServiceProviderCode,
                            ServiceProviderName = d.ServiceProviderName,
                            TextField1 = d.TextField1,
                            TextField2 = d.TextField2,
                            TextField3 = d.TextField3,
                            TextField4 = d.TextField4,
                            TextField5 = d.TextField5,
                            TextField6 = d.TextField6,
                            TextField7 = d.TextField7,
                            TextField8 = d.TextField8,
                            TextField9 = d.TextField9,
                            TextField10 = d.TextField10,
                            DecimalField1 = d.DecimalField1,
                            DecimalField2 = d.DecimalField2,
                            DecimalField3 = d.DecimalField3,
                            DecimalField4 = d.DecimalField4,
                            DecimalField5 = d.DecimalField5,
                            IntField1 = d.IntField1,
                            IntField2 = d.IntField2,
                            IntField3 = d.IntField3,
                            BitField1 = d.BitField1,
                            BitField2 = d.BitField2,
                            BitField3 = d.BitField3,
                            TypeDetail = d.TypeDetail,
                            VoucherId = d.VoucherId,
                            VoucherCode = d.VoucherCode,
                            AdvancePayDetailId = d.AdvancePayDetailId,
                            Content = d.Content,
                            BankId = d.BankId,
                            BankName = d.BankName,
                            File = d.File,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                        });
                        if (d.PurchaseOrderId != null)
                        {
                            var itemPurchase = purchaseeOrder.Where(x => x.Id == d.PurchaseOrderId).SingleOrDefault();
                            if (itemPurchase is not null)
                            {
                                itemPurchase.AmountPayment = (d.RequestAmount ?? 0) + (payment.Where(x => x.Id != d.Id && x.PurchaseOrderId == d.PurchaseOrderId).Sum(x => x.RequestAmount) ?? 0);
                                listEditPurchaseOrder.Add(itemPurchase);
                            }
                        }
                    }
                }

                List<AdvanceRequestAttach> listAddAttach = new List<AdvanceRequestAttach>();
                if (request.ListAttach?.Count > 0)
                {
                    var i = 1;
                    foreach (var x in request.ListAttach)
                    {
                        listAddAttach.Add(new AdvanceRequestAttach()
                        {
                            Id = x.Id,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            PurchaseOrderId = x.PurchaseOrderId,
                            PurchaseOrderCode = x.PurchaseOrderCode,
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductCodeNcc = x.ProductCodeNcc,
                            ProductName = x.ProductName,
                            ProductNameNcc = x.ProductNameNcc,
                            ProductImage = x.ProductImage,
                            Quantity = x.Quantity,
                            QuantityActualImport = x.QuantityActualImport,
                            QuantityOk = x.QuantityOk,
                            UnitPrice = x.UnitPrice,
                            Amount = x.Amount,
                            AmountImport = x.AmountImport,
                            DiscountAmount = x.DiscountAmount,
                            TaxRate = x.TaxRate,
                            SortOrder = i,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3
                        });
                        i++;
                    }
                }

                List<AdvanceRequestDeduction> listAddDeduction = new List<AdvanceRequestDeduction>();
                if (request.ListDeduction?.Count > 0)
                {
                    var i = 1;
                    foreach (var x in request.ListDeduction)
                    {
                        listAddDeduction.Add(new AdvanceRequestDeduction()
                        {
                            Id = x.Id,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            VoucherTypeId = x.VoucherTypeId,
                            VoucherTypeCode = x.VoucherTypeCode,
                            VoucherTypeName = x.VoucherTypeName,
                            VoucherNumber = x.VoucherNumber,
                            VoucherDate = x.VoucherDate,
                            Amount = x.Amount,
                            Note = x.Note,
                            SortOrder = i,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            TextField11 = x.TextField11,
                            TextField12 = x.TextField12,
                            TextField13 = x.TextField13,
                            TextField14 = x.TextField14,
                            TextField15 = x.TextField15,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            DecimalField6 = x.DecimalField6,
                            DecimalField7 = x.DecimalField7,
                            DecimalField8 = x.DecimalField8,
                            DecimalField9 = x.DecimalField9,
                            DecimalField10 = x.DecimalField10,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3,
                            IntField4 = x.IntField4,
                            IntField5 = x.IntField5,
                            DateField1 = x.DateField1,
                            DateField2 = x.DateField2,
                            DateField3 = x.DateField3,
                            DateField4 = x.DateField4,
                            DateField5 = x.DateField5,
                            BitField1 = x.BitField1,
                            BitField2 = x.BitField2,
                            BitField3 = x.BitField3,
                            BitField4 = x.BitField4,
                            BitField5 = x.BitField5
                        });
                        i++;
                    }
                }

                List<AdvanceRequestInvoice> listAddInvoice = new List<AdvanceRequestInvoice>();
                if (request.ListInvoice?.Count > 0)
                {
                    var i = 1;
                    foreach (var x in request.ListInvoice)
                    {
                        listAddInvoice.Add(new AdvanceRequestInvoice()
                        {
                            Id = x.Id,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            VoucherTypeId = x.VoucherTypeId,
                            VoucherTypeCode = x.VoucherTypeCode,
                            VoucherTypeName = x.VoucherTypeName,
                            InvoiceNumber = x.InvoiceNumber,
                            InvoiceDate = x.InvoiceDate,
                            TotalValueImport = x.TotalValueImport,
                            TotalAmountInvoice = x.TotalAmountInvoice,
                            CurrencyCode = x.CurrencyCode,
                            CurrencyName = x.CurrencyName,
                            TotalValueRequest = x.TotalValueRequest,
                            TotalAmountRequest = x.TotalAmountRequest,
                            Note = x.Note,
                            SortOrder = i,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            TextField11 = x.TextField11,
                            TextField12 = x.TextField12,
                            TextField13 = x.TextField13,
                            TextField14 = x.TextField14,
                            TextField15 = x.TextField15,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            DecimalField6 = x.DecimalField6,
                            DecimalField7 = x.DecimalField7,
                            DecimalField8 = x.DecimalField8,
                            DecimalField9 = x.DecimalField9,
                            DecimalField10 = x.DecimalField10,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3,
                            IntField4 = x.IntField4,
                            IntField5 = x.IntField5,
                            DateField1 = x.DateField1,
                            DateField2 = x.DateField2,
                            DateField3 = x.DateField3,
                            DateField4 = x.DateField4,
                            DateField5 = x.DateField5,
                            BitField1 = x.BitField1,
                            BitField2 = x.BitField2,
                            BitField3 = x.BitField3,
                            BitField4 = x.BitField4,
                            BitField5 = x.BitField5
                        });
                        i++;
                    }
                }

                var item = ObjectMapper<AdvanceRequestAddCommand, AdvanceRequest>.MapToObject<AdvanceRequest>(request);
                item.OrganizationId = request.OrganizationId ?? organizationId;
                item.TotalAmountRequestQd = request.TypeAdvanceRequest == 4 ? request.TotalAmountRequestQd : (request.TotalAmountRequest ?? 0) * (request.ExchangeRate ?? 1);
                item.PaymentStatus = 0;
                item.Complete = 0;
                item.CreatedBy = create;
                item.CreatedDate = createdDate;
                item.CreatedByName = createdName;
                item.AdvanceRequestAttaches = listAddAttach;
                item.AdvanceRequestDeductions = listAddDeduction;
                item.AdvanceRequestInvoices = listAddInvoice;
                item.AdvanceRequestDetails = listAddDetail;
                _repository.Add(item);
                if (listEditPurchaseOrder.Count() > 0)
                {
                    _purchaseOrderRepository.Update(listEditPurchaseOrder);
                }

                var result = await Commit(_repository.UnitOfWork);

                if (!result.IsValid) return result;

                try
                {
                    if (request.HasWorkflow == true)
                    {
                        string resourceCode;
                        //Quy trình đề nghị tạm ứng, thanh toán, hoàn ứng HRM
                        if (request.TypeAdvanceRequest == 2 || request.TypeAdvanceRequest == 3 || request.TypeAdvanceRequest == 4)
                        {
                            resourceCode = ResourceCodeDefine.DeNghiThanhToan;
                        }
                        else if (request.TypeAdvanceRequest == 1)
                        {
                            //bên SO
                                resourceCode = ResourceCodeDefine.DeNghiThanhToan;
                        } else 
                        {
                            //bên PO
                            if(item.Type == 0)
                            {
                                resourceCode = ResourceCodeDefine.DeNghiTamUng;
                            }
                            else 
                            {
                                resourceCode = ResourceCodeDefine.DeNghiThanhToan;
                            } 
                        }

                        await WorkflowUtilities.Initialize(
                            item,
                            resourceCode,
                            request.IsTransferProcess,
                            _contextUser,
                            _workflowRepository
                        );
                    }

                }
                catch (Exception ex)
                {
                    return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
                }
                return result;
            } catch (Exception ex)
            {
                return new ValidationResult(new List<ValidationFailure>() { new ValidationFailure("", ex.Message) });
            }
        }

        public async Task<ValidationResult> Handle(AdvanceRequestDeleteCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceRequest(_repository)) return request.ValidationResult;
            var AdvanceRequest = new AdvanceRequest
            {
                Id = request.Id
            };
            var listDetail = await _advanceRequestDetailRepository.GetByParentId(request.Id);
            var payment = await _advanceRequestDetailRepository.GetByOrderId(listDetail.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList());
            var purchaseeOrder = await _purchaseOrderRepository.GetById(listDetail.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList(), new List<string>());
            List<PurchaseOrder> listEditPurchaseOrder = new List<PurchaseOrder>();
            foreach (var d in listDetail)
            {
                var itemPurchase = purchaseeOrder.Where(x => x.Id == d.PurchaseOrderId).SingleOrDefault();
                if (itemPurchase is not null)
                {
                    itemPurchase.AmountPayment = (payment.Where(x => x.Id != d.Id && x.PurchaseOrderId == d.PurchaseOrderId).Sum(x => x.RequestAmount) ?? 0);
                    listEditPurchaseOrder.Add(itemPurchase);
                }
            }
            if (listEditPurchaseOrder.Count() > 0)
            {
                _purchaseOrderRepository.Update(listEditPurchaseOrder);
            }
            _repository.Remove(AdvanceRequest);
            var res = await Commit(_repository.UnitOfWork);

            var Action = "AfterDeletePaymentRequest";
            var Screen = "PaymentRequest";
            var obj = new { id = request.Id };
            var JData = JsonConvert.SerializeObject(obj, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });
            var detailObj = listDetail.Where(x => x.PurchaseOrderId != null)
                .GroupBy(x => x.PurchaseOrderId)
                .Select(g => new {
                    id = g.Key
                }).ToList();
            var JDetail = JsonConvert.SerializeObject(detailObj, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });
            NetDevPack.Domain.OutputParameter<string> output = new NetDevPack.Domain.OutputParameter<string>();
            var result = await _contextProcedures.spUpdateAction(
                Action,
                    Screen,
                    JData,
                    JDetail,
                    output
            );

            return res;
        }

        public async Task<ValidationResult> Handle(AdvanceRequestEditCommand request, CancellationToken cancellationToken)
        {
            if (!request.IsValidAdvanceRequest(_repository)) return request.ValidationResult;
            var create = _contextUser.GetUserId();
            var createdDate = DateTime.Now;
            var createdName = _contextUser.UserClaims.FullName;
            var item = await _repository.GetById(request.Id);

            List<AdvanceRequestDetail> listAddDetail = new List<AdvanceRequestDetail>();
            List<AdvanceRequestDetail> listEditDetail = new List<AdvanceRequestDetail>();
            List<PurchaseOrder> listEditPurchaseOrder = new List<PurchaseOrder>();
            var listDetail = await _advanceRequestDetailRepository.GetByParentId(request.Id);
            if (request.ListDetailAdd?.Count > 0)
            {
                var payment = await _advanceRequestDetailRepository.GetByOrderId(request.ListDetailAdd.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList());
                var purchaseeOrder = await _purchaseOrderRepository.GetById(request.ListDetailAdd.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList(), new List<string>());
                foreach (var d in request.ListDetailAdd)
                {
                    listAddDetail.Add(new AdvanceRequestDetail()
                    {
                        Id = d.Id,
                        AdvanceRequestId = d.AdvanceRequestId,
                        AdvanceRequestCode = d.AdvanceRequestCode,
                        VoucherTypeId = d.VoucherTypeId,
                        VoucherTypeCode = d.VoucherTypeCode,
                        VoucherTypeName = d.VoucherTypeName,
                        VendorId = d.VendorId,
                        VendorCode = d.VendorCode,
                        VendorName = d.VendorName,
                        TypeObject = d.TypeObject,
                        ObjectId = d.ObjectId,
                        ObjectCode = d.ObjectCode,
                        ObjectName = d.ObjectName,
                        VendorBankId = d.VendorBankId,
                        VendorBankName = d.VendorBankName,
                        VendorBankNumber = d.VendorBankNumber,
                        VendorBankOwner = d.VendorBankOwner,
                        PaymentMethodId = d.PaymentMethodId,
                        PaymentMethodCode = d.PaymentMethodCode,
                        PaymentMethodName = d.PaymentMethodName,
                        PurchaseOrderId = d.PurchaseOrderId,
                        PurchaseOrderCode = d.PurchaseOrderCode,
                        PurchaseDate = d.PurchaseDate,
                        SoId = d.SoId,
                        SoCode = d.SoCode,
                        Amount = d.Amount,
                        AmountPayment = d.AmountPayment,
                        AmountOk = d.AmountOk,
                        AdvanceAmount = d.AdvanceAmount,
                        RequestAmount = d.RequestAmount,
                        RequestAmountQd = d.RequestAmountQd,
                        AdvanceAmountQd = d.AdvanceAmountQd,
                        RequestPercent = d.RequestPercent,
                        RequestType = d.RequestType,
                        Note = d.Note,
                        Status = 0,
                        ExchangeRate = d.ExchangeRate,
                        Calculation = d.Calculation,
                        CurrencyCode = d.CurrencyCode,
                        SortOrder = d.SortOrder,
                        ImportCode = d.ImportCode,
                        InvoiceId = d.InvoiceId,
                        InvoiceCode = d.InvoiceCode,
                        InvoiceDate = d.InvoiceDate,
                        InvoiceForm = d.InvoiceForm,
                        InvoiceSymbol = d.InvoiceSymbol,
                        CostType = d.CostType,
                        InvoiceReceive = d.InvoiceReceive,
                        DeclarationDate = d.DeclarationDate,
                        BillNumber = d.BillNumber,
                        CostId = d.CostId,
                        CostCode = d.CostCode,
                        CostName = d.CostName,
                        ServiceProviderId = d.ServiceProviderId,
                        ServiceProviderCode = d.ServiceProviderCode,
                        ServiceProviderName = d.ServiceProviderName,
                        TextField1 = d.TextField1,
                        TextField2 = d.TextField2,
                        TextField3 = d.TextField3,
                        TextField4 = d.TextField4,
                        TextField5 = d.TextField5,
                        TextField6 = d.TextField6,
                        TextField7 = d.TextField7,
                        TextField8 = d.TextField8,
                        TextField9 = d.TextField9,
                        TextField10 = d.TextField10,
                        DecimalField1 = d.DecimalField1,
                        DecimalField2 = d.DecimalField2,
                        DecimalField3 = d.DecimalField3,
                        DecimalField4 = d.DecimalField4,
                        DecimalField5 = d.DecimalField5,
                        IntField1 = d.IntField1,
                        IntField2 = d.IntField2,
                        IntField3 = d.IntField3,
                        BitField1 = d.BitField1,
                        BitField2 = d.BitField2,
                        BitField3 = d.BitField3,
                        TypeDetail = d.TypeDetail,
                        VoucherId = d.VoucherId,
                        VoucherCode = d.VoucherCode,
                        AdvancePayDetailId = d.AdvancePayDetailId,
                        Content = d.Content,
                        BankId = d.BankId,
                        BankName = d.BankName,
                        File = d.File,
                        CreatedBy = create,
                        CreatedDate = createdDate,
                        CreatedByName = createdName,
                        UpdatedBy = create,
                        UpdatedDate = createdDate,
                        UpdatedByName = createdName,
                    });
                    if (d.PurchaseOrderId != null)
                    {
                        var itemPurchase = purchaseeOrder.Where(x => x.Id == d.PurchaseOrderId).SingleOrDefault();
                        if (itemPurchase is not null)
                        {
                            itemPurchase.AmountPayment = (d.RequestAmount ?? 0) + (payment.Where(x => x.Id != d.Id && x.PurchaseOrderId == d.PurchaseOrderId).Sum(x => x.RequestAmount) ?? 0);
                            listEditPurchaseOrder.Add(itemPurchase);
                        }
                    }
                }
            }
            if (request.ListDetailEdit?.Count > 0)
            {
                var listId = request.ListDetailEdit.Select(x => x.Id).ToList();
                var listDelete = listDetail.Where(x => !listId.Contains(x.Id)).ToList();
                if (listDelete?.Count > 0)
                {
                    _advanceRequestDetailRepository.Remove(listDelete);
                }

                var payment = await _advanceRequestDetailRepository.GetByOrderId(request.ListDetailEdit.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList());
                var purchaseeOrder = await _purchaseOrderRepository.GetById(request.ListDetailEdit.Where(f => f.PurchaseOrderId != null).Select(f => (Guid)f.PurchaseOrderId).ToList(),new List<string>());
                foreach (var d in request.ListDetailEdit)
                {
                    var detail = listDetail.Where(x => x.Id == d.Id).First();
                    if (detail != null)
                    {
                        detail.AdvanceRequestCode = d.AdvanceRequestCode;
                        detail.VoucherTypeId = d.VoucherTypeId;
                        detail.VoucherTypeCode = d.VoucherTypeCode;
                        detail.VoucherTypeName = d.VoucherTypeName;
                        detail.VendorId = d.VendorId;
                        detail.VendorCode = d.VendorCode;
                        detail.VendorName = d.VendorName;
                        detail.TypeObject = d.TypeObject;
                        detail.ObjectId = d.ObjectId;
                        detail.ObjectCode = d.ObjectCode;
                        detail.ObjectName = d.ObjectName;
                        detail.VendorBankId = d.VendorBankId;
                        detail.VendorBankName = d.VendorBankName;
                        detail.VendorBankNumber = d.VendorBankNumber;
                        detail.VendorBankOwner = d.VendorBankOwner;
                        detail.PaymentMethodId = d.PaymentMethodId;
                        detail.PaymentMethodCode = d.PaymentMethodCode;
                        detail.PaymentMethodName = d.PaymentMethodName;
                        detail.PurchaseOrderId = d.PurchaseOrderId;
                        detail.PurchaseOrderCode = d.PurchaseOrderCode;
                        detail.PurchaseDate = d.PurchaseDate;
                        detail.SoId = d.SoId;
                        detail.SoCode = d.SoCode;
                        detail.Amount = d.Amount;
                        detail.AmountPayment = d.AmountPayment;
                        detail.AmountOk = d.AmountOk;
                        detail.RequestAmount = d.RequestAmount;
                        detail.RequestAmountQd = d.RequestAmountQd;
                        detail.AdvanceAmountQd = d.AdvanceAmountQd;
                        detail.AdvanceAmount = d.AdvanceAmount;
                        detail.RequestPercent = d.RequestPercent;
                        detail.RequestType = d.RequestType;
                        detail.Note = d.Note;
                        detail.ExchangeRate = d.ExchangeRate;
                        detail.Calculation = d.Calculation;
                        detail.CurrencyCode = d.CurrencyCode;
                        detail.SortOrder = d.SortOrder;
                        detail.ImportCode = d.ImportCode;
                        detail.InvoiceId = d.InvoiceId;
                        detail.InvoiceCode = d.InvoiceCode;
                        detail.InvoiceDate = d.InvoiceDate;
                        detail.InvoiceForm = d.InvoiceForm;
                        detail.InvoiceSymbol = d.InvoiceSymbol;
                        detail.CostType = d.CostType;
                        detail.InvoiceReceive = d.InvoiceReceive;
                        detail.DeclarationDate = d.DeclarationDate;
                        detail.BillNumber = d.BillNumber;
                        detail.CostId = d.CostId;
                        detail.CostCode = d.CostCode;
                        detail.CostName = d.CostName;
                        detail.ServiceProviderId = d.ServiceProviderId;
                        detail.ServiceProviderCode = d.ServiceProviderCode;
                        detail.ServiceProviderName = d.ServiceProviderName;
                        detail.DecimalField1 = d.DecimalField1;
                        detail.TypeDetail = d.TypeDetail;
                        detail.VoucherId = d.VoucherId;
                        detail.VoucherCode = d.VoucherCode;
                        detail.AdvancePayDetailId = d.AdvancePayDetailId;
                        detail.Content = d.Content;
                        detail.BankId = d.BankId;
                        detail.TextField1 = d.TextField1;
                        detail.BankName = d.BankName;
                        detail.UpdatedBy = create;
                        detail.UpdatedByName = createdName;
                        detail.UpdatedDate = createdDate;
                        listEditDetail.Add(detail);
                    }
                    if (d.PurchaseOrderId != null)
                    {
                        var itemPurchase = purchaseeOrder.Where(x => x.Id == d.PurchaseOrderId).SingleOrDefault();
                        if (itemPurchase is not null)
                        {
                            itemPurchase.AmountPayment = (d.RequestAmount ?? 0) + (payment.Where(x => x.Id != d.Id && x.PurchaseOrderId == d.PurchaseOrderId).Sum(x => x.RequestAmount) ?? 0);
                            listEditPurchaseOrder.Add(itemPurchase);
                        }
                    }
                }
            }
            if (listAddDetail.Count() > 0)
            {
                _advanceRequestDetailRepository.Add(listAddDetail);
            }
            if (listEditDetail.Count() > 0)
            {
                _advanceRequestDetailRepository.Update(listEditDetail);
            }
            var listAttach = await _advanceRequestAttachRepository.GetByParentId(request.Id);
            List<AdvanceRequestAttach> listAddAttach = new List<AdvanceRequestAttach>();
            List<AdvanceRequestAttach> listEditAttach = new List<AdvanceRequestAttach>();
            if (request.ListAttach?.Count > 0)
            {
                var litDelete = listAttach.Where(x => request?.ListAttach.Select(f => f.Id).Contains(x.Id) == false);
                if (litDelete.Count() > 0)
                {
                    _advanceRequestAttachRepository.Remove(litDelete);
                }
                var i = 1;
                foreach (var x in request.ListAttach)
                {
                    var data = listAttach.Where(f => f.Id == x.Id).SingleOrDefault();
                    if (data is null)
                    {
                        listAddAttach.Add(new AdvanceRequestAttach()
                        {
                            Id = x.Id,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            PurchaseOrderId = x.PurchaseOrderId,
                            PurchaseOrderCode = x.PurchaseOrderCode,
                            ProductId = x.ProductId,
                            ProductCode = x.ProductCode,
                            ProductCodeNcc = x.ProductCodeNcc,
                            ProductName = x.ProductName,
                            ProductNameNcc = x.ProductNameNcc,
                            ProductImage = x.ProductImage,
                            Quantity = x.Quantity,
                            QuantityActualImport = x.QuantityActualImport,
                            QuantityOk = x.QuantityOk,
                            UnitPrice = x.UnitPrice,
                            Amount = x.Amount,
                            AmountImport = x.AmountImport,
                            DiscountAmount = x.DiscountAmount,
                            TaxRate = x.TaxRate,
                            SortOrder = i,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3
                        });
                    }
                    else
                    {
                        data.ProductId = x.ProductId;
                        data.ProductCode = x.ProductCode;
                        data.ProductCodeNcc = x.ProductCodeNcc;
                        data.ProductName = x.ProductName;
                        data.ProductNameNcc = x.ProductNameNcc;
                        data.ProductImage = x.ProductImage;
                        data.Quantity = x.Quantity;
                        data.QuantityActualImport = x.QuantityActualImport;
                        data.QuantityOk = x.QuantityOk;
                        data.UnitPrice = x.UnitPrice;
                        data.Amount = x.Amount;
                        data.AmountImport = x.AmountImport;
                        data.DiscountAmount = x.DiscountAmount;
                        data.TaxRate = x.TaxRate;
                        data.SortOrder = i;
                        data.UpdatedBy = create;
                        data.UpdatedByName = createdName;
                        data.UpdatedDate = createdDate;
                        data.TextField1 = x.TextField1;
                        data.TextField2 = x.TextField2;
                        data.TextField3 = x.TextField3;
                        data.TextField4 = x.TextField4;
                        data.TextField5 = x.TextField5;
                        data.TextField6 = x.TextField6;
                        data.TextField7 = x.TextField7;
                        data.TextField8 = x.TextField8;
                        data.TextField9 = x.TextField9;
                        data.TextField10 = x.TextField10;
                        data.DecimalField1 = x.DecimalField1;
                        data.DecimalField2 = x.DecimalField2;
                        data.DecimalField3 = x.DecimalField3;
                        data.DecimalField4 = x.DecimalField4;
                        data.DecimalField5 = x.DecimalField5;
                        data.IntField1 = x.IntField1;
                        data.IntField2 = x.IntField2;
                        data.IntField3 = x.IntField3;
                        listEditAttach.Add(data);
                    }
                    i++;
                }
            }
            if (listAddAttach.Count > 0)
            {
                _advanceRequestAttachRepository.Add(listAddAttach);
            }
            if (listEditAttach.Count > 0)
            {
                _advanceRequestAttachRepository.Update(listEditAttach);
            }
            var listDeduction = await _advanceRequestDeductionRepository.GetByParentId(request.Id);
            List<AdvanceRequestDeduction> listAddDeduction = new List<AdvanceRequestDeduction>();
            List<AdvanceRequestDeduction> listEditDeduction = new List<AdvanceRequestDeduction>();
            if (request.ListDeduction?.Count > 0)
            {
                var listDelete = listDeduction.Where(x => request?.ListDeduction.Select(f => f.Id).Contains(x.Id) == false);
                if (listDelete.Count() > 0)
                {
                    _advanceRequestDeductionRepository.Remove(listDelete);
                }
                var i = 1;
                foreach (var x in request.ListDeduction)
                {
                    var data = listDeduction.Where(f => f.Id == x.Id).SingleOrDefault();
                    if (data is null)
                    {
                        listAddDeduction.Add(new AdvanceRequestDeduction()
                        {
                            Id = x.Id,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            VoucherTypeId = x.VoucherTypeId,
                            VoucherTypeCode = x.VoucherTypeCode,
                            VoucherTypeName = x.VoucherTypeName,
                            VoucherNumber = x.VoucherNumber,
                            VoucherDate = x.VoucherDate,
                            Amount = x.Amount,
                            Note = x.Note,
                            SortOrder = i,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            TextField11 = x.TextField11,
                            TextField12 = x.TextField12,
                            TextField13 = x.TextField13,
                            TextField14 = x.TextField14,
                            TextField15 = x.TextField15,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            DecimalField6 = x.DecimalField6,
                            DecimalField7 = x.DecimalField7,
                            DecimalField8 = x.DecimalField8,
                            DecimalField9 = x.DecimalField9,
                            DecimalField10 = x.DecimalField10,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3,
                            IntField4 = x.IntField4,
                            IntField5 = x.IntField5,
                            DateField1 = x.DateField1,
                            DateField2 = x.DateField2,
                            DateField3 = x.DateField3,
                            DateField4 = x.DateField4,
                            DateField5 = x.DateField5,
                            BitField1 = x.BitField1,
                            BitField2 = x.BitField2,
                            BitField3 = x.BitField3,
                            BitField4 = x.BitField4,
                            BitField5 = x.BitField5
                        });
                    }
                    else
                    {
                        data.VoucherTypeId = x.VoucherTypeId;
                        data.VoucherTypeCode = x.VoucherTypeCode;
                        data.VoucherTypeName = x.VoucherTypeName;
                        data.VoucherNumber = x.VoucherNumber;
                        data.VoucherDate = x.VoucherDate;
                        data.Amount = x.Amount;
                        data.Note = x.Note;
                        data.SortOrder = i;
                        data.UpdatedBy = create;
                        data.UpdatedByName = createdName;
                        data.UpdatedDate = createdDate;
                        data.TextField1 = x.TextField1;
                        data.TextField2 = x.TextField2;
                        data.TextField3 = x.TextField3;
                        data.TextField4 = x.TextField4;
                        data.TextField5 = x.TextField5;
                        data.TextField6 = x.TextField6;
                        data.TextField7 = x.TextField7;
                        data.TextField8 = x.TextField8;
                        data.TextField9 = x.TextField9;
                        data.TextField10 = x.TextField10;
                        data.TextField11 = x.TextField11;
                        data.TextField12 = x.TextField12;
                        data.TextField13 = x.TextField13;
                        data.TextField14 = x.TextField14;
                        data.TextField15 = x.TextField15;
                        data.DecimalField1 = x.DecimalField1;
                        data.DecimalField2 = x.DecimalField2;
                        data.DecimalField3 = x.DecimalField3;
                        data.DecimalField4 = x.DecimalField4;
                        data.DecimalField5 = x.DecimalField5;
                        data.DecimalField6 = x.DecimalField6;
                        data.DecimalField7 = x.DecimalField7;
                        data.DecimalField8 = x.DecimalField8;
                        data.DecimalField9 = x.DecimalField9;
                        data.DecimalField10 = x.DecimalField10;
                        data.IntField1 = x.IntField1;
                        data.IntField2 = x.IntField2;
                        data.IntField3 = x.IntField3;
                        data.IntField4 = x.IntField4;
                        data.IntField5 = x.IntField5;
                        data.DateField1 = x.DateField1;
                        data.DateField2 = x.DateField2;
                        data.DateField3 = x.DateField3;
                        data.DateField4 = x.DateField4;
                        data.DateField5 = x.DateField5;
                        data.BitField1 = x.BitField1;
                        data.BitField2 = x.BitField2;
                        data.BitField3 = x.BitField3;
                        data.BitField4 = x.BitField4;
                        data.BitField5 = x.BitField5;
                        listEditDeduction.Add(data);
                    }
                    i++;
                }
            }
            if (listAddDeduction.Count > 0)
            {
                _advanceRequestDeductionRepository.Add(listAddDeduction);
            }
            if (listEditDeduction.Count > 0)
            {
                _advanceRequestDeductionRepository.Update(listEditDeduction);
            }
            var listInvoice = await _advanceRequestInvoiceRepository.GetByParentId(request.Id);
            List<AdvanceRequestInvoice> listAddInvoice = new List<AdvanceRequestInvoice>();
            List<AdvanceRequestInvoice> listEditInvoice = new List<AdvanceRequestInvoice>();
            if (request.ListInvoice?.Count > 0)
            {
                var listDelete = listInvoice.Where(x => request?.ListInvoice.Select(f => f.Id).Contains(x.Id) == false);
                if (listDelete.Count() > 0)
                {
                    _advanceRequestInvoiceRepository.Remove(listDelete);
                }
                var i = 1;
                foreach (var x in request.ListInvoice)
                {
                    var data = listInvoice.Where(f => f.Id == x.Id).SingleOrDefault();
                    if (data is null)
                    {
                        listAddInvoice.Add(new AdvanceRequestInvoice()
                        {
                            Id = x.Id,
                            AdvanceRequestId = x.AdvanceRequestId,
                            AdvanceRequestCode = x.AdvanceRequestCode,
                            VoucherTypeId = x.VoucherTypeId,
                            VoucherTypeCode = x.VoucherTypeCode,
                            VoucherTypeName = x.VoucherTypeName,
                            InvoiceNumber = x.InvoiceNumber,
                            InvoiceDate = x.InvoiceDate,
                            TotalValueImport = x.TotalValueImport,
                            TotalAmountInvoice = x.TotalAmountInvoice,
                            CurrencyCode = x.CurrencyCode,
                            CurrencyName = x.CurrencyName,
                            TotalValueRequest = x.TotalValueRequest,
                            TotalAmountRequest = x.TotalAmountRequest,
                            Note = x.Note,
                            SortOrder = i,
                            CreatedBy = create,
                            CreatedDate = createdDate,
                            CreatedByName = createdName,
                            UpdatedBy = create,
                            UpdatedDate = createdDate,
                            UpdatedByName = createdName,
                            TextField1 = x.TextField1,
                            TextField2 = x.TextField2,
                            TextField3 = x.TextField3,
                            TextField4 = x.TextField4,
                            TextField5 = x.TextField5,
                            TextField6 = x.TextField6,
                            TextField7 = x.TextField7,
                            TextField8 = x.TextField8,
                            TextField9 = x.TextField9,
                            TextField10 = x.TextField10,
                            TextField11 = x.TextField11,
                            TextField12 = x.TextField12,
                            TextField13 = x.TextField13,
                            TextField14 = x.TextField14,
                            TextField15 = x.TextField15,
                            DecimalField1 = x.DecimalField1,
                            DecimalField2 = x.DecimalField2,
                            DecimalField3 = x.DecimalField3,
                            DecimalField4 = x.DecimalField4,
                            DecimalField5 = x.DecimalField5,
                            DecimalField6 = x.DecimalField6,
                            DecimalField7 = x.DecimalField7,
                            DecimalField8 = x.DecimalField8,
                            DecimalField9 = x.DecimalField9,
                            DecimalField10 = x.DecimalField10,
                            IntField1 = x.IntField1,
                            IntField2 = x.IntField2,
                            IntField3 = x.IntField3,
                            IntField4 = x.IntField4,
                            IntField5 = x.IntField5,
                            DateField1 = x.DateField1,
                            DateField2 = x.DateField2,
                            DateField3 = x.DateField3,
                            DateField4 = x.DateField4,
                            DateField5 = x.DateField5,
                            BitField1 = x.BitField1,
                            BitField2 = x.BitField2,
                            BitField3 = x.BitField3,
                            BitField4 = x.BitField4,
                            BitField5 = x.BitField5
                        });
                    }
                    else
                    {
                        data.VoucherTypeId = x.VoucherTypeId;
                        data.VoucherTypeCode = x.VoucherTypeCode;
                        data.VoucherTypeName = x.VoucherTypeName;
                        data.InvoiceNumber = x.InvoiceNumber;
                        data.InvoiceDate = x.InvoiceDate;
                        data.TotalValueImport = x.TotalValueImport;
                        data.TotalAmountInvoice = x.TotalAmountInvoice;
                        data.CurrencyCode = x.CurrencyCode;
                        data.CurrencyName = x.CurrencyName;
                        data.TotalValueRequest = x.TotalValueRequest;
                        data.TotalAmountRequest = x.TotalAmountRequest;
                        data.Note = x.Note;
                        data.SortOrder = i;
                        data.UpdatedBy = create;
                        data.UpdatedByName = createdName;
                        data.UpdatedDate = createdDate;
                        data.TextField1 = x.TextField1;
                        data.TextField2 = x.TextField2;
                        data.TextField3 = x.TextField3;
                        data.TextField4 = x.TextField4;
                        data.TextField5 = x.TextField5;
                        data.TextField6 = x.TextField6;
                        data.TextField7 = x.TextField7;
                        data.TextField8 = x.TextField8;
                        data.TextField9 = x.TextField9;
                        data.TextField10 = x.TextField10;
                        data.TextField11 = x.TextField11;
                        data.TextField12 = x.TextField12;
                        data.TextField13 = x.TextField13;
                        data.TextField14 = x.TextField14;
                        data.TextField15 = x.TextField15;
                        data.DecimalField1 = x.DecimalField1;
                        data.DecimalField2 = x.DecimalField2;
                        data.DecimalField3 = x.DecimalField3;
                        data.DecimalField4 = x.DecimalField4;
                        data.DecimalField5 = x.DecimalField5;
                        data.DecimalField6 = x.DecimalField6;
                        data.DecimalField7 = x.DecimalField7;
                        data.DecimalField8 = x.DecimalField8;
                        data.DecimalField9 = x.DecimalField9;
                        data.DecimalField10 = x.DecimalField10;
                        data.IntField1 = x.IntField1;
                        data.IntField2 = x.IntField2;
                        data.IntField3 = x.IntField3;
                        data.IntField4 = x.IntField4;
                        data.IntField5 = x.IntField5;
                        data.DateField1 = x.DateField1;
                        data.DateField2 = x.DateField2;
                        data.DateField3 = x.DateField3;
                        data.DateField4 = x.DateField4;
                        data.DateField5 = x.DateField5;
                        data.BitField1 = x.BitField1;
                        data.BitField2 = x.BitField2;
                        data.BitField3 = x.BitField3;
                        data.BitField4 = x.BitField4;
                        data.BitField5 = x.BitField5;
                        listEditInvoice.Add(data);
                    }
                    i++;
                }
            }
            if (listAddInvoice.Count > 0)
            {
                _advanceRequestInvoiceRepository.Add(listAddInvoice);
            }
            if (listEditInvoice.Count > 0)
            {
                _advanceRequestInvoiceRepository.Update(listEditInvoice);
            }
            item.TypeAdvanceRequest = request.TypeAdvanceRequest;
            item.PurchaseForm = request.PurchaseForm;
            item.RequestDate = request.RequestDate;
            item.AdvanceDate = request.AdvanceDate;
            item.VendorId = request.VendorId;
            item.VendorCode = request.VendorCode;
            item.VendorName = request.VendorName;
            item.VendorBankId = request.VendorBankId;
            item.VendorBankName = request.VendorBankName;
            item.VendorBankNumber = request.VendorBankNumber;
            item.VendorBankOwner = request.VendorBankOwner;
            item.DeclarationNumber = request.DeclarationNumber;
            item.EmployeeId = request.EmployeeId;
            item.EmployeeName = request.EmployeeName;
            item.EmployeeCode = request.EmployeeCode;
            item.CurrencyCode = request.CurrencyCode;
            item.ExchangeRate = request.ExchangeRate;
            item.Calculation = request.Calculation;
            item.PaymentMethodId = request.PaymentMethodId;
            item.Status = request.Status;
            item.Reason = request.Reason;
            item.Note = request.Note;
            item.ObjectDeclareTax = request.ObjectDeclareTax;
            item.ObjectDeclareTaxName = request.ObjectDeclareTaxName;
            item.IsWarehouse = request.IsWarehouse;
            item.TotalAmountRequest = request.TotalAmountRequest;
            item.TotalAmountRequestQd = (request.TotalAmountRequest ?? 0) * (item.ExchangeRate ?? 1);
            item.TotalAmountAdvance = request.TotalAmountAdvance;
            item.TotalAmountAdvanceQd = request.TotalAmountAdvanceQd;
            item.TextField1 = request.TextField1;
            item.TextField2 = request.TextField2;
            item.TextField3 = request.TextField3;
            item.TextField4 = request.TextField4;
            item.TextField5 = request.TextField5;
            item.TextField6 = request.TextField6;
            item.TextField7 = request.TextField7;
            item.TextField8 = request.TextField8;
            item.TextField9 = request.TextField9;
            item.TextField10 = request.TextField10;
            item.DecimalField1 = request.DecimalField1;
            item.DecimalField2 = request.DecimalField2;
            item.DecimalField3 = request.DecimalField3;
            item.DecimalField4 = request.DecimalField4;
            item.DecimalField5 = request.DecimalField5;
            item.IntField1 = request.IntField1;
            item.IntField2 = request.IntField2;
            item.IntField3 = request.IntField3;
            item.BitField1 = request.BitField1;
            item.BitField2 = request.BitField2;
            item.BitField3 = request.BitField3;
            item.File = request.File;
            item.PositionId = request.PositionId;
            item.PositionName = request.PositionName;
            item.DepartmentId = request.DepartmentId;
            item.DepartmentName = request.DepartmentName;
            item.Voucher = request.Voucher;
            item.AdvanceType = request.AdvanceType;
            item.Form = request.Form;
            item.TypeVoucher = request.TypeVoucher;
            item.PayStatus = request.PayStatus;
            item.DeliveryDate = request.DeliveryDate;
            item.UpdatedBy = create;
            item.UpdatedDate = createdDate;
            item.UpdatedByName = createdName;
            item.AdvanceRequestAttaches = null;
            item.AdvanceRequestDeductions = null;
            item.AdvanceRequestInvoices = null;
            item.AdvanceRequestDetails = null;
            MapData.MapDataOptions(request, item);
            _repository.Update(item);
            if (listEditPurchaseOrder.Count() > 0)
            {
                _purchaseOrderRepository.Update(listEditPurchaseOrder);
            }
            var result = await Commit(_repository.UnitOfWork);
            if (!result.IsValid) return result;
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

            return result;
        }

        public async Task<ValidationResult> Handle(AdvanceRequestUploadFileCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            item.File = request.File;
            item.UpdatedBy = _contextUser.GetUserId();
            item.UpdatedByName = _contextUser.UserClaims.FullName;
            item.UpdatedDate = DateTime.Now;
            _repository.Update(item);

            return await Commit(_repository.UnitOfWork);
        }

        /// <summary>
        /// Cập nhật trạng thái
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceRequestStatusCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            if (item is not null)
            {
                item.Status = request.Status;
                item.PaymentStatus = request.PaymentStatus;
                _repository.Update(item);
            }
            return await Commit(_repository.UnitOfWork);
        }


        /// <summary>
        /// Cập nhật tiền thanh toán
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<ValidationResult> Handle(AdvanceRequestUpdateAmountPaymentCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.Id);
            if (item is not null)
            {
                item.AmountPaid = request.AmountPaid;
                item.AmountPaidQd = request.AmountPaidQd;
                item.PaymentDate = request.PaymentDate;
                item.PaymentStatus = request.PaymentStatus;
                _repository.Update(item);
            }
            return await Commit(_repository.UnitOfWork);
        }

        //update quy trình HRM
        public async Task<ValidationResult> Handle(UpdateAdvancePayCommand request, CancellationToken cancellationToken)
        {
            List<int> listStatus = new List<int>();
            if (request.Status == 1)
            {
                listStatus.Add(0);
            }
            else if (request.Status == 2)
            {
                listStatus.Add(0);
            }
            else if (request.Status == 3 || request.Status == 0)
            {
                listStatus.Add(0);
                listStatus.Add(1);
                listStatus.Add(2);
                listStatus.Add(3);
            }
            else if (request.Status == 4)
            {
                listStatus.Add(0);
                listStatus.Add(2);
                listStatus.Add(3);
            }

            var listAdvancePay = (await _repository.Filter(new Dictionary<string, object>() { { "listId", request.ListId }, { "listStatus", listStatus } })).ToList();
            var detail = (await _advanceRequestDetailRepository.GetByListParentId(request.ListId)).ToList();
            var advancepayDetailIdDetail = detail
                .Where(x => x.AdvancePayDetailId.HasValue)
                .Select(x => x.AdvancePayDetailId.Value)
                .Distinct()
                .ToList();
            var advancepayDetailId = detail
                .Where(x => x.VoucherId.HasValue)
                .Select(x => x.VoucherId.Value)
                .Distinct()
                .ToList();
            var listAdvancePays = (await _repository.Filter(new Dictionary<string, object> { { "listId", advancepayDetailId } })).ToList();
            var detailAdvancePay = (await _advanceRequestDetailRepository.GetById(advancepayDetailIdDetail)).ToList();

            // Gộp tất cả bản ghi AdvancePay và AdvancePayDetail
            var allAdvancePayDetail = detail.Concat(detailAdvancePay).ToList();

            if (!listAdvancePay.Any())
            {
                return new ValidationResult();
            }
            if (request.Status == 4)
            {
                _repository.Remove(listAdvancePay);
            }
            else
            {
                // Update toàn bộ bản ghi AdvancePay
                listAdvancePay.ForEach(x =>
                {
                    x.Status = request.Status;

                    if (request.Status == 3 || request.Status == 0)
                    {
                        x.PayStatus = 0;
                        x.TotalAmountAdvance = 0;
                        x.TotalAmountAdvanceQd = 0;
                    }
                });
                // Update toàn bộ bản ghi AdvancePay
                listAdvancePays.ForEach(x =>
                {

                    if (request.Status == 3 || request.Status == 0)
                    {
                        x.PayStatus = 0;
                        x.TotalAmountAdvance = 0;
                        x.TotalAmountAdvanceQd = 0;
                    }
                });

                if (listAdvancePay.Any())
                    _repository.Update(listAdvancePay);

                if (listAdvancePays.Any())
                    _repository.Update(listAdvancePays);


                // Nếu trạng thái là 3 hoặc 0, reset AmountUsed trong toàn bộ bản ghi chi tiết
                if (request.Status == 3 || request.Status == 0)
                {
                    allAdvancePayDetail.ForEach(d => d.AdvanceAmount = 0);
                    allAdvancePayDetail.ForEach(d => d.AdvanceAmountQd = 0);
                    _advanceRequestDetailRepository.Update(allAdvancePayDetail);
                }
            }


            return await Commit(_repository.UnitOfWork);
        }

        public async Task<ValidationResult> Handle(UpdateAdvancePayStatusCommand request, CancellationToken cancellationToken)
        {
            // advancepay hoàn ứng chi tiết
            var advancepay = await _advanceRequestDetailRepository.GetByListParentId(request.ListId);
            // Lấy danh sách VoucherId (bỏ null)
            var vourchIds = advancepay
                .Where(x => x.VoucherId.HasValue)
                .Select(x => x.VoucherId.Value)
                .Distinct()
                .ToList();
            var advancepayDetailId = advancepay
               .Where(x => x.AdvancePayDetailId.HasValue)
               .Select(x => x.AdvancePayDetailId.Value)
               .Distinct()
               .ToList();

            // Lấy AmountUsed theo VoucherId
            var voucherWithAmountUsed = advancepay
                .Where(x => x.VoucherId.HasValue)
                .GroupBy(x => x.VoucherId.Value)
                .Select(g => new
                {
                    VoucherId = g.Key,
                    AdvanceAmount = g.Sum(x => x.AdvanceAmount),
                    AdvanceAmountQd = g.Sum(x => x.AdvanceAmountQd)
                })
                .ToList();
            var voucherWithAmountUsedDetail = advancepay
                .Where(x => x.AdvancePayDetailId.HasValue)
                .Select(x => new
                {
                    AdvancePayDetailId = x.AdvancePayDetailId.Value,
                    AdvanceAmount = x.AdvanceAmount,
                    AdvanceAmountQd = x.AdvanceAmountQd
                })
                .ToList();
            var advancepayDetail = await _advanceRequestDetailRepository.GetByListId(advancepayDetailId);

            // Lọc các Advancepay tạm ứng theo listId
            var advancepays = (await _repository.Filter(new Dictionary<string, object> { { "listId", vourchIds } })).ToList();
            var datas = advancepays.Where(x => x.PayStatus == 0 && x.Status == 1).ToList();

            if (datas.Any())
            {
                foreach (var u in datas)
                {
                    var match = voucherWithAmountUsed.FirstOrDefault(x => x.VoucherId == u.Id);

                    if (match != null)
                    {
                        u.TotalAmountAdvance = u.TotalAmountAdvance + match.AdvanceAmount;
                        u.TotalAmountAdvanceQd = u.TotalAmountAdvanceQd + match.AdvanceAmountQd;

                        if (match.AdvanceAmount > 0)
                        {
                            u.PayStatus = 1;
                        }
                        else
                        {
                            u.PayStatus = 0;
                        }
                        _repository.Update(u);
                        foreach (var detail in advancepayDetail)
                        {
                            var matchDetail = voucherWithAmountUsedDetail.FirstOrDefault(x => x.AdvancePayDetailId == detail.Id);
                            if (matchDetail != null)
                            {
                                detail.AdvanceAmount = matchDetail.AdvanceAmount;
                                detail.AdvanceAmountQd = matchDetail.AdvanceAmountQd;
                            }
                            _advanceRequestDetailRepository.Update(detail);
                        }

                    }
                }
            }
            return await Commit(_repository.UnitOfWork);
        }
    }
}
