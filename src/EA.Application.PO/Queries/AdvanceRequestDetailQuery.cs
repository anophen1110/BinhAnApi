using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using MassTransit.Initializers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace EA.Application.PO.Queries
{
    public class AdvanceRequestDetailPagingQuery : FopQuery, IQuery<PagedResult<List<AdvanceRequestDetailDto>>>
    {
        public AdvanceRequestDetailPagingQuery(string? keyword,int? status, string? filter, string? order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Status = status;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
        public int? Status { get; set; }
        public string? Filter { get; set; }
        public string? Order { get; set; }
    }

    public class AdvanceRequestDetailQueryHandler : IQueryHandler<AdvanceRequestDetailPagingQuery, PagedResult<List<AdvanceRequestDetailDto>>>
    {
        private readonly IAdvanceRequestDetailRepository _repository;
        private readonly IPaymentMethodRepository _paymentMethodRepository;
        public AdvanceRequestDetailQueryHandler(IAdvanceRequestDetailRepository advanceRequestDetailRepository,
               IPaymentMethodRepository paymentMethodRepository
            )
        {
            _repository = advanceRequestDetailRepository;
            _paymentMethodRepository = paymentMethodRepository;
        }

        public async Task<PagedResult<List<AdvanceRequestDetailDto>>> Handle(AdvanceRequestDetailPagingQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<List<AdvanceRequestDetailDto>>();
            var fopRequest = FopExpressionBuilder<AdvanceRequestDetail>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);
            var (datas, count) = await _repository.Filter(request.Keyword, request.Status, fopRequest);

            var listOrderId = datas.Select(x => x.PurchaseOrderId ?? Guid.Empty).Distinct().ToList();
            //var paymentRequestDetail = await _paymentRequestDetailRepository.GetByOrderId(listOrderId);
            var advanceRequestDetail = await _repository.GetByOrderId(listOrderId);
            var paymentMethod = await _paymentMethodRepository.GetById(datas.Where(x => x.AdvanceRequest?.PaymentMethodId is not null).Select(x => (Guid)x.AdvanceRequest?.PaymentMethodId).ToList());
            var data = datas.Select(item =>
            {
                //var requestAmountPayment = paymentRequestDetail.Where(x => x.PurchaseOrderId == item.PurchaseOrderId && x.PaymentRequest.Status != 3).Sum(x => x.RequestAmount);
                //Tổng tiền đã đề nghị tạm ứng và thanh toán của đơn
                var totalRequestedAmount = advanceRequestDetail.Where(x => x.PurchaseOrderId == item.PurchaseOrderId && x.AdvanceRequest.Status != 3).Sum(x => x.RequestAmount);
                var exchangeRateCalc = item.ExchangeRate == null ? 1 : (item.Calculation == "/" ? 1 / item.ExchangeRate : item.ExchangeRate);
                var advanceExchangeRateCalc = item.AdvanceRequest.ExchangeRate == null ? 1 : (item.AdvanceRequest.Calculation == "/" ? 1 / item.AdvanceRequest.ExchangeRate : item.AdvanceRequest.ExchangeRate);
                var itempaymentMethod = paymentMethod.Where(x => x.Id == item.AdvanceRequest?.PaymentMethodId).SingleOrDefault();
                return new AdvanceRequestDetailDto()
                {
                    Id = item.Id,
                    AdvanceRequestId = item.AdvanceRequestId,
                    AdvanceRequestCode = item.AdvanceRequestCode,
                    VendorId = item.VendorId,
                    VendorCode = item.VendorCode,
                    VendorName = item.VendorName,
                    VendorBankId = item.VendorBankId,
                    VendorBankName = item.VendorBankName,
                    VendorBankNumber = item.VendorBankNumber,
                    VendorBankOwner = item.VendorBankOwner,
                    PaymentMethodId = item.PaymentMethodId,
                    PaymentMethodCode = item.PaymentMethodCode,
                    PaymentMethodName = item.PaymentMethodName,
                    PurchaseOrderId = item.PurchaseOrderId,
                    PurchaseOrderCode = item.PurchaseOrderCode,
                    PurchaseDate = item.PurchaseDate,
                    AccountNumber = item.AdvanceRequest?.AccountNumber,
                    AccountName = item.AdvanceRequest?.AccountName,
                    Amount = item.Amount,
                    AmountExchange = item.Amount * exchangeRateCalc,
                    RequestAmount = item.RequestAmount,
                    RequestAmountExchange = item.RequestAmount * advanceExchangeRateCalc,
                    AdvanceAmount = item.AdvanceAmount,
                    AdvanceAmountExchange = item.AdvanceAmount * exchangeRateCalc,
                    RequestedAmount = totalRequestedAmount - item.RequestAmount,
                    RequestType = item.RequestType,
                    RequestPercent = item.RequestPercent,
                    Note = item.Note,
                    Status = item.Status,
                    InvoiceId = item.InvoiceId,
                    InvoiceCode = item.InvoiceCode,
                    InvoiceDate = item.InvoiceDate,
                    CostType = item.CostType,
                    InvoiceReceive = item.InvoiceReceive,
                    BillNumber = item.BillNumber,
                    CurrencyId = item.AdvanceRequest?.CurrencyId,
                    CurrencyCode = item.AdvanceRequest?.CurrencyCode,
                    ExchangeRate = item.ExchangeRate,
                    Calculation= item.Calculation,
                    SortOrder = item.SortOrder
                };
            }).ToList();
            response.Items = data;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

    }
}
