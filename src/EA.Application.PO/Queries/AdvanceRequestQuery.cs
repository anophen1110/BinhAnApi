using EA.Application.PO.DTOs;
using EA.Application.PO.Utilities;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.MasterModels;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{

    public class AdvanceRequestQueryAll : IQuery<IEnumerable<AdvanceRequestDto>>
    {
        public AdvanceRequestQueryAll()
        {
        }
    }

    public class AdvanceRequestQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public AdvanceRequestQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }

    public class AdvanceRequestQueryCheckCode : IQuery<bool>
    {

        public AdvanceRequestQueryCheckCode(string code)
        {
            Code = code;
        }

        public string Code { get; set; }
    }
    public class AdvanceRequestQueryById : IQuery<AdvanceRequestDto>
    {
        public AdvanceRequestQueryById()
        {
        }

        public AdvanceRequestQueryById(Guid Id)
        {
            AdvanceRequestId = Id;
        }

        public Guid AdvanceRequestId { get; set; }
    }

    public class AdvanceRequestPagingQuery : FopQuery, IQuery<PagedResult<IEnumerable<AdvanceRequestDto>>>
    {
        public AdvanceRequestPagingQuery(string? keyword, int? paymentStatus, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            PaymentStatus = paymentStatus;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public int? PaymentStatus { get; set; }
        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }
    public class AdvanceRequestQueryListComboBox : IQuery<IEnumerable<AdvanceRequestDto>>
    {
        public AdvanceRequestQueryListComboBox(Guid? organizationId, int? status, int type, Guid? employeeId, string? currency)
        {
            OrganizationId = organizationId;
            Status = status;
            Type = type;
            EmployeeId = employeeId;
            CurrencyCode = currency;
        }
        public Guid? OrganizationId { get; set; }
        public Guid? EmployeeId { get; set; }
        public int? Status { get; set; }
        public string? CurrencyCode { get; set; }
        public int Type { get; set; }
    }

    public class AdvanceRequestQueryHandler : IQueryHandler<AdvanceRequestQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<AdvanceRequestQueryAll, IEnumerable<AdvanceRequestDto>>,
                                             IQueryHandler<AdvanceRequestQueryCheckCode, bool>,
                                             IQueryHandler<AdvanceRequestQueryById, AdvanceRequestDto>,
                                             IQueryHandler<AdvanceRequestPagingQuery, PagedResult<IEnumerable<AdvanceRequestDto>>>,
                                             IQueryHandler<AdvanceRequestQueryListComboBox, IEnumerable<AdvanceRequestDto>>
    {
        private readonly IAdvanceRequestRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IObjectBankRepository _objectBankRepository;
        private readonly IAdvanceRequestDetailRepository _advanceRequestDetailRepository;
        private readonly IAdvanceRequestAttachRepository _advanceRequestAttachRepository;
        //private readonly IPaymentRequestDetailRepository _paymentRequestDetailRepository;
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        private readonly IHrmRepository _hrmRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IContextUser _context;
        public AdvanceRequestQueryHandler(
            IObjectRepository objectRepository,
            IObjectBankRepository objectBankRepository,
            IAdvanceRequestRepository advanceRequestRespository,
            IAdvanceRequestAttachRepository advanceRequestAttachRepository,
            //IPaymentRequestDetailRepository paymentRequestDetailRepository,
            IAdvanceRequestDetailRepository advanceRequestDetailRepository,
            IPaymentMethodRepository paymentMethodRepository,
            IHrmRepository hrmRepository,
            IWorkflowRepository workflowRepository,
            IContextUser context)
        {
            _repository = advanceRequestRespository;
            _objectRepository = objectRepository;
            _objectBankRepository = objectBankRepository;
            _advanceRequestDetailRepository = advanceRequestDetailRepository;
            _advanceRequestAttachRepository = advanceRequestAttachRepository;
            //_paymentRequestDetailRepository = paymentRequestDetailRepository;
            _paymentMethodRepository = paymentMethodRepository;
            _hrmRepository = hrmRepository;
            _workflowRepository = workflowRepository;
            _context = context;
        }
        public async Task<bool> Handle(AdvanceRequestQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Code);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<AdvanceRequestDto> Handle(AdvanceRequestQueryById request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetById(request.AdvanceRequestId);
            if (item != null)
            {

                var employee = item?.EmployeeId!=null?await _hrmRepository.GetEmployeeById((Guid)item?.EmployeeId):null;
                var paymentMethod = await _paymentMethodRepository.GetById(item.PaymentMethodId ?? Guid.Empty);
                var details = await _advanceRequestDetailRepository.GetByParentId(request.AdvanceRequestId);
                var attach = await _advanceRequestAttachRepository.GetByParentId(request.AdvanceRequestId);
                var listOrderId = details.Select(x => x.PurchaseOrderId ?? Guid.Empty).Distinct().ToList();
                //var paymentRequestDetail = await _paymentRequestDetailRepository.GetByOrderId(listOrderId);
                var advanceRequestDetail = await _advanceRequestDetailRepository.GetByOrderId(listOrderId);

                var itemExchangeRateCalc = item.ExchangeRate == null ? 1 : (item.Calculation == "/" ? 1 / item.ExchangeRate : item.ExchangeRate);
                var result = new AdvanceRequestDto()
                {

                    Id = item.Id,
                    Code = item.Code,
                    Type = item.Type,
                    OrganizationId = item.OrganizationId,
                    TypeAdvanceRequest = item.TypeAdvanceRequest,
                    PurchaseForm = item.PurchaseForm,
                    AdvanceDate = item.AdvanceDate,
                    RequestDate = item.RequestDate,
                    VendorId = item.VendorId,
                    VendorCode = item.VendorCode,
                    VendorName = item.VendorName,
                    VendorBankId = item.VendorBankId,
                    VendorBankName = item.VendorBankName,
                    VendorBankNumber = item.VendorBankNumber,
                    VendorBankOwner = item.VendorBankOwner,
                    DeclarationNumber = item.DeclarationNumber,
                    EmployeeId = item.EmployeeId,
                    EmployeeCode = item.EmployeeCode,
                    EmployeeName = item.EmployeeName,
                    Employee = string.Format("{0} - {1}", item.EmployeeCode, item.EmployeeName),
                    EmployeeImage = employee?.Image,
                    CurrencyCode = item.CurrencyCode,
                    Status = item.Status,
                    PaymentStatus = item.PaymentStatus,
                    Complete = item.Complete,
                    ExchangeRate = item.ExchangeRate,
                    Calculation = item.Calculation,
                    PaymentMethodId = item.PaymentMethodId,
                    PaymentMethodCode = paymentMethod?.Code,
                    PaymentMethodName = paymentMethod?.Name,
                    Reason = item.Reason,
                    Note = item.Note,
                    ObjectDeclareTax = item.ObjectDeclareTax,
                    ObjectDeclareTaxName = item.ObjectDeclareTaxName,
                    IsWarehouse = item.IsWarehouse,
                    TotalAmountRequest = item.TotalAmountRequest,
                    TotalAmountRequestQd = item.TotalAmountRequestQd,
                    TotalAmountRequestQdText = item.TotalAmountRequestQd != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalAmountRequestQd, 2), item.CurrencyCode ?? "") : "",
                    TotalAmountAdvance = item.TotalAmountAdvance,
                    TotalAmountAdvanceQd = item.TotalAmountAdvanceQd,
                    AmountPaid= item.AmountPaid,
                    AmountPaidQd= item.AmountPaidQd,
                    ApproveBy = item.ApproveBy,
                    ApproveByName = item.ApproveByName,
                    ApproveComment = item.ApproveComment,
                    ApproveDate = item.ApproveDate,
                    CreatedBy = item.CreatedBy,
                    CreatedDate = item.CreatedDate,
                    UpdatedBy = item.UpdatedBy,
                    UpdatedDate = item.UpdatedDate,
                    CreatedByName = item.CreatedByName,
                    UpdatedByName = item.UpdatedByName,
                    WatcherId = item.WatcherId,
                    TextField1 = item.TextField1,
                    TextField2 = item.TextField2,
                    TextField3 = item.TextField3,
                    TextField4 = item.TextField4,
                    TextField5 = item.TextField5,
                    TextField6 = item.TextField6,
                    TextField7 = item.TextField7,
                    TextField8 = item.TextField8,
                    TextField9 = item.TextField9,
                    TextField10 = item.TextField10,
                    DecimalField1 = item.DecimalField1,
                    DecimalField2 = item.DecimalField2,
                    DecimalField3 = item.DecimalField3,
                    DecimalField4 = item.DecimalField4,
                    DecimalField5 = item.DecimalField5,
                    IntField1 = item.IntField1,
                    IntField2 = item.IntField2,
                    IntField3 = item.IntField3,
                    BitField1 = item.BitField1,
                    BitField2 = item.BitField2,
                    BitField3 = item.BitField3,
                    PositionId = item.PositionId,
                    PositionName = item.PositionName,
                    DepartmentId = item.DepartmentId,
                    DepartmentName = item.DepartmentName,
                    Voucher = item.Voucher,
                    AdvanceType = item.AdvanceType,
                    Form = item.Form,
                    TypeVoucher = item.TypeVoucher,
                    PayStatus = item.PayStatus,
                    DeliveryDate = item.DeliveryDate,
                    Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(item.File) ? "" : item.File),
                    TotalPaidAmount = item.AmountPaid,
                    TotalRequestAmount = details.Sum(x => x.RequestAmount),
                    TotalAmount = details.Sum(x => x.Amount),
                    TotalAdvanceAmount = details.Sum(x => x.AdvanceAmount),
                    AdvanceRequestDetails = details.Select((d, i) =>
                    {
                        //var requestAmountPayment = paymentRequestDetail.Where(x => x.PurchaseOrderId == d.PurchaseOrderId && x.PaymentRequest.Status != 3).Sum(x => x.RequestAmount);
                        //Tổng tiền đã đề nghị tạm ứng và thanh toán của đơn
                        var totalRequestedAmount = advanceRequestDetail.Where(x => x.PurchaseOrderId == d.PurchaseOrderId && x.AdvanceRequest.Status != 3).Sum(x => x.RequestAmount);
                        var exchangeRateCalc = d.ExchangeRate == null ? 1 : (d.Calculation == "/" ? 1 / d.ExchangeRate : d.ExchangeRate);
                        return new AdvanceRequestDetailDto()
                        {
                            STT = i + 1,
                            Id = d.Id,
                            AdvanceRequestId = d.AdvanceRequestId,
                            AdvancePayDetailId = d.AdvancePayDetailId,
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
                            BankId = d.BankId,
                            BankName = d.BankName,
                            SoId = d.SoId,
                            SoCode = d.SoCode,
                            Amount = d.Amount,
                            AmountPayment = d.AmountPayment,
                            AmountOk = d.AmountOk,
                            AmountExchange = d.Amount * exchangeRateCalc,
                            RequestAmount = d.RequestAmount,
                            RequestAmountQd = d.RequestAmountQd,
                            RequestAmountExchange = d.RequestAmount * itemExchangeRateCalc,
                            AdvanceAmount = d.AdvanceAmount,
                            AdvanceAmountQd = d.AdvanceAmountQd,
                            AdvanceAmountExchange = d.AdvanceAmount * exchangeRateCalc,
                            RequestedAmount = totalRequestedAmount - d.RequestAmount,
                            AmountPaid = d.AmountPaid,
                            AmountPaidQd = d.AmountPaidQd,
                            RequestType = d.RequestType,
                            RequestPercent = d.RequestPercent,
                            Note = d.Note,
                            Status = d.Status,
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
                            PaidAmount = d.AmountPaid,
                            Content = d.Content,
                            VoucherId = d.VoucherId,
                            VoucherCode = d.VoucherCode,
                            TypeDetail = d.TypeDetail,
                            File = d.File
                        };
                    }).OrderBy(x=>x.SortOrder).ToList(),
                    AdvanceRequestAttachs = attach.Select((x, i) =>
                    {
                        return new AdvanceRequestAttachDto()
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
                            SortOrder = x.SortOrder,
                            CreatedBy = x.CreatedBy,
                            CreatedDate = x.CreatedDate,
                            CreatedByName = x.CreatedByName,
                            UpdatedBy = x.UpdatedBy,
                            UpdatedDate = x.UpdatedDate,
                            UpdatedByName = x.UpdatedByName
                        };
                    }).OrderBy(x => x.SortOrder).ToList()
                };
                MapData.MapDataOptions(item, result);
                return await WorkflowUtilities.GetAndMapWorkflowProcess(result, _context.UserId, _workflowRepository);
            }
            return new AdvanceRequestDto();
        }

        public async Task<PagedResult<IEnumerable<AdvanceRequestDto>>> Handle(AdvanceRequestPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<IEnumerable<AdvanceRequestDto>>();
            var fopRequest = FopExpressionBuilder<AdvanceRequest>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            Guid? accountId = null;
            if (_context.QueryMyData())
            {
                accountId = _objectRepository.GetByAccountId(_context.GetUserId()).Result.Id;
            }
            var (datas, count) = await _repository.Filter(request.Keyword, request.PaymentStatus, accountId, fopRequest);
            var workflowProcessDictionary = await WorkflowUtilities.GetWorkflowProcessDictionary(datas, _workflowRepository);

            var data = datas.Select(item =>
            {
                //Quy trình hiện tại của phiếu
                workflowProcessDictionary.TryGetValue(item.Id, out WorkflowProcess? currentProcess);

                var data = new AdvanceRequestDto()
                {
                    Id = item.Id,
                    Code = item.Code,
                    OrganizationId = item.OrganizationId,
                    Type = item.Type,
                    AdvanceType = item.AdvanceType,
                    TypeAdvanceRequest = item.TypeAdvanceRequest,
                    RequestDate = item.RequestDate,
                    AdvanceDate = item.AdvanceDate,
                    VendorId = item.VendorId,
                    VendorCode = item.VendorCode,
                    VendorName = item.VendorName,
                    EmployeeId = item.EmployeeId,
                    EmployeeCode = item.EmployeeCode,
                    EmployeeName = item.EmployeeName,
                    PurchaseForm = item.PurchaseForm, 
                    Form = item.Form,
                    Employee = string.Format("{0} - {1}", item.EmployeeCode, item.EmployeeName),
                    TotalAmountRequest = item.TotalAmountRequest,
                    TotalAmountRequestQd = item.TotalAmountRequestQd,
                    TotalAmountAdvance = item.TotalAmountAdvance,
                    TotalAmountAdvanceQd = item.TotalAmountAdvanceQd,
                    AmountPaid = item.AmountPaid,
                    AmountPaidQd = item.AmountPaidQd,
                    CurrencyCode = item.CurrencyCode,
                    Calculation = item.Calculation,
                    ExchangeRate = item.ExchangeRate,
                    Status = item.Status,
                    PayStatus = item.PayStatus,
                    PaymentStatus = item.PaymentStatus,
                    Reason = item.Reason,
                    DepartmentName = item.DepartmentName,
                    PositionName = item.PositionName,
                    DeliveryDate = item.DeliveryDate,
                    CurrentProcess= item.CurrentProcessName,
                    CurrentProcessCode= item.CurrentProcessCode,
                    CreatedBy= item.CreatedBy,
                    CreatedByName= item.CreatedByName,
                    UpdatedBy= item.UpdatedBy,
                    UpdatedByName= item.UpdatedByName,
                };
                return WorkflowUtilities.MapWorkflowProcess(data, _context.UserId, currentProcess);
            }).ToList();

            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<AdvanceRequestDto>> Handle(AdvanceRequestQueryAll request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAll();
            var details = await _advanceRequestDetailRepository.GetAll();
            var result = items.Select(item => new AdvanceRequestDto()
            {
                //Id = item.Id,
                //Code = item.Code,
                //VendorId = item.VendorId,
                //VendorName = item.VendorName,
                //Note = item.Note,
                //Date = item.Date,
                //StartDate = item.StartDate,
                //EndDate = item.EndDate,
                //PurchaseType = item.PurchaseType,
                //Status = item.Status,
                //CreatedBy = item.CreatedBy,
                //CreatedDate = item.CreatedDate,
                //UpdatedBy = item.UpdatedBy,
                //UpdatedDate = item.UpdatedDate,
                //Details = details.Select(x => new AdvanceRequestDetailDto()
                //{
                //    Id= x.Id,
                //    Price = x.Price,
                //    AdvanceRequestId= x.AdvanceRequestId,
                //    MinQuantity= x.MinQuantity,
                //    ProductId= x.ProductId,
                //    ProductCode= x.ProductCode,
                //    ProductName= x.ProductName,
                //    Note= x.Note,
                //    CurrencyCode= x.CurrencyCode,
                //    TaxCode= x.TaxCode,
                //    CreatedBy= x.CreatedBy,
                //    CreatedDate= x.CreatedDate,
                //    UpdatedBy= x.UpdatedBy,
                //    UpdatedDate = x.UpdatedDate
                //}).ToList()
            });
            return result;
        }

        public async Task<IEnumerable<ComboBoxDto>> Handle(AdvanceRequestQueryComboBox request, CancellationToken cancellationToken)
        {

            var AdvanceRequests = await _repository.GetListCbx(request.Status);
            var result = AdvanceRequests.Where(x => x.Status == 1).Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code,
                Type = x.Type,
                Status = x.Status,
            });
            return result;
        }
        public async Task<IEnumerable<AdvanceRequestDto>> Handle(AdvanceRequestQueryListComboBox request, CancellationToken cancellationToken)
        {
            var data = await _repository.Filter(request.OrganizationId, request.Status, request.Type, request.EmployeeId, request.CurrencyCode);

            var details = await _advanceRequestDetailRepository.GetByListParentId(data.Select(x => x.Id).ToList());

            var result = data.Select(item => new AdvanceRequestDto()
            {
                Id = item.Id,
                OrganizationId = item.OrganizationId,
                Code = item.Code,
                Type = item.Type,
                TypeAdvanceRequest = item.TypeAdvanceRequest,
                PurchaseForm = item.PurchaseForm,
                AdvanceDate = item.AdvanceDate,
                DeliveryDate = item.DeliveryDate,
                RequestDate = item.RequestDate,
                EmployeeId = item.EmployeeId,
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName,
                Employee = string.Format("{0} - {1}", item.EmployeeCode, item.EmployeeName),
                CurrencyCode = item.CurrencyCode,
                Status = item.Status,
                PaymentStatus = item.PaymentStatus,
                Complete = item.Complete,
                ExchangeRate = item.ExchangeRate,
                Calculation = item.Calculation,
                Reason = item.Reason,
                Note = item.Note,
                TotalAmountRequest = item.TotalAmountRequest,
                TotalAmountRequestQd = item.TotalAmountRequestQd,
                TotalAmountRequestQdText = item.TotalAmountRequestQd != null ? NetDevPack.Utilities.Utilities.NumberToText_Currency(Math.Round((decimal)item.TotalAmountRequestQd, 2), item.CurrencyCode ?? "") : "",
                TotalAmountAdvance = item.TotalAmountAdvance,
                TotalAmountAdvanceQd = item.TotalAmountAdvanceQd,
                PositionId = item.PositionId,
                PositionName = item.PositionName,
                DepartmentId = item.DepartmentId,
                DepartmentName = item.DepartmentName,
                Voucher = item.Voucher,
                AdvanceType = item.AdvanceType,
                Form = item.Form,
                TypeVoucher = item.TypeVoucher,
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(item.File) ? "" : item.File),
                //TotalPaidAmount = paymentInfomations.Sum(x => x.Amount),
                TotalRequestAmount = details.Sum(x => x.RequestAmount),
                TotalAmount = details.Sum(x => x.Amount),
                TotalAdvanceAmount = details.Sum(x => x.AdvanceAmount),

                AdvanceRequestDetails = item.AdvanceRequestDetails.Select((d, i) =>
                {
                    var exchangeRateCalc = d.ExchangeRate == null ? 1 : (d.Calculation == "/" ? 1 / d.ExchangeRate : d.ExchangeRate);
                    return new AdvanceRequestDetailDto()
                    {
                        STT = i + 1,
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
                        AmountExchange = d.Amount * exchangeRateCalc,
                        RequestAmount = d.RequestAmount,
                        RequestAmountQd = d.RequestAmountQd,
                        RequestAmountExchange = d.RequestAmount * exchangeRateCalc,
                        AdvanceAmount = d.AdvanceAmount,
                        AdvanceAmountQd = d.AdvanceAmountQd,
                        AdvanceAmountExchange = d.AdvanceAmount * exchangeRateCalc,
                        RequestType = d.RequestType,
                        RequestPercent = d.RequestPercent,
                        Note = d.Note,
                        Status = d.Status,
                        ExchangeRate = d.ExchangeRate,
                        Calculation = d.Calculation,
                        CurrencyCode = d.CurrencyCode,
                        SortOrder = d.SortOrder,
                        ImportCode = d.ImportCode,
                        InvoiceId = d.InvoiceId,
                        InvoiceCode = d.InvoiceCode,
                        InvoiceDate = d.InvoiceDate,
                        InvoiceForm = d.InvoiceForm,
                        Content = d.Content,
                        VoucherId = d.VoucherId,
                        VoucherCode = d.VoucherCode,
                        TypeDetail = d.TypeDetail,
                    };
                }).OrderBy(x => x.SortOrder).ToList(),
            });
            return result;
        }
    }
}
