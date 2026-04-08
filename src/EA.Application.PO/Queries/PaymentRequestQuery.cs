using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Repository;
using EA.NetDevPack.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using EA.NetDevPack.Utilities;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Data;
using System.Net;

namespace EA.Application.PO.Queries
{

    public class PaymentRequestQueryAll : IQuery<IEnumerable<PaymentRequestDto>>
    {
        public PaymentRequestQueryAll()
        {
        }
    }

    public class PaymentRequestQueryComboBox : IQuery<IEnumerable<ComboBoxDto>>
    {
        public PaymentRequestQueryComboBox(int? status)
        {
            Status = status;
        }
        public int? Status { get; set; }
    }
    public class PaymentRequestQueryCheckCode : IQuery<bool>
    {

        public PaymentRequestQueryCheckCode(string code)
        {
            Number = code;
        }

        public string Number { get; set; }
    }
    public class PaymentRequestQueryById : IQuery<PaymentRequestDto>
    {
        public PaymentRequestQueryById()
        {
        }

        public PaymentRequestQueryById(Guid Id)
        {
            PaymentRequestId = Id;
        }

        public Guid PaymentRequestId { get; set; }
    }

    public class PaymentRequestPagingQuery : FopQuery, IQuery<PagedResult<List<PaymentRequestDto>>>
    {
        public PaymentRequestPagingQuery(string? keyword, int? paymentStatus, Guid? vendorId, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            PaymentStatus = paymentStatus;
            VendorId = vendorId;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public Guid? VendorId { get; set; }
        public int? PaymentStatus { get; set; }
        public string? Keyword { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }
    public class PaymentRequestQueryHandler : IQueryHandler<PaymentRequestQueryComboBox, IEnumerable<ComboBoxDto>>,
                                             IQueryHandler<PaymentRequestQueryAll, IEnumerable<PaymentRequestDto>>,
                                             IQueryHandler<PaymentRequestQueryCheckCode, bool>,
                                             IQueryHandler<PaymentRequestQueryById, PaymentRequestDto>,
                                             IQueryHandler<PaymentRequestPagingQuery, PagedResult<List<PaymentRequestDto>>>
    {
        private readonly IPaymentRequestRepository _repository;
        private readonly IObjectRepository _objectRepository;
        private readonly IObjectBankRepository _objectBankRepository;
        private readonly IObjectAddressRepository _objectAddressRepository;
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        private readonly IPaymentRequestDetailRepository _paymentRequestDetailRepository;
        private readonly IPaymentInfomationRepository _paymentInfomationRepository;
        private readonly IImportWarehouseProductRepository _importWarehouseProductRepository;
        private readonly IContextUser _context;

        public PaymentRequestQueryHandler(
            IPaymentRequestRepository paymentRequestRepository,
            IObjectRepository objectRepository,
            IObjectBankRepository objectBankRepository,
            IObjectAddressRepository objectAddressRepository,
            IPaymentRequestDetailRepository paymentRequestDetailRepository,
            IPaymentMethodRepository paymentMethodRepository,
            IPaymentInfomationRepository paymentInfomationRepository,
            IImportWarehouseProductRepository importWarehouseProductRepository,
            IContextUser context)
        {
            _repository = paymentRequestRepository;
            _objectRepository = objectRepository;
            _objectBankRepository = objectBankRepository;
            _objectAddressRepository = objectAddressRepository;
            _paymentRequestDetailRepository = paymentRequestDetailRepository;
            _paymentMethodRepository = paymentMethodRepository;
            _paymentInfomationRepository = paymentInfomationRepository;
            _importWarehouseProductRepository = importWarehouseProductRepository;
            _context = context;
        }
        public async Task<bool> Handle(PaymentRequestQueryCheckCode request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetByCode(request.Number);
            if (data is null)
            {
                return false;
            }
            return true;
        }

        public async Task<PaymentRequestDto> Handle(PaymentRequestQueryById request, CancellationToken cancellationToken)
        {
            var paymentRequest = await _repository.GetById(request.PaymentRequestId);
            var employee = await _objectRepository.GetById(paymentRequest.EmployeeId ?? Guid.Empty);
            var vendor = await _objectRepository.GetById(paymentRequest.VendorId ?? Guid.Empty);
            var vendorBank = await _objectBankRepository.GetById(paymentRequest.VendorBankId ?? Guid.Empty);
            var vendorAddress = await _objectAddressRepository.GetById(paymentRequest.VendorAddressId ?? Guid.Empty);
            var paymentMethod = await _paymentMethodRepository.GetById(paymentRequest.PaymentMethodId ?? Guid.Empty);
            var details = await _paymentRequestDetailRepository.GetByParentId(paymentRequest.Id);

            var listOrderId = details.Select(x => x.PurchaseOrderId ?? Guid.Empty).ToList();
            var importWarehouseDetail = await _importWarehouseProductRepository.GetByListParentId(listOrderId);

            //var paymentInfos = await _paymentInfomationRepository.GetByListParentId(details.Select(x => x.PurchaseOrderId ?? Guid.Empty).ToList());
            //danh sách thanh toán
            IEnumerable<PaymentInfomation> paymentInfomations = await _paymentInfomationRepository.GetByRecordId(paymentRequest.Id);

            var _PaymentInfomations = paymentInfomations?.Select(x => new PaymentInfomationDto()
            {
                AccBankReceiveId = x.AccBankReceiveId,
                AccBankReceiveName = x.AccBankReceiveName,
                AccBankReceiveNumber = x.AccBankReceiveNumber,
                BankShortName = x.BankShortName,
                BankBranch = x.BankBranch,
                BankId = x.BankId,
                BankName = x.BankName,
                BankCode = x.BankCode,
                Amount = x.Amount,
                Date = x.Date,
                EmployeeCode = x.EmployeeCode,
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeName,
                Id = x.Id,
                PaymentMethodId = x.PaymentMethodId,
                PaymentMethodName = x.PaymentMethodName,
                RecordCode = x.RecordCode,
                RecordId = x.RecordId,
                Status = x.Status,
                Reason = x.Reason,
                Type = x.Type,
                Code= x.Code,   
                PaymentInfomationId = x.PaymentInfomationId,
                Child = x.PaymentInfomations.Select(y => new PaymentInfomationDto()
                {
                    AccBankReceiveId = y.AccBankReceiveId,
                    AccBankReceiveName = y.AccBankReceiveName,
                    AccBankReceiveNumber = y.AccBankReceiveNumber,
                    BankShortName = y.BankShortName,
                    BankBranch = y.BankBranch,
                    BankId = y.BankId,
                    BankName = y.BankName,
                    BankCode = y.BankCode,
                    Amount = y.Amount,
                    Date = y.Date,
                    EmployeeCode = y.EmployeeCode,
                    EmployeeId = y.EmployeeId,
                    EmployeeName = y.EmployeeName,
                    Id = y.Id,
                    PaymentMethodId = y.PaymentMethodId,
                    PaymentMethodName = y.PaymentMethodName,
                    RecordCode = y.RecordCode,
                    RecordId = y.RecordId,
                    Status = y.Status,
                    Reason = y.Reason,
                    Type = y.Type,
                    Code= y.Code,
                    PaymentInfomationId = y.PaymentInfomationId,
                }).ToList()
            }).ToList();
            //Tổng tiền phiếu chi
            decimal totalPaymentAmount = (decimal)paymentInfomations.Where(p => p.RecordId == paymentRequest.Id && p.Status == 2 && p.Type == 2).Sum(x => x.Amount ?? 0);
            //Tổng tiền phiếu thu
            decimal totalReceiptAmount = (decimal)paymentInfomations.Where(p => p.RecordId == paymentRequest.Id && p.Status == 2 && p.Type == 1).Sum(x => x.Amount ?? 0);
            //Tổng tiền đã thanh toán
            decimal totalAmountPaid = totalPaymentAmount - totalReceiptAmount;

            int paymentStatus = totalAmountPaid == 0 ? 0 : totalAmountPaid < paymentRequest.TotalRequestAmount ? 1 : totalAmountPaid == paymentRequest.TotalRequestAmount ? 2 : 0;
            var itemExchangeRateCalc = paymentRequest.ExchangeRate == null ? 1 : (paymentRequest.Calculation == "/" ? 1 / paymentRequest.ExchangeRate : paymentRequest.ExchangeRate);
            var result = new PaymentRequestDto()
            {
                Id = paymentRequest.Id,
                Code = paymentRequest.Code,
                VendorId = paymentRequest.VendorId,
                VendorName = paymentRequest.VendorName,
                VendorCode = paymentRequest.VendorCode,
                VendorImage = vendor?.Image,
                VendorBankId = paymentRequest.VendorBankId,
                VendorBankName = vendorBank?.Name,
                VendorBankNumber = vendorBank?.AccountNumber,
                VendorBankOwner = vendorBank?.AccountName,
                VendorBank = string.Format("{0} - {1} - {2}", vendorBank?.AccountNumber, vendorBank?.AccountName, vendorBank?.Name),
                VendorAddressId = paymentRequest.VendorAddressId,
                VendorAddress = vendorAddress != null
                 ? string.Join(", ", new[]
                    {
                        vendorAddress.Address,
                        vendorAddress.Ward,
                        vendorAddress.District,
                        vendorAddress.Province,
                        vendorAddress.Country
                    }.Where(addressPart => !string.IsNullOrEmpty(addressPart)))
                : null,
                EmployeeId = paymentRequest.EmployeeId,
                EmployeeCode = paymentRequest.EmployeeCode,
                EmployeeName = paymentRequest.EmployeeName,
                Employee = string.Format("{0} - {1}", paymentRequest.EmployeeCode, paymentRequest.EmployeeName),
                EmployeeImage = employee?.Image,
                RequestDate = paymentRequest.RequestDate,
                ExpectedPaymentDate = paymentRequest.ExpectedPaymentDate,
                CurrencyCode = paymentRequest.CurrencyCode,
                CurrencyName = paymentRequest.CurrencyName,
                ExchangeRate = paymentRequest.ExchangeRate,
                Calculation = paymentRequest.Calculation,
                PaymentMethodId = paymentRequest.PaymentMethodId,
                PaymentMethodCode = paymentMethod?.Code,
                PaymentMethodName = paymentMethod?.Name,
                Payer = paymentRequest.Payer,
                Content = paymentRequest.Content,
                Note = paymentRequest.Note,
                TotalAmountPaid = totalAmountPaid,
                TotalRequestAmount = paymentRequest.TotalRequestAmount,
                ApproveBy = paymentRequest.ApproveBy,
                ApproveDate = paymentRequest.ApproveDate,
                ApproveByName = paymentRequest.ApproveByName,
                ApproveComment = paymentRequest.ApproveComment,
                Status = paymentRequest.Status,
                PaymentStatus = paymentStatus,
                IsPaid = paymentRequest.IsPaid,
                CreatedBy = paymentRequest.CreatedBy,
                CreatedDate = paymentRequest.CreatedDate,
                UpdatedBy = paymentRequest.UpdatedBy,
                UpdatedDate = paymentRequest.UpdatedDate,
                CreatedByName = paymentRequest.CreatedByName,
                UpdatedByName = paymentRequest.UpdatedByName,
                TotalAmountString = FormatNumber.AddPeriod(details.Sum(x => x.TotalAmount), 2),
                TotalAmountPaidString = FormatNumber.AddPeriod(details.Sum(x => x.AmountPaid), 2),
                Files = JsonConvert.DeserializeObject<List<FileDto>>(string.IsNullOrEmpty(paymentRequest.File) ? "" : paymentRequest.File),
                PaymentRequestDetail = details?.Select((x, i) =>
                 {
                     //Tổng tiền của các sản phẩn đã nhập kho của đơn
                     var totalImportedAmount = importWarehouseDetail.Where(a => a.PurchaseOrderId == x.PurchaseOrderId).Sum(a => (decimal)(a.QuantityImported ?? 0) * (a.PurchaseProduct?.UnitPrice ?? 0));
                     var exchangeRateCalc = x.ExchangeRate == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate);
                     return new PaymentRequestDetailDto()
                     {

                         Id = x.Id,
                         PaymentRequestId = x.PaymentRequestId,
                         PurchaseOrderId = x.PurchaseOrderId,
                         PurchaseOrderCode = x.PurchaseOrderCode,
                         PurchaseDate = x.PurchaseDate,
                         TotalAmount = x.TotalAmount,
                         TotalAmountExchange = x.TotalAmount * exchangeRateCalc,
                         RequestAmount = x.RequestAmount,
                         RequestAmountExchange = x.RequestAmount * itemExchangeRateCalc,
                         AmountPaid = x.AmountPaid,
                         AmountPaidExchange = x.AmountPaid * exchangeRateCalc,
                         TotalImportedAmount = totalImportedAmount,
                         RequestType = x.RequestType,
                         RequestPercent = x.RequestPercent,
                         ExchangeRate = x.ExchangeRate,
                         Calculation = x.Calculation,
                         CurrencyCode = x.CurrencyCode,
                         Note = x.Note,
                         UpdatedBy = x.UpdatedBy,
                         UpdatedByName = x.UpdatedByName,
                         UpdatedDate = x.UpdatedDate,
                         CreatedBy = x.CreatedBy,
                         CreatedDate = x.CreatedDate,
                         CreatedByName = x.CreatedByName,
                         STT = i + 1

                         //ProposedAmount = detailsQueryByOrder?.Where(d => d.PurchaseOrderId == x.PurchaseOrderId).Sum(s => s.AmountPaid)
                     };
                 }).ToList(),
                PaymentInfomation = _PaymentInfomations

            };
            return result;
        }

        public async Task<IEnumerable<PaymentRequestDto>> Handle(PaymentRequestQueryAll request, CancellationToken cancellationToken)
        {
            var paymentRequests = await _repository.GetAll();
            var details = await _paymentRequestDetailRepository.GetAll();
            var result = paymentRequests.Select(paymentRequest => new PaymentRequestDto()
            {
                Id = paymentRequest.Id,
                Code = paymentRequest.Code,
                VendorId = paymentRequest.VendorId,
                //VendorName = paymentRequest.Object.Name,
                //VendorCode = paymentRequest.Vendor.Code,
                VendorBankId = paymentRequest.VendorBankId,
                //VendorBankName = vendorBank?.BankName,
                //VendorBankNumber = vendorBank?.AccountNumber,
                //VendorBankOwner = vendorBank?.AccountName,
                VendorAddressId = paymentRequest.VendorAddressId,
                EmployeeId = paymentRequest.EmployeeId,
                Employee = string.Format("{0} - {1}", paymentRequest.Employee.Code, paymentRequest.Employee.Name),
                EmployeeCode = paymentRequest.Employee.Code,
                EmployeeName = paymentRequest.Employee.Name,
                RequestDate = paymentRequest.RequestDate,
                ExpectedPaymentDate = paymentRequest.ExpectedPaymentDate,
                CurrencyCode = paymentRequest.CurrencyCode,
                CurrencyName = paymentRequest.CurrencyName,
                PaymentMethodId = paymentRequest.PaymentMethodId,
                PaymentMethodName = paymentRequest.PaymentMethod.Name,
                Payer = paymentRequest.Payer,
                Content = paymentRequest.Content,
                Note = paymentRequest.Note,
                ApproveBy = paymentRequest.ApproveBy,
                ApproveDate = paymentRequest.ApproveDate,
                ApproveByName = paymentRequest.ApproveByName,
                ApproveComment = paymentRequest.ApproveComment,
                Status = paymentRequest.Status,
                IsPaid = paymentRequest.IsPaid,
                CreatedBy = paymentRequest.CreatedBy,
                CreatedDate = paymentRequest.CreatedDate,
                UpdatedBy = paymentRequest.UpdatedBy,
                UpdatedDate = paymentRequest.UpdatedDate,
                CreatedByName = paymentRequest.CreatedByName,
                UpdatedByName = paymentRequest.UpdatedByName,

                PaymentRequestDetail = details.Select(x => new PaymentRequestDetailDto()
                {
                    Id = x.Id,
                    PaymentRequestId = x.PaymentRequestId,
                    PurchaseOrderId = x.PurchaseOrderId,
                    PurchaseOrderCode = x.PurchaseOrderCode,
                    PurchaseDate = x.PurchaseDate,
                    TotalAmount = x.TotalAmount,
                    RequestAmount = x.RequestAmount,
                    AmountPaid = x.AmountPaid,
                    RequestType = x.RequestType,
                    RequestPercent = x.RequestPercent,
                    CurrencyCode = paymentRequest.CurrencyCode,
                    UpdatedBy = x.UpdatedBy,
                    UpdatedByName = x.UpdatedByName,
                    UpdatedDate = x.UpdatedDate,
                    CreatedBy = x.CreatedBy,
                    CreatedDate = x.CreatedDate,
                    CreatedByName = x.CreatedByName
                }).ToList()

            });
            return result;
        }
        public async Task<PagedResult<List<PaymentRequestDto>>> Handle(PaymentRequestPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<PaymentRequestDto>>();
            var fopRequest = FopExpressionBuilder<PaymentRequest>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            Guid? accountId = null;
            if (_context.QueryMyData())
            {
                accountId = _objectRepository.GetByAccountId(_context.GetUserId()).Result.Id;
            }
            var (datas, count) = await _repository.Filter(request.Keyword, request.PaymentStatus, request.VendorId, accountId, fopRequest);
            var paymentInfomations = await _paymentInfomationRepository.GetByListRecordId(datas.Select(x => x.Id).ToList());
            var data = datas.Select(paymentRequest =>
            {
                //Tổng tiền phiếu chi
                decimal totalPaymentAmount = (decimal)paymentInfomations.Where(p => p.RecordId == paymentRequest.Id && p.Status == 2 && p.Type == 2).Sum(x => x.Amount ?? 0);
                //Tổng tiền phiếu thu
                decimal totalReceiptAmount = (decimal)paymentInfomations.Where(p => p.RecordId == paymentRequest.Id && p.Status == 2 && p.Type == 1).Sum(x => x.Amount ?? 0);
                //Tổng tiền đã thanh toán
                decimal totalAmountPaid = totalPaymentAmount - totalReceiptAmount;
                int paymentStatus = totalAmountPaid == 0 ? 0 : totalAmountPaid < paymentRequest.TotalRequestAmount ? 1 : totalAmountPaid == paymentRequest.TotalRequestAmount ? 2 : 0;
                return new PaymentRequestDto()
                {
                    Id = paymentRequest.Id,
                    Code = paymentRequest.Code,
                    VendorId = paymentRequest.VendorId,
                    VendorName = paymentRequest.VendorName,
                    VendorCode = paymentRequest.VendorCode,
                    VendorAddressId = paymentRequest.VendorAddressId,
                    EmployeeId = paymentRequest.EmployeeId,
                    EmployeeCode = paymentRequest.EmployeeCode,
                    EmployeeName = paymentRequest.EmployeeName,
                    Employee = string.Format("{0} - {1}", paymentRequest.EmployeeCode, paymentRequest.EmployeeName),
                    RequestDate = paymentRequest.RequestDate,
                    ExpectedPaymentDate = paymentRequest.ExpectedPaymentDate,
                    CurrencyCode = paymentRequest.CurrencyCode,
                    CurrencyName = paymentRequest.CurrencyName,
                    ExchangeRate = paymentRequest.ExchangeRate,
                    Calculation = paymentRequest.Calculation,
                    TotalMoneyRequest = paymentRequest.TotalRequestAmount,
                    TotalRequestAmount = paymentRequest.TotalRequestAmount,
                    Payer = paymentRequest.Payer,
                    Content = paymentRequest.Content,
                    Note = paymentRequest.Note,
                    Status = paymentRequest.Status,
                    PaymentStatus = paymentStatus,
                    IsPaid = paymentRequest.IsPaid
                };
            }).ToList();

            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }
        public async Task<IEnumerable<ComboBoxDto>> Handle(PaymentRequestQueryComboBox request, CancellationToken cancellationToken)
        {

            var PaymentRequests = await _repository.GetListCbx(request.Status);
            var result = PaymentRequests.Where(x => x.Status == 1).Select(x => new ComboBoxDto()
            {
                Key = x.Code,
                Value = x.Id,
                Label = x.Code
            });
            return result;
        }
    }
}
